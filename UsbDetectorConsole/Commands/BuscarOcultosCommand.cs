using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class BuscarOcultosCommand : IUsbCommand
    {
        public string Clave => "3";
        public string Nombre => "👁  Buscar archivos ocultos";
        public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.BuscarOcultos(rutaUsb, ui);
    }
}