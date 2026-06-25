# Optimizar UsbOperations

Analiza `UsbDetectorConsole/Commands/UsbOperations.cs` en busca de mejoras concretas y aplícalas.

## Proceso

1. Lee el archivo completo: `UsbDetectorConsole/Commands/UsbOperations.cs`
2. Lee también `UsbDetectorConsole.Tests/UsbOperationsTests.cs` para entender qué está cubierto por tests.
3. Analiza el código buscando específicamente:

   **Duplicación de código**
   - Bloques de `Console.ForegroundColor` / `Console.WriteLine` / `Console.ResetColor()` repetidos con la misma estructura
   - Patrones de iteración sobre archivos y carpetas que se repiten entre métodos

   **Consistencia**
   - Métodos que usan `Console` directamente mezclado con llamadas a `ui` — consolidar el uso
   - Manejo de excepciones inconsistente entre métodos (algunos capturan `UnauthorizedAccessException` por separado, otros no)

   **Rendimiento**
   - Llamadas a `new FileInfo(archivo).Length` cuando ya existe una instancia `FileInfo` disponible
   - Enumeraciones que podrían usar `EnumerateFiles`/`EnumerateDirectories` en lugar de `GetFiles`/`GetDirectories` para evitar cargar todo el array en memoria

   **Legibilidad**
   - Métodos largos que pueden extraer helpers privados con nombre descriptivo
   - Magic strings o magic numbers sin nombre

4. Para cada mejora encontrada:
   - Describe qué problema resuelve (1 línea)
   - Muestra el before/after si el cambio no es trivial
   - Aplica el cambio directamente en el archivo

5. Verifica que los tests existentes siguen pasando conceptualmente (sin modificar la interfaz pública de los métodos `public static`).

6. Si un cambio afecta el output de consola que los tests verifican con `Assert.Contains(...)`, ajusta el test correspondiente para que siga siendo correcto.

## Restricciones

- No cambiar las firmas de los métodos `public static` (los commands dependen de ellas).
- No introducir nuevas dependencias de paquetes NuGet.
- Mantener el code style del proyecto: español en identificadores, Allman braces, sin comentarios obvios.
- Si $ARGUMENTS especifica un área concreta (ej: "rendimiento", "duplicacion", "consistencia"), enfoca el análisis solo en esa área.