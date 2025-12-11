Proyecto convertido a C# WinForms.

Cómo usar:
- Abrir la carpeta MEZULARITZA_CSharp_WinForms en Visual Studio 2022/2023.
- El proyecto target es .NET 6.0 Windows (net6.0-windows). Asegúrate de tener el SDK instalado.
- Ejecuta la aplicación. Aparecerá un Launcher con botones:
    - Start Server: inicia/stopa el servidor en localhost puerto 5555
    - Open Chat Window: abre una ventana de chat (puedes abrir 2 o más para simular usuarios)
- En cada Chat Window, pulsa Connect para conectarte al servidor (si está arrancado), escribe mensajes y pulsa Send.
- El servidor retransmite mensajes a todos los clientes conectados.

Archivos incluidos:
- MEZULARITZA.csproj
- Program.cs
- LauncherForm.cs
- Server.cs
- ClientHandler.cs
- ChatForm.cs

Nota:
- La UI está creada por código (sin diseñador) para facilitar la portabilidad.
- Este es un ejemplo didáctico; para producción hay que añadir más manejo de errores, seguridad y UI mejorada.