using UsbDetectorConsole.UI;
using UsbDetectorConsole.Utils;

namespace UsbDetectorConsole.Commands
{
    class ExpulsarUsbCommand : IUsbCommand, IConfirmable
    {
        public string Clave => "7";
        public string Nombre => "⏏  Expulsar USB de forma segura";
        public string MensajeConfirmacion => "¿Expulsar USB de forma segura?";
        public bool FueExpulsada { get; private set; }

        public event Action<string>? OnExpulsionExitosa;

        public void Ejecutar(string rutaUsb, IConsoleUI ui)
        {
            FueExpulsada = UsbEjector.Expulsar(rutaUsb, ui);
            if (FueExpulsada)
                OnExpulsionExitosa?.Invoke(rutaUsb);
        }
    }
}
