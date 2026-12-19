# Entrega de la fase 1

## Implementación

Barra vertical sin marco, tres grupos, acceso rápido, reloj y calendario mensual navegable. Explorador y navegador predeterminado se abren mediante el shell de Windows. Visual Studio Code, Spotify y Discord se buscan mediante rutas registradas, PATH y accesos del menú Inicio. Spotify también admite su protocolo registrado. Las opciones no encontradas aparecen deshabilitadas. El navegador abre una página de ejemplo mediante el manejador HTTPS predeterminado.

Los temas Sakura, Lunar y Minimal cambian en ejecución. La configuración permite ajustar posición, separación, ancho, iconos, opacidad, animaciones y formato horario. El guardado JSON utiliza un archivo temporal y reemplazo. Los archivos corruptos se conservan con un nombre único y se recuperan los valores predeterminados.

## Arquitectura y archivos

La solución `LunaShell.slnx` contiene App, Core y Core.Tests. App organiza Views, ViewModels, Models, Services, Commands y Resources. La configuración se representa mediante modelos inmutables en Core. La integración Win32 permanece en App por su tamaño actual. La posición usa píxeles físicos y escala del monitor. No se registra una AppBar.

Se añadieron los proyectos bajo `src/` y `tests/`, recursos XAML, manifiesto DPI, `global.json`, `.gitignore` y `assets/README.md`. Se actualizaron README y AGENTS y se añadió este informe. La documentación de fase 0 se conserva como propuesta inicial.

## Entorno y compilación

Winget registró SDK 10.0.405, aunque el SDK global no apareció en `dotnet --list-sdks`. Se instaló también el SDK oficial 10.0.405 en `.dotnet` mediante el instalador de Microsoft. El SDK 8 permanece instalado. Se usó el SDK local para restaurar, compilar y probar. No se modificó el registro desde la aplicación.

- `dotnet restore LunaShell.slnx` terminó correctamente.
- `dotnet build LunaShell.slnx --no-restore` terminó con cero errores y advertencias.
- `dotnet test LunaShell.slnx --no-build --no-restore` superó 11 pruebas.

## Verificación visual

El diagnóstico ejecutó las vistas WPF y produjo [Sakura](screenshots/bar-sakura.png), [Lunar](screenshots/bar-lunar.png), [calendario](screenshots/calendar.png) y [configuración](screenshots/settings.png). Son renderizados de las vistas reales, sin el escritorio circundante. Se ejercitaron cambios de tema y preferencias mediante el diagnóstico y se verificó la persistencia en pruebas unitarias.

La herramienta de interacción no pudo seleccionar la ventana auxiliar. Quedan pendientes las pruebas manuales de clics y teclado en el escritorio, apertura efectiva de cada aplicación, maximización, pantalla completa, cambios físicos de DPI y resolución, y reinicio interactivo. La detección de pantalla completa depende de la ventana en primer plano y puede fallar en escenarios exclusivos o superposiciones. No se verificó la coexistencia real con Wallpaper Engine. No se controló ni modificó Wallpaper Engine.

## Rendimiento

Los resultados del último diagnóstico están en [diagnostic.txt](screenshots/diagnostic.txt). Se mide el tiempo desde el inicio del proceso hasta ContentRendered. Se calcula CPU mediante la diferencia de TotalProcessorTime dividida por tiempo transcurrido y número de procesadores lógicos. Se registra memoria de trabajo y privada después de muestras de cinco segundos con animaciones activadas y desactivadas.

Estas muestras breves se obtuvieron en el entorno de ejecución disponible, con vistas de diagnóstico abiertas previamente. No representan una medición prolongada en el equipo objetivo. La memoria de trabajo superó 150 MiB en ambas muestras. La CPU superó el 1 % con animaciones activadas. Conviene repetir en una sesión de escritorio estable durante al menos cinco minutos y medir también transiciones y juegos.

## Limitaciones

La detección de aplicaciones depende de asociaciones y accesos disponibles. La lista se descubre al iniciar. La barra usa el monitor donde se encuentra su ventana y recupera posición según el área útil. Falta validar configuraciones de varios monitores con escalas distintas. Los glifos de aplicaciones son representaciones textuales simples. No se recibió una imagen de referencia accesible, por lo que el diseño sigue la descripción textual.

## Ejecutar

Consultar [README](../README.md). La ejecución normal guarda preferencias en el perfil del usuario. El diagnóstico usa un archivo temporal independiente.

## Propuesta de fase 2

Tras aprobación, diseñar el lanzador completo y la gestión de favoritos. Incorporar edición de destinos validados, iconos de aplicaciones y persistencia versionada. Evaluar enumeración de ventanas y agrupación por aplicación. Añadir pruebas de descubrimiento y validación, y realizar las comprobaciones pendientes de escritorio y rendimiento. Evaluar la separación de servicios Windows cuando crezca su responsabilidad.
