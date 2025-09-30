using Microsoft.JSInterop;

namespace notificaciones_realtime.Components.Pages
{
    public partial class Home
    {
        private async Task AbrirChats()
        {
            await JS.InvokeVoidAsync("utils.abrirEnNuevaPestana", "/chat?usuario=1");
            await JS.InvokeVoidAsync("utils.abrirEnNuevaPestana", "/chat?usuario=2");
        }

        private async Task AbrirNotificaciones()
        {
            await JS.InvokeVoidAsync("utils.abrirEnNuevaPestana", "/sender");
            await JS.InvokeVoidAsync("utils.abrirEnNuevaPestana", "/receiver");
        }

    }
}
