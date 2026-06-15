using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class BuscarPorNombreCommand : IUsbCommand
    {
        public string Clave => "5";
        public string Nombre => "🔍 Buscar archivos por nombre";
        public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.BuscarPorNombre(rutaUsb, ui);
    }
}