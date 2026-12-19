# MVP propuesto

La primera entrega será una barra vertical flotante, con reloj, calendario y preferencias locales. Los lanzadores, widgets editables y las integraciones externas quedan fuera del MVP.

## Criterios de aceptación

- La barra aparece separada del borde y se puede colocar a izquierda o derecha del monitor elegido.
- El reloj cambia al minuto y el calendario se abre y cierra mediante ratón y teclado.
- Los temas claro y oscuro, la opacidad y la desactivación de animaciones funcionan y se conservan tras reiniciar.
- Un JSON ausente o inválido permite iniciar con valores predeterminados sin destruir el archivo inválido.
- Al detectar una aplicación a pantalla completa se ocultan las ventanas propias y se suspenden efectos. Al salir se recuperan sin robar el foco. Validar casos no detectables manualmente.
- Al cambiar DPI o desconectar un monitor, la barra permanece accesible en el área útil de una pantalla.
- Cerrar la aplicación libera sus ventanas y suscripciones. Explorer y la barra de tareas permanecen intactos.
- Las pruebas de reglas y validación pasan. Medir los objetivos de rendimiento en el equipo objetivo y registrar resultados y desviaciones.

## Medición

Medir arranque en frío y caliente desde el lanzamiento hasta la barra visible. Registrar memoria de trabajo y privada por separado después de estabilizarse. Medir CPU media del proceso durante cinco minutos de reposo como porcentaje de capacidad total. Registrar resolución, DPI, versión, número de pantallas y estado de efectos. Evaluar fluidez visual y pérdida de fotogramas durante apertura del panel. Los umbrales de 150 MB, 1 % y 3 s son metas por validar.
