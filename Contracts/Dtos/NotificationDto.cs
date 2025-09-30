namespace Contracts.Dtos
{
    public record NotificationDto(
     string Canal,
     string Titulo,
     string Mensaje,
     DateTimeOffset FechaUtc
 );
}
