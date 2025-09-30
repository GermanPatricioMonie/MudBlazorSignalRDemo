using Contracts.Canales;
using Contracts.Dtos;
using MudBlazor;

namespace notificaciones_realtime.Components.Pages
{
    public partial class Receiver
    {
        private const int MaxItems = 200;
        private readonly string[] _canalesPreset = new[] { Canal.General, Canal.Ops, Canal.Ventas, Canal.Soporte };
        private string _canal = Canal.General;

        private readonly Dictionary<string, List<NotificationView>> _historial = new();
        private bool _loading = false;

        private record NotificationView(string Titulo, string Mensaje, string Fecha);

        private bool ConexionOk => HubSvc.State == Microsoft.AspNetCore.SignalR.Client.HubConnectionState.Connected;
        private Color ConexionColor => ConexionOk ? Color.Success : Color.Error;

        private List<NotificationView> NotificacionesActuales =>
            _historial.TryGetValue(_canal, out var list) ? list : new List<NotificationView>();

        protected override async Task OnInitializedAsync()
        {
            await HubSvc.EnsureStartedAsync();
            HubSvc.OnNotification += OnRecibir;
            await HubSvc.SuscribirAlCanal(_canal);
        }

        private Task OnRecibir(NotificationDto dto)
        {
            if (dto.Canal != _canal) return Task.CompletedTask;

            if (!_historial.ContainsKey(_canal))
                _historial[_canal] = new List<NotificationView>();

            _historial[_canal].Insert(0, Map(dto));
            if (_historial[_canal].Count > MaxItems)
                _historial[_canal].RemoveAt(_historial[_canal].Count - 1);

            return InvokeAsync(StateHasChanged);
        }

        private async Task CambiarCanal(string nuevo)
        {
            if (nuevo == _canal) return;

            if (ConexionOk)
                await HubSvc.DesuscribirDelCanal(_canal);

            _canal = nuevo;
            _loading = true;
            StateHasChanged();

            if (ConexionOk)
                await HubSvc.SuscribirAlCanal(_canal);

            _loading = false;
            StateHasChanged();
        }

        private void Limpiar()
        {
            if (_historial.ContainsKey(_canal))
                _historial[_canal].Clear();
        }

        public async ValueTask DisposeAsync()
        {
            HubSvc.OnNotification -= OnRecibir;
            if (ConexionOk)
                await HubSvc.DesuscribirDelCanal(_canal);
        }

        private static NotificationView Map(NotificationDto dto) =>
            new(dto.Titulo, dto.Mensaje, dto.FechaUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));
    }
}
