using Contracts.Canales;
using Contracts.Dtos;
using MudBlazor;
using System.ComponentModel.DataAnnotations;

namespace notificaciones_realtime.Components.Pages
{
    public partial class Sender
    {
        private MudForm? _form;
        private bool _sending;

        private readonly string[] _canalesPreset = new[] { Canal.General, Canal.Ops, Canal.Ventas, Canal.Soporte };

        private bool ConexionOk => HubSvc.State == Microsoft.AspNetCore.SignalR.Client.HubConnectionState.Connected;
        private Color ConexionColor => ConexionOk ? Color.Success : Color.Error;
        private bool BotonDeshabilitado => _sending || !ConexionOk;

        private MessageModel _model = new()
        {
            Canal = Canal.General,
            Titulo = "Novedad",
            Mensaje = "Hola desde Sender"
        };

        protected override async Task OnInitializedAsync()
        {
            await HubSvc.EnsureStartedAsync();
        }

        private async Task EnviarACanal()
        {
            if (!await Validar()) return;
            await Enviar(() => HubSvc.EnviarACanal(new NotificationDto(_model.Canal!, _model.Titulo!, _model.Mensaje!, DateTimeOffset.UtcNow)));
        }

        private async Task EnviarATodos()
        {
            if (!await Validar()) return;

            await Enviar(async () =>
            {
                var tareas = _canalesPreset.Select(canal =>
                    HubSvc.EnviarACanal(new NotificationDto(
                        canal,
                        _model.Titulo!,
                        _model.Mensaje!,
                        DateTimeOffset.UtcNow
                    ))
                );

                await Task.WhenAll(tareas);
            });
        }

        private async Task<bool> Validar()
        {
            await _form!.Validate();
            return _form.IsValid;
        }

        private async Task Enviar(Func<Task> send)
        {
            try
            {
                _sending = true;
                await send();
                Snackbar.Add("Notificación enviada", Severity.Success);
            }
            catch (Exception ex)
            {
                Snackbar.Add(ex.Message, Severity.Error);
            }
            finally
            {
                _sending = false;
            }
        }

        public sealed class MessageModel
        {
            [Required, StringLength(64, MinimumLength = 2)]
            public string? Canal { get; set; }

            [Required, StringLength(80, MinimumLength = 2)]
            public string? Titulo { get; set; }

            [Required, StringLength(400, MinimumLength = 2)]
            public string? Mensaje { get; set; }
        }
    }
}
