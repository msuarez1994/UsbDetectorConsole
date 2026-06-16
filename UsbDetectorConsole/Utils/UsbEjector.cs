using System.Runtime.InteropServices;
using Serilog;
using UsbDetectorConsole.UI;

namespace UsbDetectorConsole.Utils
{
    static class UsbEjector
      {
          [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
          private static extern IntPtr CreateFile(
              string lpFileName,
              uint dwDesiredAccess,
              uint dwShareMode,
              IntPtr lpSecurityAttributes,
              uint dwCreationDisposition,
              uint dwFlagsAndAttributes,
              IntPtr hTemplateFile
          );

          [DllImport("kernel32.dll", SetLastError = true)]
          private static extern bool DeviceIoControl(
              IntPtr hDevice,
              uint dwIoControlCode,
              IntPtr lpInBuffer,
              uint nInBufferSize,
              IntPtr lpOutBuffer,
              uint nOutBufferSize,
              out uint lpBytesReturned,
              IntPtr lpOverlapped
          );

          [DllImport("kernel32.dll", SetLastError = true)]
          private static extern bool CloseHandle(IntPtr hObject);

          private const uint GENERIC_READ = 0x80000000;
          private const uint GENERIC_WRITE = 0x40000000;
          private const uint FILE_SHARE_READ = 0x1;
          private const uint FILE_SHARE_WRITE = 0x2;
          private const uint OPEN_EXISTING = 3;
          private const uint FSCTL_LOCK_VOLUME = 0x00090018;
          private const uint FSCTL_DISMOUNT_VOLUME = 0x00090020;
          private const uint IOCTL_STORAGE_EJECT_MEDIA = 0x002D4808;

          /// <summary>
          /// Intenta expulsar la USB. Retorna true si se expulsó exitosamente.
          /// </summary>
          public static bool Expulsar(string ruta, IConsoleUI ui)
          {
              string letraSinBarra = ruta.Substring(0, 2);
              string volumePath = @"\\.\" + letraSinBarra;

              Log.Information("Intentando expulsar USB {Drive}", letraSinBarra);

              IntPtr handle = CreateFile(
                  volumePath,
                  GENERIC_READ | GENERIC_WRITE,
                  FILE_SHARE_READ | FILE_SHARE_WRITE,
                  IntPtr.Zero,
                  OPEN_EXISTING,
                  0,
                  IntPtr.Zero
              );

              if (handle == new IntPtr(-1))
              {
                  int error = Marshal.GetLastWin32Error();
                  Log.Error(
                      "No se pudo abrir el volumen {Drive}, error Win32: {Error}",
                      letraSinBarra,
                      error
                  );
                  ui.MostrarError(
                      $"No se pudo acceder al volumen {letraSinBarra}. Cierra los archivos abiertos e intenta de nuevo."
                  );
                  return false;
              }

              try
              {
                  bool locked = DeviceIoControl(
                      handle, FSCTL_LOCK_VOLUME,
                      IntPtr.Zero, 0, IntPtr.Zero, 0, out _, IntPtr.Zero
                  );

                  if (!locked)
                  {
                      int error = Marshal.GetLastWin32Error();
                      Log.Warning(
                          "No se pudo bloquear el volumen {Drive}, error Win32: {Error}",
                          letraSinBarra,
                          error
                      );

                      Console.ForegroundColor = ConsoleColor.Red;
                      Console.WriteLine(
                          "\n  ❌ No se puede expulsar la USB porque hay archivos o procesos usándola."
                      );
                      Console.ForegroundColor = ConsoleColor.Yellow;
                      Console.WriteLine(
                          "  Cierra cualquier archivo, carpeta o programa abierto desde la USB e intenta de nuevo.\n"
                      );
                      Console.ResetColor();
                      return false;
                  }

                  bool dismounted = DeviceIoControl(
                      handle, FSCTL_DISMOUNT_VOLUME,
                      IntPtr.Zero, 0, IntPtr.Zero, 0, out _, IntPtr.Zero
                  );

                  if (!dismounted)
                  {
                      int error = Marshal.GetLastWin32Error();
                      Log.Warning(
                          "No se pudo desmontar el volumen {Drive}, error Win32: {Error}",
                          letraSinBarra,
                          error
                      );

                      Console.ForegroundColor = ConsoleColor.Red;
                      Console.WriteLine("\n  ❌ No se pudo desmontar la USB de forma segura.");
                      Console.ForegroundColor = ConsoleColor.Yellow;
                      Console.WriteLine(
                          "  Cierra cualquier archivo, carpeta o programa abierto desde la USB e intenta de nuevo.\n"
                      );
                      Console.ResetColor();
                      return false;
                  }

                  bool ejected = DeviceIoControl(
                      handle, IOCTL_STORAGE_EJECT_MEDIA,
                      IntPtr.Zero, 0, IntPtr.Zero, 0, out _, IntPtr.Zero
                  );

                  if (ejected)
                  {
                      Log.Information("USB {Drive} expulsada exitosamente", letraSinBarra);
                      Console.ForegroundColor = ConsoleColor.Green;
                      Console.WriteLine("\n  ✅ USB expulsada de forma segura.");
                      Console.WriteLine("  Ya puedes retirar el dispositivo.\n");
                  }
                  else
                  {
                      int error = Marshal.GetLastWin32Error();
                      Log.Error(
                          "Fallo al expulsar USB {Drive}, error Win32: {Error}",
                          letraSinBarra,
                          error
                      );
                      Console.ForegroundColor = ConsoleColor.Red;
                      Console.WriteLine(
                          "\n  ❌ No se pudo expulsar. Cierra los archivos abiertos e intenta de nuevo.\n"
                      );
                  }

                  Console.ResetColor();
                  ui.MostrarEsperandoUsb();
                  return ejected;
              }
              finally
              {
                  CloseHandle(handle);
              }
          }
      }
}
