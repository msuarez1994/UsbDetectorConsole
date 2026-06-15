using UsbDetectorConsole.Commands;

namespace UsbDetectorConsole.UI
  {
      class ConsoleUI : IConsoleUI
      {
          private const string MensajeEsperandoUsb = "  Esperando conexión USB...\n";

          public void Escribir(string mensaje, ConsoleColor color = ConsoleColor.White)
          {
              Console.ForegroundColor = color;
              Console.Write(mensaje);
              Console.ResetColor();
          }

          public void EscribirLinea(string mensaje, ConsoleColor color = ConsoleColor.White)
          {
              Console.ForegroundColor = color;
              Console.WriteLine(mensaje);
              Console.ResetColor();
          }

          public void MostrarBanner()
          {
              Console.ForegroundColor = ConsoleColor.Cyan;
              Console.WriteLine("╔══════════════════════════════════════════╗");
              Console.WriteLine("║          USB MANAGER - CONSOLA           ║");
              Console.WriteLine("╚══════════════════════════════════════════╝");
              Console.ResetColor();
              Console.WriteLine();
          }

          public void MostrarMenu(IEnumerable<IUsbCommand> comandos)
          {
              Console.ForegroundColor = ConsoleColor.Cyan;
              Console.WriteLine("  ┌────────────────────────────────────────┐");
              Console.WriteLine("  │           MENÚ DE OPCIONES             │");
              Console.WriteLine("  ├────────────────────────────────────────┤");

              foreach (var cmd in comandos)
              {
                  string linea = $"  {cmd.Clave}. {cmd.Nombre}";
                  Console.WriteLine($"  │{linea.PadRight(40)}│");
              }

              string salir = "  0. ❌ Salir";
              Console.WriteLine($"  │{salir.PadRight(40)}│");
              Console.WriteLine("  └────────────────────────────────────────┘");
              Console.ResetColor();
              Console.Write("\n  Elige una opción: ");
          }

          public void MostrarEsperandoUsb()
          {
              Console.WriteLine(MensajeEsperandoUsb);
          }

          public void MostrarError(string mensaje)
          {
              Console.ForegroundColor = ConsoleColor.Red;
              Console.WriteLine($"  ❌ Error: {mensaje}\n");
              Console.ResetColor();
          }

          public bool PedirConfirmacion(string mensaje)
          {
              Console.ForegroundColor = ConsoleColor.Yellow;
              Console.Write($"  ⚠ {mensaje} (s/n): ");
              Console.ResetColor();

              string? respuesta = Console.ReadLine()?.Trim().ToLower();
              if (respuesta != "s")
              {
                  Console.WriteLine("  Operación cancelada.\n");
                  return false;
              }

              return true;
          }

          public string? LeerEntrada(string? prompt = null)
          {
              if (prompt != null)
                  Console.Write(prompt);

              return Console.ReadLine()?.Trim();
          }
      }
  }