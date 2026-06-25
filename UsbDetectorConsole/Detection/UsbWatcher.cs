using Serilog;

namespace UsbDetectorConsole.Detection
{
    class UsbWatcher : IUsbDetector
    {
        public event Action<string>? OnUsbConectada;
        public event Action<string>? OnUsbDesconectada;

        private static readonly TimeSpan IntervaloPoll = TimeSpan.FromSeconds(1);

        public void Iniciar()
        {
            var conocidas = ObtenerRemovibles();

            Task.Run(async () =>
            {
                while (true)
                {
                    await Task.Delay(IntervaloPoll);

                    var actuales = ObtenerRemovibles();

                    foreach (var nueva in actuales.Except(conocidas))
                    {
                        Log.Information("USB conectada: {Drive}", nueva);
                        OnUsbConectada?.Invoke(nueva);
                    }

                    foreach (var retirada in conocidas.Except(actuales))
                    {
                        Log.Information("USB desconectada: {Drive}", retirada);
                        OnUsbDesconectada?.Invoke(retirada);
                    }

                    conocidas = actuales;
                }
            });
        }

        public IReadOnlyList<string> DetectarUsbsExistentes()
        {
            var drives = ObtenerRemovibles().ToList();

            if (drives.Count == 0)
                Log.Debug("No se encontró ninguna USB conectada al iniciar");
            else
                foreach (var drive in drives)
                    Log.Information("USB ya conectada al iniciar: {Drive}", drive);

            return drives;
        }

        private static HashSet<string> ObtenerRemovibles() =>
            DriveInfo.GetDrives()
                .Where(d => d.DriveType == DriveType.Removable && d.IsReady)
                .Select(d => d.Name)
                .ToHashSet();
    }
}
