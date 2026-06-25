using UsbDetectorConsole.Utils;
using Xunit;

namespace UsbDetectorConsole.Tests;

public class FileUtilsTests
{
    [Theory]
    [InlineData(0, "0 B")]
    [InlineData(512, "512 B")]
    [InlineData(1023, "1023 B")]
    [InlineData(1024, "1 KB")]
    [InlineData(1536, "1.5 KB")]
    [InlineData(1048576, "1 MB")]
    [InlineData(1572864, "1.5 MB")]
    [InlineData(1073741824, "1 GB")]
    [InlineData(1099511627776L, "1 TB")]
    public void FormatearTamano_RetornaFormatoCorrecto(long bytes, string esperado)
    {
        Assert.Equal(esperado, FileUtils.FormatearTamano(bytes));
    }

    [Fact]
    public void FormatearTamano_ValoresGrandes_SeExpresanEnTB()
    {
        string resultado = FileUtils.FormatearTamano(2L * 1024 * 1024 * 1024 * 1024);
        Assert.EndsWith("TB", resultado);
        Assert.StartsWith("2", resultado);
    }
}