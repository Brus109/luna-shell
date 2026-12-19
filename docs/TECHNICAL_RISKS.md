# Riesgos y limitaciones técnicas

## Ventanas WPF

AllowsTransparency requiere WindowStyle=None para transparencia real de la ventana. Las superficies translúcidas grandes y los efectos pueden aumentar el coste de composición. Probar ventanas pequeñas, fondos opacos alternativos y animaciones limitadas. No asumir aceleración ni rendimiento garantizados.

Una ventana flotante normal no reserva espacio. Usar posición dentro del área útil, activación controlada y orden superior limitado. Evitar ventanas invisibles que capturen entrada. Una AppBar usa SHAppBarMessage para registrar y negociar espacio con el shell. Se excluye inicialmente porque modifica el área disponible. Si se incorpora, responder a cambios y desregistrar al cerrar.

## Pantalla completa y juegos

No existe detección universal fiable. Evaluar ventana en primer plano y sus límites frente al monitor, excluyendo escritorio y ventanas propias. La pantalla completa exclusiva, ventanas sin bordes y superposiciones pueden producir falsos positivos o negativos. Ocultar la interfaz propia y suspender actualizaciones durante la detección; ofrecer modo gaming manual. No usar inyección, hooks dentro de juegos ni cambios al sistema.

## Escritorios virtuales

IVirtualDesktopManager permite consultar el escritorio de una ventana y mover ventanas propias a un escritorio conocido. La API pública no ofrece gestión completa de creación, enumeración o cambio de escritorio. Evitar interfaces COM no documentadas. No prometer una barra global en todos los escritorios sin validar comportamiento.

## Multimedia y hardware

GlobalSystemMediaTransportControlsSessionManager permite consultar sesiones compatibles y solicitar acciones según capacidades. Puede no haber sesión o fallar una acción. Suscribirse a cambios y degradar a controles deshabilitados. Validar acceso WinRT desde el proceso de escritorio.

CPU y memoria pueden consultarse con APIs de Windows como GetSystemTimes y GlobalMemoryStatusEx. Discos requieren distinguir capacidad de actividad de E/S. GPU y utilización dependen de controladores y contadores disponibles. Evaluar contadores de rendimiento y, solo si se justifica, APIs específicas del fabricante. No requerir elevación ni instalar controladores. Muestrear únicamente con panel visible y limitar frecuencia.

## Fondo y Wallpaper Engine

SystemParametersInfo permite consultar la ruta del fondo estático cuando está disponible. No garantiza acceso a los fotogramas de fondos animados. Wallpaper Engine documenta controles por línea de comandos, que pueden cambiar el estado de reproducción. No utilizarlos automáticamente en el MVP. Mantener superposición independiente, sin modificar archivos ni configuración. Ofrecer selección manual de imagen para colores cuando no se pueda leer el fondo. Probar coexistencia con reglas de rendimiento del usuario.

## DPI y monitores

Declarar compatibilidad Per-Monitor V2 y validar el comportamiento WPF con WM_DPICHANGED. Diferenciar píxeles físicos y unidades WPF. Considerar coordenadas negativas, escalas distintas, barra de tareas y desconexión. Guardar identificador de monitor y posición relativa con recuperación al monitor principal. Probar escalas 100 %, 150 % y 200 %.

## Referencias

- [WPF AllowsTransparency](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.allowstransparency?view=windowsdesktop-10.0)
- [AppBars](https://learn.microsoft.com/en-us/windows/win32/shell/application-desktop-toolbars)
- [Escritorios virtuales](https://learn.microsoft.com/en-us/windows/win32/api/shobjidl_core/nn-shobjidl_core-ivirtualdesktopmanager)
- [DPI en escritorio](https://learn.microsoft.com/en-us/windows/win32/hidpi/high-dpi-desktop-application-development-on-windows)
- [Contadores de rendimiento](https://learn.microsoft.com/en-us/windows/win32/perfctrs/about-performance-counters)
- [Multimedia](https://learn.microsoft.com/en-us/uwp/api/windows.media.control.globalsystemmediatransportcontrolssessionmanager)
- [Wallpaper Engine](https://help.wallpaperengine.io/en/functionality/cli.html)
- [Consulta del fondo](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-systemparametersinfow)
