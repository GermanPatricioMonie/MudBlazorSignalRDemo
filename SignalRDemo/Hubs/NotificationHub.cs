using Contracts.Dtos;
using Contracts.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace MudBlazorSignalRDemo.Hubs;

public class NotificacionHub : Hub<INotificacionClient>
{
    public Task SuscribirAlCanal(string canal) => Groups.AddToGroupAsync(Context.ConnectionId, canal);
    public Task DesuscribirDelCanal(string canal) => Groups.RemoveFromGroupAsync(Context.ConnectionId, canal);
    public Task EnviarATodos(NotificationDto dto) => Clients.All.RecibirNotificacion(dto);
    public Task EnviarACanal(NotificationDto dto) => Clients.Group(dto.Canal).RecibirNotificacion(dto);
}
