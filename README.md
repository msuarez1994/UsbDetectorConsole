# USB Detector Console

Aplicacion de consola para Windows que detecta memorias USB conectadas y ofrece herramientas basicas para inspeccionar, limpiar, copiar archivos y expulsar el dispositivo de forma segura.

## Caracteristicas

- Deteccion automatica de USB conectadas.
- Deteccion de USB ya conectada al iniciar la aplicacion.
- Menu interactivo en consola.
- Listado de carpetas en la raiz de la USB.
- Listado de archivos con tamano, fecha de modificacion e indicador de ocultos.
- Busqueda recursiva de archivos y carpetas ocultas.
- Desocultado recursivo de archivos y carpetas.
- Busqueda de archivos y carpetas por nombre.
- Consulta de informacion de la unidad: etiqueta, letra, sistema de archivos, espacio total, usado y libre.
- Copia de archivos `.mp3` al equipo preservando la estructura de carpetas.
- Expulsion segura de la USB mediante API nativa de Windows.
- Logging con Serilog en consola y archivos diarios.

## Requisitos

- Windows.
- .NET 8 SDK para compilar o ejecutar desde codigo fuente.
- Permisos suficientes para leer la USB y expulsar unidades removibles.

> El proyecto esta configurado como `net8.0-windows` y usa llamadas nativas de Windows (`kernel32.dll`), por lo que no esta pensado para ejecutarse en macOS o Linux.

## Instalacion

Clona o descarga el proyecto y entra al directorio raiz:

```bash
cd UsbDetectorConsole
```

Restaura dependencias:

```bash
dotnet restore
```

Compila el proyecto:

```bash
dotnet build
```

Ejecuta la aplicacion:

```bash
dotnet run --project UsbDetectorConsole/UsbDetectorConsole.csproj
```

## Uso

Al iniciar, la aplicacion espera una memoria USB. Si ya hay una conectada, la detecta automaticamente.

Cuando se detecta una USB, se muestra un menu con las siguientes opciones:

| Opcion | Accion |
|--------|--------|
| 1 | Ver carpetas |
| 2 | Ver archivos |
| 3 | Buscar archivos ocultos |
| 4 | Desocultar todo |
| 5 | Buscar archivos por nombre |
| 6 | Ver informacion de la USB |
| 7 | Expulsar USB de forma segura |
| 8 | Copiar MP3s al equipo |
| 0 | Salir |

### Copiar MP3s

La opcion de copia busca archivos `.mp3` de forma recursiva en la USB.

Si no se especifica una carpeta destino, los archivos se copian por defecto a:

```text
Escritorio/Musica
```

La copia preserva la estructura relativa de carpetas dentro de la USB.

### Desocultar archivos

La opcion de desocultar recorre la USB de forma recursiva y remueve los atributos:

- `Hidden`
- `System`

Esta operacion solicita confirmacion antes de ejecutarse.

### Expulsion segura

La expulsion segura intenta:

1. Abrir el volumen.
2. Bloquear la unidad.
3. Desmontar el volumen.
4. Enviar la orden de expulsion.

Si hay archivos abiertos o procesos usando la USB, la expulsion puede fallar.

## Logs

La aplicacion usa Serilog para registrar eventos y errores.

Los logs se generan en:

```text
logs/usbmanager-.log
```

con rotacion diaria.

## Estructura del proyecto

```text
UsbDetectorConsole/
  Program.cs
  Detection/
    IUsbDetector.cs
    UsbWatcher.cs
  Commands/
    IUsbCommand.cs
    IConfirmable.cs
    UsbOperations.cs
    VerCarpetasCommand.cs
    VerArchivosCommand.cs
    BuscarOcultosCommand.cs
    DesocultarCommand.cs
    BuscarPorNombreCommand.cs
    InfoUsbCommand.cs
    CopiarMp3Command.cs
    ExpulsarUsbCommand.cs
  UI/
    IConsoleUI.cs
    ConsoleUI.cs
  Utils/
    FileUtils.cs
    UsbEjector.cs
```

## Arquitectura

El proyecto esta organizado aplicando principios SOLID:

- `Program.cs` actua como orquestador principal.
- `UsbWatcher` se encarga unicamente de detectar conexion y desconexion de USB.
- Cada opcion del menu esta representada como un comando que implementa `IUsbCommand`.
- Las operaciones sobre archivos viven en `UsbOperations`.
- La interfaz de consola esta abstraida mediante `IConsoleUI`.
- La expulsion segura esta aislada en `UsbEjector`.

Esta separacion facilita agregar nuevas opciones al menu sin modificar la logica principal.

## Publicacion

El proyecto esta configurado para publicacion self-contained y AOT.

### Publicar para Windows x64

Genera una version de Release para Windows x64:

```bash
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64
```

El ejecutable se generara dentro de:

```text
UsbDetectorConsole/bin/Release/net8.0-windows/win-x64/publish/
```

### Publicar en una carpeta especifica

Usa `-o` para indicar una carpeta de salida mas comoda:

```bash
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64 -o publish/win-x64
```

Despues puedes ejecutar:

```bash
publish/win-x64/UsbDetectorConsole.exe
```

### Publicar como self-contained

Incluye el runtime de .NET dentro de la publicacion. Esto permite ejecutar la app en equipos Windows que no tengan .NET instalado:

```bash
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64 --self-contained true -o publish/self-contained
```

### Publicar dependiente del runtime instalado

Genera una publicacion mas ligera, pero el equipo destino debe tener instalado el runtime de .NET 8:

```bash
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64 --self-contained false -o publish/framework-dependent
```

### Publicar en un solo archivo

Para generar un ejecutable mas facil de distribuir, activa `PublishSingleFile`:

```bash
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64 -p:PublishSingleFile=true -o publish/single-file
```

> Nota: en el archivo `.csproj` la propiedad `PublishSingleFile` esta comentada. Puedes activarla en el comando, como en el ejemplo anterior, o descomentarla directamente en el proyecto.

### Publicar sin AOT

Si necesitas diagnosticar problemas de compatibilidad o reducir complejidad durante pruebas, puedes desactivar AOT desde la linea de comandos:

```bash
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64 -p:PublishAot=false -o publish/no-aot
```

### Limpiar antes de publicar

Si quieres partir de una compilacion limpia:

```bash
dotnet clean
dotnet publish UsbDetectorConsole/UsbDetectorConsole.csproj -c Release -r win-x64 -o publish/win-x64
```

## Dependencias

- [Serilog](https://serilog.net/)
- Serilog.Sinks.Console
- Serilog.Sinks.File
- Spectre.Console

## Notas de seguridad

Esta herramienta modifica atributos de archivos cuando se usa la opcion de desocultar. Usala unicamente sobre dispositivos propios o con autorizacion.

La expulsion segura puede requerir cerrar archivos abiertos o procesos que esten usando la unidad USB.
