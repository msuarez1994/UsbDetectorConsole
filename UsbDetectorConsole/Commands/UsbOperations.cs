using Serilog;  
using UsbDetectorConsole.UI;
using UsbDetectorConsole.Utils;

namespace UsbDetectorConsole.Commands
  {
      static class UsbOperations
      {
          public static void VerCarpetas(string ruta, IConsoleUI ui)
          {
              Log.Debug("Listando carpetas en {Ruta}", ruta);
              try
              {
                  string[] carpetas = Directory.GetDirectories(ruta);

                  if (carpetas.Length == 0)
                  {
                      Console.ForegroundColor = ConsoleColor.Yellow;
                      Console.WriteLine("  ⚠ No hay carpetas en la raíz.\n");
                      Console.ResetColor();
                      return;
                  }

                  Console.ForegroundColor = ConsoleColor.White;
                  Console.WriteLine($"  📁 {carpetas.Length} carpeta(s):\n");

                  foreach (string carpeta in carpetas)
                  {
                      DirectoryInfo info = new DirectoryInfo(carpeta);
                      bool esOculta = (info.Attributes & FileAttributes.Hidden) != 0;

                      Console.ForegroundColor = esOculta
                          ? ConsoleColor.DarkGray
                          : ConsoleColor.Yellow;
                      string marcaOculta = esOculta ? " [OCULTA]" : "";
                      Console.WriteLine($"    📂 {info.Name}{marcaOculta}");
                  }

                  Console.ResetColor();
                  Console.WriteLine();
              }
              catch (Exception ex)
              {
                  Log.Error(ex, "Error al listar carpetas en {Ruta}", ruta);
                  ui.MostrarError(ex.Message);
              }
          }

          public static void VerArchivos(string ruta, IConsoleUI ui)
          {
              Log.Debug("Listando archivos en {Ruta}", ruta);
              try
              {
                  string[] archivos = Directory.GetFiles(ruta);

                  if (archivos.Length == 0)
                  {
                      Console.ForegroundColor = ConsoleColor.Yellow;
                      Console.WriteLine("  ⚠ No hay archivos en la raíz.\n");
                      Console.ResetColor();
                      return;
                  }

                  Console.ForegroundColor = ConsoleColor.White;
                  Console.WriteLine($"  📄 {archivos.Length} archivo(s):\n");

                  Console.ForegroundColor = ConsoleColor.DarkGray;
                  Console.WriteLine($"    {"Nombre",-35} {"Tamaño",10}   {"Modificado",-18}");
                  Console.WriteLine($"    {new string('─', 65)}");

                  foreach (string archivo in archivos)
                  {
                      FileInfo info = new FileInfo(archivo);
                      bool esOculto = (info.Attributes & FileAttributes.Hidden) != 0;

                      Console.ForegroundColor = esOculto ? ConsoleColor.DarkGray : ConsoleColor.White;
                      string marcaOculto = esOculto ? "*" : " ";
                      Console.WriteLine(
                          $"   {marcaOculto}📄 {info.Name,-33} {FileUtils.FormatearTamano(info.Length),10}   {info.LastWriteTime:dd/MM/yy HH:mm}"
                      );
                  }

                  Console.ResetColor();
                  Console.ForegroundColor = ConsoleColor.DarkGray;
                  Console.WriteLine("\n    (* = archivo oculto)\n");
                  Console.ResetColor();
              }
              catch (Exception ex)
              {
                  Log.Error(ex, "Error al listar archivos en {Ruta}", ruta);
                  ui.MostrarError(ex.Message);
              }
          }

          public static void BuscarOcultos(string ruta, IConsoleUI ui)
          {
              try
              {
                  Console.ForegroundColor = ConsoleColor.White;
                  Console.WriteLine("  🔍 Buscando archivos y carpetas ocultas...\n");

                  int totalOcultos = 0;
                  BuscarOcultosRecursivo(ruta, ref totalOcultos);

                  Console.WriteLine();
                  Log.Information(
                      "Búsqueda de ocultos en {Ruta}: {Count} encontrados",
                      ruta,
                      totalOcultos
                  );

                  if (totalOcultos == 0)
                  {
                      Console.ForegroundColor = ConsoleColor.Green;
                      Console.WriteLine("  ✅ No se encontraron archivos ocultos.\n");
                  }
                  else
                  {
                      Console.ForegroundColor = ConsoleColor.Yellow;
                      Console.WriteLine($"  ⚠ Se encontraron {totalOcultos} elemento(s) oculto(s).");
                      Console.WriteLine("  Usa la opción 4 para desocultarlos.\n");
                  }
                  Console.ResetColor();
              }
              catch (Exception ex)
              {
                  Log.Error(ex, "Error al buscar archivos ocultos en {Ruta}", ruta);
                  ui.MostrarError(ex.Message);
              }
          }

          public static void DesocultarTodo(string ruta, IConsoleUI ui)
          {
              Console.WriteLine();
              int desocultados = 0;
              DesocultarRecursivo(ruta, ref desocultados, ui);

              Log.Information("{Count} elementos desocultados en {Ruta}", desocultados, ruta);

              Console.ForegroundColor = ConsoleColor.Green;
              Console.WriteLine($"\n  ✅ {desocultados} elemento(s) desocultado(s).\n");
              Console.ResetColor();
          }

          public static void BuscarPorNombre(string ruta, IConsoleUI ui)
          {
              Console.Write("  🔍 Escribe el nombre o parte del nombre: ");
              string? busqueda = Console.ReadLine()?.Trim();

              if (string.IsNullOrEmpty(busqueda))
              {
                  Console.WriteLine("  ⚠ Búsqueda vacía.\n");
                  return;
              }

              Console.WriteLine();
              int encontrados = 0;

              try
              {
                  foreach (string archivo in Directory.EnumerateFiles(ruta, $"*{busqueda}*", SearchOption.AllDirectories))
                  {
                      FileInfo info = new FileInfo(archivo);
                      Console.ForegroundColor = ConsoleColor.White;
                      Console.WriteLine($"    📄 {info.FullName}  ({FileUtils.FormatearTamano(info.Length)})");
                      encontrados++;
                  }
              }
              catch (UnauthorizedAccessException)
              {
                  Log.Warning("Acceso denegado al buscar archivos en {Ruta}", ruta);
              }

              try
              {
                  foreach (string carpeta in Directory.EnumerateDirectories(ruta, $"*{busqueda}*", SearchOption.AllDirectories))
                  {
                      Console.ForegroundColor = ConsoleColor.Yellow;
                      Console.WriteLine($"    📂 {carpeta}");
                      encontrados++;
                  }
              }
              catch (UnauthorizedAccessException)
              {
                  Log.Warning("Acceso denegado al buscar carpetas en {Ruta}", ruta);
              }

              Console.WriteLine();
              Log.Information(
                  "Búsqueda por nombre '{Patron}' en {Ruta}: {Count} resultados",
                  busqueda,
                  ruta,
                  encontrados
              );

              Console.ForegroundColor = encontrados > 0 ? ConsoleColor.Green : ConsoleColor.Yellow;
              Console.WriteLine(
                  $"  {(encontrados > 0 ? "✅" : "⚠")} {encontrados} resultado(s) encontrado(s).\n"
              );
              Console.ResetColor();
          }

          public static void InfoUsb(string ruta, IConsoleUI ui)
          {
              Log.Debug("Consultando info USB: {Ruta}", ruta);
              try
              {
                  DriveInfo drive = new DriveInfo(ruta.Substring(0, 1));

                  Console.ForegroundColor = ConsoleColor.White;
                  Console.WriteLine("  📊 INFORMACIÓN DE LA USB\n");
                  Console.WriteLine($"    Nombre:          {drive.VolumeLabel}");
                  Console.WriteLine($"    Letra:           {drive.Name}");
                  Console.WriteLine($"    Sistema archivo: {drive.DriveFormat}");
                  Console.WriteLine($"    Tamaño total:    {FileUtils.FormatearTamano(drive.TotalSize)}");
                  Console.WriteLine(
                      $"    Espacio usado:   {FileUtils.FormatearTamano(drive.TotalSize - drive.TotalFreeSpace)}"
                  );
                  Console.WriteLine($"    Espacio libre:   {FileUtils.FormatearTamano(drive.TotalFreeSpace)}");

                  double porcentaje =
                      (double)(drive.TotalSize - drive.TotalFreeSpace) / drive.TotalSize * 100;
                  int barraLlena = (int)(porcentaje / 5);
                  int barraVacia = 20 - barraLlena;

                  Console.Write("\n    Uso: [");
                  Console.ForegroundColor = porcentaje > 80 ? ConsoleColor.Red : ConsoleColor.Green;
                  Console.Write(new string('█', barraLlena));
                  Console.ForegroundColor = ConsoleColor.DarkGray;
                  Console.Write(new string('░', barraVacia));
                  Console.ResetColor();
                  Console.WriteLine($"] {porcentaje:0.0}%\n");
              }
              catch (Exception ex)
              {
                  Log.Error(ex, "Error al obtener info USB de {Ruta}", ruta);
                  ui.MostrarError(ex.Message);
              }
          }

          public static void CopiarMp3(string rutaUsb, IConsoleUI ui)
        {
            const int BufferSize = 4 * 1024 * 1024; // 4 MB por hilo
            const int MaxParalelo = 2;

            Console.Write("  📂 Destino (Enter = carpeta 'Musica' en el escritorio): ");
            string? inputDestino = Console.ReadLine()?.Trim();

            string destino = string.IsNullOrEmpty(inputDestino)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Musica")
                : inputDestino;

            Console.WriteLine();

            // Buscar todos los MP3 en la USB
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  🔍 Buscando archivos MP3...");

            string[] archivos;
            try
            {
                archivos = Directory.GetFiles(rutaUsb, "*.mp3", SearchOption.AllDirectories);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al buscar MP3 en {Ruta}", rutaUsb);
                ui.MostrarError(ex.Message);
                return;
            }

            if (archivos.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  ⚠ No se encontraron archivos MP3.\n");
                Console.ResetColor();
                return;
            }

            long bytesTotal = archivos.Sum(f => new FileInfo(f).Length);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  🎵 {archivos.Length} MP3(s) encontrado(s)  ({FileUtils.FormatearTamano(bytesTotal)})");
            Console.WriteLine($"  📂 Destino: {destino}\n");
            Console.ResetColor();

            Directory.CreateDirectory(destino);

            // Contadores thread-safe
            int copiados = 0;
            int errores = 0;
            long bytesCopiadosTotal = 0;
            object consoleLock = new object();
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var opciones = new ParallelOptions { MaxDegreeOfParallelism = MaxParalelo };

            Parallel.ForEach(archivos, opciones, archivo =>
            {
                try
                {
                    // Preservar estructura de carpetas relativa a la USB
                    string rutaRelativa = Path.GetRelativePath(rutaUsb, archivo);
                    string destArchivo = Path.Combine(destino, rutaRelativa);

                    Directory.CreateDirectory(Path.GetDirectoryName(destArchivo)!);

                    // Copiar con buffer grande para maximizar throughput
                    using var origen = new FileStream(archivo, FileMode.Open, FileAccess.Read,
                        FileShare.Read, BufferSize, FileOptions.SequentialScan);
                    using var dest = new FileStream(destArchivo, FileMode.Create, FileAccess.Write,
                        FileShare.None, BufferSize);

                    origen.CopyTo(dest, BufferSize);

                    long tamano = origen.Length;
                    int n = Interlocked.Increment(ref copiados);
                    Interlocked.Add(ref bytesCopiadosTotal, tamano);

                    lock (consoleLock)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"  ✅ [{n}/{archivos.Length}] {Path.GetFileName(archivo)}  ({FileUtils.FormatearTamano(tamano)})");
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    Interlocked.Increment(ref errores);
                    Log.Warning(ex, "Error copiando {Archivo}", archivo);
                    lock (consoleLock)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"  ❌ Error: {Path.GetFileName(archivo)} — {ex.Message}");
                        Console.ResetColor();
                    }
                }
            });

            sw.Stop();
            double mbps = bytesCopiadosTotal / 1024.0 / 1024.0 / sw.Elapsed.TotalSeconds;

            Console.WriteLine();
            Console.ForegroundColor = copiados > 0 ? ConsoleColor.Green : ConsoleColor.Yellow;
            Console.WriteLine($"  ✅ {copiados} archivo(s) copiado(s)  ({FileUtils.FormatearTamano(bytesCopiadosTotal)})");
            if (errores > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ❌ {errores} error(es)");
            }
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  ⏱  {sw.Elapsed.TotalSeconds:0.0}s  —  {mbps:0.0} MB/s");
            Console.ResetColor();
            Console.WriteLine();

            Log.Information(
                "CopiarMp3: {Copiados}/{Total} archivos copiados en {Segundos:0.0}s ({Mbps:0.0} MB/s) desde {Usb} hacia {Destino}",
                copiados, archivos.Length, sw.Elapsed.TotalSeconds, mbps, rutaUsb, destino
            );
        }

        public static void LimpiarBasura(string ruta, IConsoleUI ui)
        {
            Log.Debug("Limpiando archivos basura en {Ruta}", ruta);

            var archivosBasura = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Thumbs.db", ".DS_Store", "desktop.ini"
            };
            var carpetasBasura = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "System Volume Information"
            };

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  🗑  Buscando archivos basura del sistema...\n");
            Console.ResetColor();

            int eliminados = 0;
            LimpiarBasuraRecursivo(ruta, archivosBasura, carpetasBasura, ref eliminados, ui);

            Console.WriteLine();
            Log.Information("Limpieza de basura en {Ruta}: {Count} elemento(s) eliminado(s)", ruta, eliminados);

            Console.ForegroundColor = eliminados > 0 ? ConsoleColor.Green : ConsoleColor.Yellow;
            Console.WriteLine($"  {(eliminados > 0 ? "✅" : "⚠")} {eliminados} elemento(s) eliminado(s).\n");
            Console.ResetColor();
        }

        private static void LimpiarBasuraRecursivo(
            string ruta,
            HashSet<string> archivosBasura,
            HashSet<string> carpetasBasura,
            ref int contador,
            IConsoleUI ui)
        {
            try
            {
                foreach (string archivo in Directory.EnumerateFiles(ruta))
                {
                    if (!archivosBasura.Contains(Path.GetFileName(archivo)))
                        continue;

                    try
                    {
                        File.Delete(archivo);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"    🗑  Eliminado: {archivo}");
                        contador++;
                    }
                    catch (Exception ex)
                    {
                        Log.Warning(ex, "No se pudo eliminar {Archivo}", archivo);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"    ❌ Sin permiso: {archivo}");
                    }
                    Console.ResetColor();
                }

                foreach (string carpeta in Directory.EnumerateDirectories(ruta))
                {
                    if (carpetasBasura.Contains(Path.GetFileName(carpeta)))
                    {
                        try
                        {
                            Directory.Delete(carpeta, recursive: true);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"    🗑  Eliminada: {carpeta}  (carpeta)");
                            contador++;
                        }
                        catch (Exception ex)
                        {
                            Log.Warning(ex, "No se pudo eliminar carpeta {Carpeta}", carpeta);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"    ❌ Sin permiso: {carpeta}");
                        }
                        Console.ResetColor();
                    }
                    else
                    {
                        LimpiarBasuraRecursivo(carpeta, archivosBasura, carpetasBasura, ref contador, ui);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Log.Warning("Acceso denegado al limpiar en {Ruta}", ruta);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al limpiar basura en {Ruta}", ruta);
                ui.MostrarError(ex.Message);
            }
        }

        private static void BuscarOcultosRecursivo(string ruta, ref int contador)
          {
              try
              {
                  foreach (string archivo in Directory.EnumerateFiles(ruta))
                  {
                      FileInfo info = new FileInfo(archivo);
                      if ((info.Attributes & FileAttributes.Hidden) != 0)
                      {
                          Console.ForegroundColor = ConsoleColor.Red;
                          Console.Write("    👁 [OCULTO] ");
                          Console.ForegroundColor = ConsoleColor.White;
                          Console.WriteLine($"{info.FullName}  ({FileUtils.FormatearTamano(info.Length)})");
                          contador++;
                      }
                  }

                  foreach (string carpeta in Directory.EnumerateDirectories(ruta))
                  {
                      DirectoryInfo info = new DirectoryInfo(carpeta);
                      if ((info.Attributes & FileAttributes.Hidden) != 0)
                      {
                          Console.ForegroundColor = ConsoleColor.Red;
                          Console.Write("    👁 [OCULTA] ");
                          Console.ForegroundColor = ConsoleColor.White;
                          Console.WriteLine($"{info.FullName}  (carpeta)");
                          contador++;
                      }

                      BuscarOcultosRecursivo(carpeta, ref contador);
                  }
              }
              catch (UnauthorizedAccessException)
              {
                  Log.Warning("Acceso denegado al buscar ocultos en {Ruta}", ruta);
              }
          }

          private static void DesocultarRecursivo(string ruta, ref int contador, IConsoleUI ui)
          {
              try
              {
                  foreach (string archivo in Directory.EnumerateFiles(ruta))
                  {
                      FileInfo info = new FileInfo(archivo);
                      if ((info.Attributes & FileAttributes.Hidden) != 0)
                      {
                          info.Attributes &= ~FileAttributes.Hidden;
                          info.Attributes &= ~FileAttributes.System;

                          Console.ForegroundColor = ConsoleColor.Green;
                          Console.WriteLine($"    🔓 Desocultado: {info.Name}");
                          contador++;
                      }
                  }

                  foreach (string carpeta in Directory.EnumerateDirectories(ruta))
                  {
                      DirectoryInfo info = new DirectoryInfo(carpeta);
                      if ((info.Attributes & FileAttributes.Hidden) != 0)
                      {
                          info.Attributes &= ~FileAttributes.Hidden;
                          info.Attributes &= ~FileAttributes.System;

                          Console.ForegroundColor = ConsoleColor.Green;
                          Console.WriteLine($"    🔓 Desocultada: {info.Name}  (carpeta)");
                          contador++;
                      }

                      DesocultarRecursivo(carpeta, ref contador, ui);
                  }
              }
              catch (UnauthorizedAccessException)
              {
                  Log.Warning("Acceso denegado al desocultar en {Ruta}", ruta);
                  Console.ForegroundColor = ConsoleColor.Red;
                  Console.WriteLine($"    ⛔ Sin permiso: {ruta}");
              }
              catch (Exception ex)
              {
                  Log.Error(ex, "Error al desocultar en {Ruta}", ruta);
                  ui.MostrarError(ex.Message);
              }
          }
      }
  }