# Informe de la fase 1.1

## Alcance

Refinamiento visual, estabilidad y rendimiento de la barra existente. Se conservan WPF, MVVM, los tres proyectos y los temas Sakura, Lunar y Minimal. La fase 2 permanece pendiente.

## Cambios

- Extracción de iconos mediante las asociaciones y archivos de Windows. Caché en memoria de imágenes congeladas y de resultados ausentes. Los identificadores de iconos nativos se liberan tras la conversión.
- Sustitución de letras por imágenes o glifos de reserva. Las aplicaciones no disponibles mantienen el botón deshabilitado y muestran un indicador. Los nombres aparecen en los tooltips.
- Botones más compactos, alineación uniforme, separadores ajustados, bordes y estados de interacción refinados. El cierre utiliza un tono atenuado con énfasis al pasar el cursor.
- Se mantiene la desactivación de animaciones. Se añadió un modo de perfilado optativo en Release y una prueba de caché. Las 11 pruebas anteriores permanecen.

## Comparación visual

La [entrega anterior](screenshots/bar-sakura.png) muestra la barra con sustitutos de texto. Los renderizados de las vistas WPF refinadas están disponibles para [Sakura](screenshots/phase-1-1/bar-sakura.png), [Lunar](screenshots/phase-1-1/bar-lunar.png) y [Minimal](screenshots/phase-1-1/bar-minimal.png). También se incluyen [calendario](screenshots/phase-1-1/calendar.png) y [configuración](screenshots/phase-1-1/settings.png).

Las imágenes proceden del renderizado de las vistas de la aplicación. No incluyen el escritorio ni constituyen capturas de Wallpaper Engine. No se recibió un mockup accesible en esta solicitud, por lo que se siguieron las indicaciones textuales.

## Compilación y pruebas

`dotnet build -c Release` completado con cero errores y advertencias. `dotnet test -c Release --no-build` superó 12 pruebas. Se añadió una prueba de aciertos y ausencias en la caché. El diagnóstico visual ejecutó las vistas y cambios de tema.

## Rendimiento

Se ejecutaron directamente los binarios Release, primero la referencia de fase 1 y después la versión refinada. Cada proceso produjo 300 muestras a intervalos de aproximadamente un segundo, durante 303,9 y 303,7 segundos respectivamente. Se activaron animaciones durante las primeras 150 muestras y se desactivaron durante las siguientes 150. La compilación quedó fuera de las mediciones finales.

| Versión | Animaciones | Working set medio MiB | Working set privado medio MiB | Memoria administrada media MiB | CPU media % | CPU máxima % |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Anterior | Sí | 144,74 | 51,52 | 4,70 | 0,1595 | 6,1954 |
| Anterior | No | 149,25 | 52,25 | 5,87 | 0,0792 | 2,9996 |
| Refinada | Sí | 151,07 | 52,02 | 4,50 | 0,1158 | 5,0328 |
| Refinada | No | 151,68 | 47,46 | 5,65 | 0,0885 | 3,3791 |

Inicio hasta ContentRendered desde el inicio del proceso: 1.411 ms antes y 1.349 ms después. El máximo de CPU corresponde a intervalos individuales e incluye el arranque en el primer intervalo. CPU se normaliza por el número de procesadores lógicos. Working set incluye páginas compartidas. El valor privado procede de GetProcessMemoryInfo con PROCESS_MEMORY_COUNTERS_EX2. La memoria administrada es una estimación de GC.GetTotalMemory(false). Un MiB equivale a 1.048.576 bytes.

La memoria de trabajo refinada supera 150 MiB en ambas muestras. La CPU media quedó por debajo del 1 %. Una ejecución por versión y dos periodos consecutivos permiten una comparación orientativa. La actividad de animación en reposo fue mínima. Queda pendiente medir transiciones repetidas y juegos en el equipo objetivo.

Datos originales [antes](performance/before-clean.csv), [después](performance/after.csv) y [resumen](performance/summary.csv). La muestra piloto se descartó por coincidir con compilaciones y una instancia duplicada. El perfilado se puede repetir con `tools/Measure-Phase11.ps1` y dos directorios de binarios Release con soporte para `--profile`.

### Revisión de fuentes de consumo

El reloj se actualiza al minuto. Los paneles animan solo al abrirse. La barra utiliza transparencia por píxel y permanece compuesta en WPF. Los iconos se extraen una vez por destino y se congelan. Los eventos de Windows se filtran por ventana en primer plano y los hooks se liberan al cerrar. No se incorporaron temporizadores de sondeo de ventanas ni efectos continuos. El perfil recogió métricas de proceso. Las invalidaciones de layout y el coste individual de composición requieren una traza específica para atribuirles consumo.

## Estabilidad

La barra conserva ShowActivated=False, ShowInTaskbar=False y una ventana transparente ajustada a sus límites. La detección de pantalla completa utiliza la ventana en primer plano y el monitor. Se liberan los hooks al cerrar. La configuración se guarda mediante JSON y reemplazo de archivo.

La interacción física con otras ventanas requiere revisión manual. Comprobar foco al cambiar entre aplicaciones, maximizar y restaurar, entrar y salir de juegos a pantalla completa, mover la barra a ambos lados, reiniciar y verificar preferencias, y cerrar comprobando el Administrador de tareas. La barra flotante puede ocupar parte del área de una ventana maximizada. La detección de pantalla completa es heurística.

## Wallpaper Engine

La comprobación posterior en la sesión con acceso a procesos detectó wallpaper32.exe en ejecución durante el periodo de pruebas. Los perfiles y renderizados terminaron correctamente. La herramienta visual no expuso ventanas seleccionables de Wallpaper Engine o Luna Shell. Quedan pendientes la visibilidad del fondo, la transparencia sobre el fondo animado, el parpadeo, los botones y las ventanas maximizadas. No se modificaron fondos, archivos ni controles.

Para verificar, iniciar Wallpaper Engine con un fondo animado habitual, abrir Luna Shell y comprobar visibilidad, transparencia, botones y parpadeos. Maximizar y restaurar otra aplicación, probar pantalla completa y cerrar Luna Shell. Registrar los resultados y cualquier incidencia.
