using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Commands
{
    class CopiarMp3Command : IUsbCommand
    {
        public string Clave => "8";
        public string Nombre => "🎵 Copiar MP3s al equipo";
        public void Ejecutar(string rutaUsb, IConsoleUI ui) => UsbOperations.CopiarMp3(rutaUsb, ui);
    }
}
