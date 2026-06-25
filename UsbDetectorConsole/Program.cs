using Serilog;
using UsbDetectorConsole.UI;
using UsbDetectorConsole.Detection;
using UsbDetectorConsole.Commands;

namespace UsbDetectorConsole
{
    static class Program
    {
        // Variable global para saber qué USB está conectada
        static string? usbActual;
        
        // Señal para terminar la aplicación de forma controlada
        static readonly ManualResetEventSlim exitSignal = new ManualResetEventSlim(false);
        
        static readonly IConsoleUI ui = new ConsoleUI();
        static readonly IUsbDetector detector = new UsbWatcher();
        static readonly List<IUsbCommand> comandos = CrearComandos();
        
        static List<IUsbCommand> CrearComandos()
        {
            var expulsar = new ExpulsarUsbCommand();
            expulsar.OnExpulsionExitosa += () => usbActual = null;

            return new List<IUsbCommand>
            {
                new VerCarpetasCommand(),
                new VerArchivosCommand(),
                new BuscarOcultosCommand(),
                new DesocultarCommand(),
                new BuscarPorNombreCommand(),
                new InfoUsbCommand(),
                new CopiarMp3Command(),
                new LimpiarBasuraCommand(),
                expulsar
            };
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Warning)
                .WriteTo.File(
                    "logs/usbmanager-.log",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();

            try
            {
                Console.Title = "USB Manager - Consola";
                ui.MostrarBanner();
                Log.Information("Aplicación USB Manager iniciada");

                // Suscribirse a eventos USB
                detector.OnUsbConectada += ruta =>
                {
                    usbActual = ruta;
                    ui.EscribirLinea($"\n  ✅ USB CONECTADA: {ruta}\n", ConsoleColor.Green);

                    Thread menuThread = new Thread(() => EjecutarMenu());
                    menuThread.IsBackground = true;
                    menuThread.Start();
                };

                detector.OnUsbDesconectada += ruta =>
                {
                    usbActual = null;
                    ui.EscribirLinea($"\n  ❌ USB DESCONECTADA: {ruta}", ConsoleColor.Red);
                    ui.MostrarEsperandoUsb();
                };

                detector.Iniciar();

                // Detectar USB ya conectada
                string? usbExistente = detector.DetectarUsbExistente();
                if (usbExistente != null)
                {
                    usbActual = usbExistente;
                    ui.EscribirLinea($"  ✅ USB DETECTADA: {usbActual}\n", ConsoleColor.Green);

                    Thread menuThread = new Thread(() => EjecutarMenu());
                    menuThread.IsBackground = true;
                    menuThread.Start();
                }
                else
                {
                    ui.MostrarEsperandoUsb();
                }

                exitSignal.Wait();
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
        
        static void EjecutarMenu()
        {
            var lookup = comandos.ToDictionary(c => c.Clave);
            while (usbActual != null)
            {
                ui.MostrarMenu(comandos);
                string? opcion = ui.LeerEntrada();

                Console.WriteLine();
                Log.Debug("Opción seleccionada: {Opcion}", opcion);

                if (opcion == "0")
                {
                    Log.Information("Aplicación cerrada por el usuario");
                    exitSignal.Set();
                    return;
                }

                if (opcion != null && lookup.TryGetValue(opcion, out var comando))
                {
                    if (comando is IConfirmable confirmable
                        && !ui.PedirConfirmacion(confirmable.MensajeConfirmacion))
                    {
                        continue;
                    }

                    comando.Ejecutar(usbActual, ui);

                    if (comando is ExpulsarUsbCommand { FueExpulsada: true })
                        return;
                }
                else
                {
                    ui.EscribirLinea("  ⚠ Opción no válida.\n", ConsoleColor.Red);
                }
            }
        }
        
    }
}
