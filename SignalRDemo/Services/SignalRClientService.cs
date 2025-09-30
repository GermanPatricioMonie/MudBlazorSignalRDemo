using Contracts.Dtos;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace MudBlazorSignalRDemo.Services;

public sealed class SignalRClientService : IAsyncDisposable
{
    private readonly NavigationManager _nav;
    private readonly ILogger<SignalRClientService> _logger;
    private HubConnection? _connection;
    private IDisposable? _subscription;
    private bool _started;

    public event Func<NotificationDto, Task>? OnNotification;

    public SignalRClientService(NavigationManager nav, ILogger<SignalRClientService> logger)
    {
        _nav = nav;
        _logger = logger;
    }

    public HubConnectionState? State => _connection?.State;
    public string? ConnectionId => _connection?.ConnectionId;

    public async Task EnsureStartedAsync()
    {
        if (_started) return;

        var hubUri = _nav.ToAbsoluteUri("/hubs/notificaciones");
        _connection = new HubConnectionBuilder()
            .WithUrl(hubUri)
            .WithAutomaticReconnect()
            .ConfigureLogging(l =>
            {
                l.ClearProviders();
                l.AddConsole();
                l.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        _subscription = _connection.On<NotificationDto>("RecibirNotificacion", async dto =>
        {
            if (OnNotification is not null) await OnNotification.Invoke(dto);
        });

        _connection.Reconnecting += e => { _logger.LogWarning(e, "Reconnecting"); return Task.CompletedTask; };
        _connection.Reconnected += _ => { _logger.LogInformation("Reconnected {Id}", _connection?.ConnectionId); return Task.CompletedTask; };
        _connection.Closed += e => { _logger.LogWarning(e, "Closed"); return Task.CompletedTask; };

        await _connection.StartAsync();
        _started = true;
    }

    private static void EnsureConnected(HubConnection? c)
    {
        if (c is null || c.State != HubConnectionState.Connected)
            throw new InvalidOperationException("SignalR no está conectado.");
    }

    public Task SuscribirAlCanal(string canal)
    {
        EnsureConnected(_connection);
        return _connection!.InvokeAsync("SuscribirAlCanal", canal);
    }

    public Task DesuscribirDelCanal(string canal)
    {
        EnsureConnected(_connection);
        return _connection!.InvokeAsync("DesuscribirDelCanal", canal);
    }

    public Task EnviarATodos(NotificationDto dto)
    {
        EnsureConnected(_connection);
        return _connection!.InvokeAsync("EnviarATodos", dto);
    }

    public Task EnviarACanal(NotificationDto dto)
    {
        EnsureConnected(_connection);
        return _connection!.InvokeAsync("EnviarACanal", dto);
    }

    public async ValueTask DisposeAsync()
    {
        try { _subscription?.Dispose(); } catch { }
        if (_connection is not null)
        {
            try { await _connection.StopAsync(); } catch { }
            await _connection.DisposeAsync();
        }
    }
}
