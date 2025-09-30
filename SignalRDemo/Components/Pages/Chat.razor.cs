using Contracts.Canales;
using Contracts.Dtos;
using MudBlazor;

namespace notificaciones_realtime.Components.Pages
{
    public partial class Chat
    {
        private readonly List<MensajeView> _mensajes = new();
        private string _mensaje = string.Empty;
        private string _usuario = $"Usuario-{Guid.NewGuid().ToString()[..4]}";
        private bool BotonEnviarDeshabilitado =>
            string.IsNullOrWhiteSpace(_mensaje) || !ConexionOk;

        private const string CanalChat = Canal.General;

        private bool ConexionOk => HubSvc.State == Microsoft.AspNetCore.SignalR.Client.HubConnectionState.Connected;
        private Color ConexionColor => ConexionOk ? Color.Success : Color.Error;

        private record MensajeView(string Usuario, string Texto, string Fecha);

        protected override async Task OnInitializedAsync()
        {
            await HubSvc.EnsureStartedAsync();
            HubSvc.OnNotification += OnRecibir;

            if (ConexionOk)
                await HubSvc.SuscribirAlCanal(CanalChat);
        }

        private Task OnRecibir(NotificationDto dto)
        {
            if (dto.Canal != CanalChat) return Task.CompletedTask;

            _mensajes.Add(new MensajeView(dto.Titulo, dto.Mensaje, dto.FechaUtc.ToLocalTime().ToString("HH:mm")));
            return InvokeAsync(StateHasChanged);
        }

        private async Task EnviarMensaje()
        {
            if (string.IsNullOrWhiteSpace(_mensaje)) return;

            var dto = new NotificationDto(
                Canal: CanalChat,
                Titulo: _usuario,
                Mensaje: _mensaje,
                FechaUtc: DateTimeOffset.UtcNow
            );

            await HubSvc.EnviarACanal(dto);
            _mensaje = string.Empty;
        }

        public async ValueTask DisposeAsync()
        {
            HubSvc.OnNotification -= OnRecibir;
            if (ConexionOk)
                await HubSvc.DesuscribirDelCanal(CanalChat);
        }
    }
}
