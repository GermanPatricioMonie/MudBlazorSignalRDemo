using Contracts.Dtos;

namespace Contracts.Interfaces
{
    public interface INotificacionClient
    {
        Task RecibirNotificacion(NotificationDto dto);
    }
}
