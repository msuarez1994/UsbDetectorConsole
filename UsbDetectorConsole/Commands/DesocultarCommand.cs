using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class DesocultarCommand : IUsbCommand, IConfirmable
    {
        public string Clave => "4";
        public string Nombre => "🔓 Desocultar TODO";
        public string MensajeConfirmacion => "¿Seguro que deseas desocultar TODO?";
        public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.DesocultarTodo(rutaUsb, ui);
    }
}