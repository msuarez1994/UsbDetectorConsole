using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class VerArchivosCommand : IUsbCommand
    {
        public string Clave => "2";
        public string Nombre => "📄 Ver archivos";
        public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.VerArchivos(rutaUsb, ui);
    }
}