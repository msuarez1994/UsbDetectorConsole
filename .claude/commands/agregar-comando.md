# Agregar un nuevo comando al menú USB

Agrega una nueva opción al menú de la aplicación siguiendo el patrón establecido en el proyecto.

## Pasos

1. Crea `UsbDetectorConsole/Commands/$ARGUMENTS Command.cs` implementando `IUsbCommand`.
   - Si la operación requiere confirmación del usuario, implementa también `IConfirmable`.
   - Si la lógica de archivo es no trivial, agrégala como método `public static` en `UsbOperations.cs` y delega desde el command.

2. Registra el command en `Program.CrearComandos()` en `Program.cs`.

3. Si agregaste lógica en `UsbOperations`, escribe el test correspondiente en `UsbDetectorConsole.Tests/UsbOperationsTests.cs` usando la misma estructura de los tests existentes (temp dir, FakeConsoleUI, redirigir Console.Out).

Sigue el code style documentado en `CLAUDE.md` (sección Code Style).