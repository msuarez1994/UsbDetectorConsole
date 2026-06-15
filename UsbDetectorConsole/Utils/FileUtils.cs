namespace UsbDetectorConsole.Utils
{
    static class FileUtils
    {
        public static string FormatearTamano(long bytes)
        {
            string[] unidades = { "B", "KB", "MB", "GB", "TB" };
            double tamano = bytes;
            int i = 0;

            while (tamano >= 1024 && i < unidades.Length - 1)
            {
                tamano /= 1024;
                i++;
            }
            return $"{tamano:0.##} {unidades[i]}";
        }
    }
}