using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class InfoUsbCommand : IUsbCommand
    {
        public string Clave => "6";
        public string Nombre => "📊 Info de la USB (espacio)";
        public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.InfoUsb(rutaUsb, ui);
    }
}