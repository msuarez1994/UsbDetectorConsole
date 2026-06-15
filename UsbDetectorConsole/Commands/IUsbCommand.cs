using UsbDetectorConsole.UI;
namespace UsbDetectorConsole.Commands
{
    interface IUsbCommand
    {
        string Clave { get; }
        string Nombre { get; }
        void Ejecutar(string rutaUsb, IConsoleUI ui);
    }
}