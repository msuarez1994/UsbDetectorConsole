using UsbDetectorConsole.Commands;

namespace UsbDetectorConsole.UI
{
    interface IConsoleUI
    {
        void Escribir(string mensaje, ConsoleColor color = ConsoleColor.White);
        void EscribirLinea(string mensaje, ConsoleColor color = ConsoleColor.White);
        void MostrarError(string mensaje);
        void MostrarEsperandoUsb();
        void MostrarBanner();
        void MostrarMenu(IEnumerable<IUsbCommand> comandos);
        bool PedirConfirmacion(string mensaje);
        string? LeerEntrada(string? prompt = null);
    }
}