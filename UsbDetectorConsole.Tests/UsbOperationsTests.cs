using UsbDetectorConsole.Commands;
using Xunit;

namespace UsbDetectorConsole.Tests;

public class UsbOperationsTests : IDisposable
{
    private readonly string _tempDir;
    private readonly FakeConsoleUI _ui;
    private readonly TextWriter _originalOut;
    private readonly TextReader _originalIn;

    public UsbOperationsTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "UsbTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _ui = new FakeConsoleUI();
        _originalOut = Console.Out;
        _originalIn = Console.In;
    }

    public void Dispose()
    {
        Console.SetOut(_originalOut);
        Console.SetIn(_originalIn);
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    private StringWriter RedirectConsoleOut()
    {
        var sw = new StringWriter();
        Console.SetOut(sw);
        return sw;
    }

    // ──────────── VerCarpetas ────────────

    [Fact]
    public void VerCarpetas_SinSubcarpetas_IndicaQueNoHayCarpetas()
    {
        using var salida = RedirectConsoleOut();
        UsbOperations.VerCarpetas(_tempDir, _ui);
        Assert.Contains("No hay carpetas", salida.ToString());
    }

    [Fact]
    public void VerCarpetas_ConSubcarpetas_LasListaTodas()
    {
        Directory.CreateDirectory(Path.Combine(_tempDir, "Documentos"));
        Directory.CreateDirectory(Path.Combine(_tempDir, "Fotos"));
        using var salida = RedirectConsoleOut();

        UsbOperations.VerCarpetas(_tempDir, _ui);

        string texto = salida.ToString();
        Assert.Contains("2 carpeta(s)", texto);
        Assert.Contains("Documentos", texto);
        Assert.Contains("Fotos", texto);
    }

    [Fact]
    public void VerCarpetas_RutaInexistente_ReportaError()
    {
        UsbOperations.VerCarpetas(Path.Combine(_tempDir, "no_existe"), _ui);
        Assert.True(_ui.ErroresReportados > 0);
    }

    // ──────────── VerArchivos ────────────

    [Fact]
    public void VerArchivos_SinArchivos_IndicaQueNoHayArchivos()
    {
        using var salida = RedirectConsoleOut();
        UsbOperations.VerArchivos(_tempDir, _ui);
        Assert.Contains("No hay archivos", salida.ToString());
    }

    [Fact]
    public void VerArchivos_ConArchivos_LosListaTodos()
    {
        File.WriteAllText(Path.Combine(_tempDir, "notas.txt"), "texto");
        File.WriteAllText(Path.Combine(_tempDir, "foto.png"), "imagen");
        using var salida = RedirectConsoleOut();

        UsbOperations.VerArchivos(_tempDir, _ui);

        string texto = salida.ToString();
        Assert.Contains("2 archivo(s)", texto);
        Assert.Contains("notas.txt", texto);
        Assert.Contains("foto.png", texto);
    }

    [Fact]
    public void VerArchivos_RutaInexistente_ReportaError()
    {
        UsbOperations.VerArchivos(Path.Combine(_tempDir, "no_existe"), _ui);
        Assert.True(_ui.ErroresReportados > 0);
    }

    // ──────────── BuscarOcultos ────────────

    [Fact]
    public void BuscarOcultos_SinOcultos_MuestraMensajeLimpio()
    {
        File.WriteAllText(Path.Combine(_tempDir, "visible.txt"), "x");
        using var salida = RedirectConsoleOut();

        UsbOperations.BuscarOcultos(_tempDir, _ui);

        Assert.Contains("No se encontraron archivos ocultos", salida.ToString());
    }

    [Fact]
    public void BuscarOcultos_ConArchivoOculto_MuestraConteo()
    {
        CrearArchivoOculto("oculto.txt");
        using var salida = RedirectConsoleOut();

        UsbOperations.BuscarOcultos(_tempDir, _ui);

        Assert.Contains("1 elemento(s) oculto(s)", salida.ToString());
    }

    // ──────────── DesocultarTodo ────────────

    [Fact]
    public void DesocultarTodo_SinOcultos_MuestraCeroDesocultados()
    {
        File.WriteAllText(Path.Combine(_tempDir, "visible.txt"), "x");
        using var salida = RedirectConsoleOut();

        UsbOperations.DesocultarTodo(_tempDir, _ui);

        Assert.Contains("0 elemento(s) desocultado(s)", salida.ToString());
    }

    [Fact]
    public void DesocultarTodo_ArchivoOculto_EliminaAtributoYReportaConteo()
    {
        string ruta = CrearArchivoOculto("oculto.txt");
        using var salida = RedirectConsoleOut();

        UsbOperations.DesocultarTodo(_tempDir, _ui);

        // En Windows el atributo se limpia realmente; en macOS es basado en nombre (no se puede cambiar sin renombrar)
        if (OperatingSystem.IsWindows())
            Assert.Equal(0, (int)(File.GetAttributes(ruta) & FileAttributes.Hidden));

        Assert.Contains("1 elemento(s) desocultado(s)", salida.ToString());
    }

    [Fact]
    public void DesocultarTodo_CarpetaOculta_LaReportaComoDesocultada()
    {
        string rutaCarpeta = CrearCarpetaOculta("carpetaOculta");
        using var salida = RedirectConsoleOut();

        UsbOperations.DesocultarTodo(_tempDir, _ui);

        if (OperatingSystem.IsWindows())
            Assert.Equal(0, (int)(new DirectoryInfo(rutaCarpeta).Attributes & FileAttributes.Hidden));

        Assert.Contains("1 elemento(s) desocultado(s)", salida.ToString());
    }

    // ──────────── BuscarPorNombre ────────────

    [Fact]
    public void BuscarPorNombre_EntradaVacia_MuestraAdvertencia()
    {
        Console.SetIn(new StringReader(""));
        using var salida = RedirectConsoleOut();

        UsbOperations.BuscarPorNombre(_tempDir, _ui);

        Assert.Contains("Búsqueda vacía", salida.ToString());
    }

    [Fact]
    public void BuscarPorNombre_PatronCoincideConArchivo_MuestraResultado()
    {
        File.WriteAllText(Path.Combine(_tempDir, "cancion.mp3"), "audio");
        File.WriteAllText(Path.Combine(_tempDir, "video.mp4"), "video");
        Console.SetIn(new StringReader("cancion"));
        using var salida = RedirectConsoleOut();

        UsbOperations.BuscarPorNombre(_tempDir, _ui);

        string texto = salida.ToString();
        Assert.Contains("cancion.mp3", texto);
        Assert.Contains("1 resultado(s)", texto);
    }

    [Fact]
    public void BuscarPorNombre_SinCoincidencias_MuestraCeroResultados()
    {
        File.WriteAllText(Path.Combine(_tempDir, "archivo.txt"), "x");
        Console.SetIn(new StringReader("zzz_no_existe"));
        using var salida = RedirectConsoleOut();

        UsbOperations.BuscarPorNombre(_tempDir, _ui);

        Assert.Contains("0 resultado(s)", salida.ToString());
    }

    // ──────────── CopiarMp3 ────────────

    [Fact]
    public void CopiarMp3_SinArchivosMp3_MuestraAdvertencia()
    {
        File.WriteAllText(Path.Combine(_tempDir, "nota.txt"), "x");
        Console.SetIn(new StringReader(Path.Combine(_tempDir, "destino")));
        using var salida = RedirectConsoleOut();

        UsbOperations.CopiarMp3(_tempDir, _ui);

        Assert.Contains("No se encontraron archivos MP3", salida.ToString());
    }

    [Fact]
    public void CopiarMp3_ConArchivosMp3_LosCopiaalDestino()
    {
        File.WriteAllText(Path.Combine(_tempDir, "cancion.mp3"), "audio content");
        string destino = Path.Combine(_tempDir, "destino");
        Console.SetIn(new StringReader(destino));
        using var salida = RedirectConsoleOut();

        UsbOperations.CopiarMp3(_tempDir, _ui);

        Assert.True(File.Exists(Path.Combine(destino, "cancion.mp3")));
        Assert.Contains("archivo(s) copiado(s)", salida.ToString());
    }

    // ──────────── LimpiarBasura ────────────

    [Fact]
    public void LimpiarBasura_SinArchivosBasura_MuestraCeroEliminados()
    {
        File.WriteAllText(Path.Combine(_tempDir, "documento.txt"), "x");
        using var salida = RedirectConsoleOut();

        UsbOperations.LimpiarBasura(_tempDir, _ui);

        Assert.Contains("0 elemento(s) eliminado(s)", salida.ToString());
        Assert.True(File.Exists(Path.Combine(_tempDir, "documento.txt")));
    }

    [Theory]
    [InlineData("Thumbs.db")]
    [InlineData(".DS_Store")]
    [InlineData("desktop.ini")]
    public void LimpiarBasura_ArchivoBasuraEnRaiz_EliminaYReportaConteo(string nombreBasura)
    {
        File.WriteAllText(Path.Combine(_tempDir, nombreBasura), "basura");
        using var salida = RedirectConsoleOut();

        UsbOperations.LimpiarBasura(_tempDir, _ui);

        Assert.False(File.Exists(Path.Combine(_tempDir, nombreBasura)));
        Assert.Contains("1 elemento(s) eliminado(s)", salida.ToString());
    }

    [Fact]
    public void LimpiarBasura_ArchivoBasuraEnSubcarpeta_EliminaRecursivamente()
    {
        string sub = Path.Combine(_tempDir, "Fotos");
        Directory.CreateDirectory(sub);
        File.WriteAllText(Path.Combine(sub, "Thumbs.db"), "basura");
        using var salida = RedirectConsoleOut();

        UsbOperations.LimpiarBasura(_tempDir, _ui);

        Assert.False(File.Exists(Path.Combine(sub, "Thumbs.db")));
        Assert.Contains("1 elemento(s) eliminado(s)", salida.ToString());
    }

    [Fact]
    public void LimpiarBasura_CarpetaSystemVolumeInformation_EliminaCarpetaCompleta()
    {
        string svi = Path.Combine(_tempDir, "System Volume Information");
        Directory.CreateDirectory(svi);
        File.WriteAllText(Path.Combine(svi, "tracking.log"), "sistema");
        using var salida = RedirectConsoleOut();

        UsbOperations.LimpiarBasura(_tempDir, _ui);

        Assert.False(Directory.Exists(svi));
        Assert.Contains("1 elemento(s) eliminado(s)", salida.ToString());
    }

    [Fact]
    public void LimpiarBasura_VariosArchivosBasura_ReportaTotalCorrecto()
    {
        File.WriteAllText(Path.Combine(_tempDir, "Thumbs.db"), "b");
        File.WriteAllText(Path.Combine(_tempDir, ".DS_Store"), "b");
        File.WriteAllText(Path.Combine(_tempDir, "desktop.ini"), "b");
        File.WriteAllText(Path.Combine(_tempDir, "foto.jpg"), "foto real");
        using var salida = RedirectConsoleOut();

        UsbOperations.LimpiarBasura(_tempDir, _ui);

        Assert.Contains("3 elemento(s) eliminado(s)", salida.ToString());
        Assert.True(File.Exists(Path.Combine(_tempDir, "foto.jpg")));
    }

    // ──────────── Helpers ────────────

    // En Windows: archivo normal con FileAttributes.Hidden
    // En macOS/Linux: nombre con '.' al inicio (detectado como Hidden por .NET)
    private string CrearArchivoOculto(string nombre)
    {
        string nombreFinal = OperatingSystem.IsWindows() ? nombre : $".{nombre}";
        string ruta = Path.Combine(_tempDir, nombreFinal);
        File.WriteAllText(ruta, "x");
        if (OperatingSystem.IsWindows())
            File.SetAttributes(ruta, File.GetAttributes(ruta) | FileAttributes.Hidden);
        return ruta;
    }

    private string CrearCarpetaOculta(string nombre)
    {
        string nombreFinal = OperatingSystem.IsWindows() ? nombre : $".{nombre}";
        string ruta = Path.Combine(_tempDir, nombreFinal);
        Directory.CreateDirectory(ruta);
        if (OperatingSystem.IsWindows())
            new DirectoryInfo(ruta).Attributes |= FileAttributes.Hidden;
        return ruta;
    }
}