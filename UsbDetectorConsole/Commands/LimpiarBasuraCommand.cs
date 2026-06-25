using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class LimpiarBasuraCommand : IUsbCommand, IConfirmable
    {
        public string Clave => "9";
        public string Nombre => "🗑  Limpiar archivos basura del sistema";
        public string MensajeConfirmacion => "¿Eliminar archivos de sistema (Thumbs.db, .DS_Store, desktop.ini…)?";
        public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.LimpiarBasura(rutaUsb, ui);
    }
}