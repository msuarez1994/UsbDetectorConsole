using UsbDetectorConsole.UI;
using UsbDetectorConsole.Utils;

namespace UsbDetectorConsole.Commands
{
    class ExpulsarUsbCommand : IUsbCommand, IConfirmable
    {
        public string Clave => "7";
        public string Nombre => "⏏  Expulsar USB de forma segura";
        public string MensajeConfirmacion => "¿Expulsar USB de forma segura?";

        public event Action? OnExpulsionExitosa;

        public void Ejecutar(string rutaUsb, IConsoleUI ui)
        {
            if (UsbEjector.Expulsar(rutaUsb, ui))
                OnExpulsionExitosa?.Invoke();
        }
    }
}