using UsbDetectorConsole.Commands;
using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Tests;

internal sealed class FakeConsoleUI : IConsoleUI
{
    public int ErroresReportados { get; private set; }
    public List<string> MensajesDeError { get; } = new();

    public void Escribir(string mensaje, ConsoleColor color = ConsoleColor.White) { }
    public void EscribirLinea(string mensaje, ConsoleColor color = ConsoleColor.White) { }
    public void MostrarError(string mensaje) { ErroresReportados++; MensajesDeError.Add(mensaje); }
    public void MostrarEsperandoUsb() { }
    public void MostrarBanner() { }
    public void MostrarMenu(IEnumerable<IUsbCommand> comandos) { }
    public bool PedirConfirmacion(string mensaje) => true;
    public string? LeerEntrada(string? prompt = null) => null;
}