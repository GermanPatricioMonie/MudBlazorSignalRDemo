# MudBlazor SignalR Demo

![.NET](https://img.shields.io/badge/.NET-8.0-blue)  
![Blazor](https://img.shields.io/badge/Blazor-Server-purple)  
![SignalR](https://img.shields.io/badge/SignalR-Realtime-green)  
![MudBlazor](https://img.shields.io/badge/MudBlazor-UI-orange)  

Proyecto de ejemplo en **Blazor Server** que muestra cómo implementar **comunicación en tiempo real** con **SignalR** y una interfaz moderna con **MudBlazor**.  
Incluye ejemplos de **chat en vivo**, **envío de notificaciones a canales**, y **recepción de mensajes simultáneos**.

---

## 🚀 Funcionalidades

- **Chat en tiempo real**  
  - Múltiples usuarios conversando en canales.
  - Soporte para varios clientes simultáneos.  

- **Notificaciones**  
  - Envío de mensajes a un canal específico.  
  - Envío a múltiples canales con un solo click (`broadcast`).  
  - Receptor con scroll automático y fechas relativas.  

- **UI con MudBlazor**  
  - Layouts responsivos.  
  - Feedback con `MudSnackbar` y `MudAlert`.  
  - Estilo profesional con `MudCard`, `MudStack` y `MudTabs`.  

---

## 📂 Estructura del proyecto

```
src/
 ├── Contracts/           # DTOs, Canales y Interfaces compartidas
 ├── Components/
 │    ├── Layout/         # Layout principal y NavMenu
 │    └── Pages/          # Chat, Sender, Receiver, Home
 ├── Hubs/                # NotificacionHub (SignalR)
 ├── Services/            # SignalRClientService
 ├── wwwroot/             # CSS, JS (utils.js), assets
 ├── Program.cs           # Configuración principal
 └── appsettings.json
```

---

## ⚙️ Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)  
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)  
- Navegador moderno (Chrome, Edge, Firefox).  

---

## ▶️ Cómo correr el proyecto

1. Clonar el repo:
   ```bash
   git clone https://github.com/tuusuario/MudBlazorSignalRDemo.git
   cd MudBlazorSignalRDemo
   ```

2. Restaurar dependencias:
   ```bash
   dotnet restore
   ```

3. Ejecutar el proyecto:
   ```bash
   dotnet run --project src/notificaciones_mensajes_en_vivo
   ```

4. Abrir en el navegador:
   ```
   https://localhost:5001
   ```

---

## 📌 Uso

- En la **página principal** (`/`) podés elegir entre:
  - **Chat** → abre 2 clientes de chat para simular distintos usuarios.  
  - **Notificaciones** → abre `Sender` (emisor) y `Receiver` (receptor).  

- ⚠️ **Nota importante**: algunos navegadores bloquean ventanas emergentes.  
  Si no se abren automáticamente las dos pestañas, duplicá la pestaña manualmente o desactivá el bloqueador de popups.

---

## 📄 Licencia

Este proyecto está bajo la licencia MIT. Podés usarlo, modificarlo y compartirlo libremente.  
