namespace UsbDetectorConsole.Detection
{
    interface IUsbDetector
    {
        event Action<string>? OnUsbConectada;
        event Action<string>? OnUsbDesconectada;
        void Iniciar();
        IReadOnlyList<string> DetectarUsbsExistentes();
    }
}
