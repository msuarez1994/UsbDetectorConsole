# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Restore dependencies
dotnet restore

# Build
dotnet build

# Run the app (Windows only at runtime)
dotnet run --project UsbDetectorConsole/UsbDetectorConsole.csproj

# Run all tests
dotnet test UsbDetectorConsole.Tests/UsbDetectorConsole.Tests.csproj

# Run a single test
dotnet test UsbDetectorConsole.Tests/UsbDetectorConsole.Tests.csproj --filter "FullyQualifiedName~FileUtilsTests.FormatearTamano_RetornaFormatoCorrecto"

# Publish self-contained for Windows x64
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64 -o publish/win-x64
```

## Architecture

The app is a Windows console tool that monitors USB drive connections and exposes a menu of file operations. It targets `net8.0-windows` and uses Win32 P/Invoke (`kernel32.dll`) for safe USB ejection — it cannot run on macOS/Linux.

**Main flow:**
- `Program.cs` wires everything together: configures Serilog, registers USB events from `UsbWatcher`, builds the command list, and blocks on `ManualResetEventSlim` until the user exits.
- When a USB connects (or is already present at startup), a background thread runs `EjecutarMenu()`, which dispatches to commands by their `Clave` key.

**Key interfaces:**
- `IUsbDetector` — `UsbWatcher` polls `DriveInfo` every second to detect connect/disconnect events.
- `IUsbCommand` — every menu option implements this; `Clave` is the numeric string the user types (`"1"` … `"8"`), `Nombre` is the display label, `Ejecutar(rutaUsb, ui)` runs the action.
- `IConfirmable` — optional marker interface for commands that need user confirmation before executing (currently `DesocultarCommand` and `ExpulsarUsbCommand`). `Program.cs` checks for it before calling `Ejecutar`.
- `IConsoleUI` — abstracts all console I/O so commands can be tested without a real terminal. `FakeConsoleUI` in the test project tracks errors reported via `MostrarError`.

**Static utilities:**
- `UsbOperations` — static class holding all file system operations (list folders/files, search hidden, unhide, search by name, copy MP3s). Commands delegate to these methods.
- `UsbEjector.Expulsar` — P/Invoke sequence: open volume handle → lock → dismount → eject media → close handle.
- `FileUtils.FormatearTamano` — byte-to-human-readable formatter (B/KB/MB/GB/TB).

**Adding a new menu option:** create a class implementing `IUsbCommand`, add it to the list in `Program.CrearComandos()`. No other files need to change.

## Testing

Tests use xunit and run on the host OS (including macOS). `UsbOperationsTests` creates a temp directory per test and tears it down in `Dispose`. Hidden-file tests guard Windows-specific attribute behavior with `OperatingSystem.IsWindows()`.

`UsbEjector` and `UsbWatcher` are not unit-tested (they require actual Windows hardware or a real drive list), so keep their logic minimal and delegate to testable helpers when possible.

## Code Style

**Idioma:** todos los identificadores, nombres de métodos, propiedades, variables y mensajes de UI están en español. Solo los nombres de interfaces, atributos de framework y constantes Win32 siguen la convención del ecosistema .NET en inglés.

**Clases command:** son clases internas (`class`, no `public class`) con propiedades `Clave` y `Nombre` como expression-body (`=>`). Si la operación es de una línea, `Ejecutar` también va como expression-body. Si necesita estado adicional (como `FueExpulsada` o un evento), se agrega como propiedad o `event Action?` en la misma clase.

```csharp
// Command mínimo
class NuevoCommand : IUsbCommand
{
    public string Clave => "9";
    public string Nombre => "🔧 Descripción de la opción";
    public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.NuevaOperacion(rutaUsb, ui);
}

// Command con confirmación
class NuevoCommand : IUsbCommand, IConfirmable
{
    public string Clave => "9";
    public string Nombre => "🔧 Descripción de la opción";
    public string MensajeConfirmacion => "¿Ejecutar esta operación?";
    public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.NuevaOperacion(rutaUsb, ui);
}
```

**Operaciones de archivo (`UsbOperations`):** métodos `public static`, reciben `(string ruta, IConsoleUI ui)`. Envuelven todo en `try/catch (Exception ex)` → `Log.Error` + `ui.MostrarError(ex.Message)`. Los `UnauthorizedAccessException` se capturan por separado con `Log.Warning` (sin mostrar error al usuario).

**Output en consola:** dentro de `UsbOperations` se usa `Console.ForegroundColor` / `Console.WriteLine` / `Console.ResetColor()` directamente — no a través de `IConsoleUI`. Reservar `IConsoleUI` para errores (`MostrarError`) y prompts de entrada (`LeerEntrada`, `PedirConfirmacion`).

**Emojis en mensajes:** ✅ para éxito, ❌ para error, ⚠ para advertencia, 🔍 para búsqueda, 📁📂📄 para carpetas/archivos. Mantener consistencia con los emojis ya usados.

**Indentación y llaves:** llaves en línea propia para clases y métodos (estilo Allman). Espacios, no tabs. Sin líneas en blanco extra dentro de bloques cortos.

**Logging:** `Log.Debug` para flujo interno, `Log.Information` para eventos de ciclo de vida relevantes, `Log.Warning` para accesos denegados, `Log.Error` para excepciones inesperadas. Siempre incluir la ruta o el recurso afectado como parámetro nombrado: `Log.Error(ex, "Descripción en {Ruta}", ruta)`.

## Logging

Serilog writes `Warning`+ to the console and all levels to `logs/usbmanager-.log` (daily rotation). Use `Log.Debug` for trace-level flow and `Log.Information` for key lifecycle events. The log file is relative to the working directory at runtime.