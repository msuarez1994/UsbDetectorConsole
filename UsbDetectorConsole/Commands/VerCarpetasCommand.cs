using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class VerCarpetasCommand : IUsbCommand
    {
        public string Clave => "1";
        public string Nombre => "📁 Ver carpetas";
        public void Ejecutar(string rutaUsb , IConsoleUI ui) => UsbOperations.VerCarpetas(rutaUsb, ui);
    }
}