# Especificación

## Propósito

Personalizar la experiencia de escritorio de Windows mediante una barra vertical flotante separada del borde, paneles animados y widgets independientes que puedan moverse y redimensionarse. La apariencia admite temas claros y oscuros, transparencias, posición configurable y efectos desactivables. Los motivos inspirados en anime son opcionales. Norbanner, Caelestia y Rainmeter son referencias conceptuales, sin reutilizar sus recursos ni identidad.

## Alcance futuro

1. Barra personalizable y lanzador con favoritos.
2. Indicadores de aplicaciones abiertas e integración con escritorios virtuales.
3. Dashboard, reloj y calendario.
4. Monitorización de CPU, GPU, RAM y discos.
5. Controles multimedia, notificaciones y centro de control.
6. Widgets modulares y editor visual.
7. Motor de temas y extracción de colores del fondo.
8. Integración opcional con Wallpaper Engine.
9. Perfiles, modo gaming y soporte multimonitor.
10. Integración opcional con Luna Core mediante un contrato futuro aprobado.

## Límites

Aplicación de usuario independiente. No sustituye Explorer, no modifica la barra de tareas ni el registro y no necesita administración. No modifica archivos de Wallpaper Engine, Luna Core ni AnimeRep. Al terminar inesperadamente, Windows sigue funcionando. En pantalla completa se ocultan los elementos propios y se suspenden efectos cuando sea posible.

## Rendimiento

Objetivos pendientes de medición en Ryzen 5 5600H, RTX 3050 Laptop 4 GB, 16 GB y Windows 11: RAM en reposo inferior a 150 MB, CPU en reposo inferior al 1 %, inicio inferior a 3 s y animaciones fluidas. Reducir actividad durante juegos y evitar consultas periódicas sin consumidores.

## Viabilidad preliminar

| Funcionalidad | Evaluación |
| --- | --- |
| Barra, reloj, calendario y temas | Viables con WPF y recursos XAML. |
| Lanzador y favoritos | Viables mediante apertura de destinos validados; evitar argumentos de shell sin validar. |
| Aplicaciones abiertas | Enumeración Win32 viable; agrupar ventanas por aplicación requiere tratar procesos y ventanas especiales. |
| Escritorios virtuales | Parcial mediante API pública; ver riesgos. |
| Widgets y editor | Viables mediante modelos de disposición y controles WPF; editor en fase posterior. |
| Hardware y multimedia | Viables con disponibilidad variable según proveedor y aplicación. |
| Notificaciones del sistema | Acceso limitado por permisos y capacidades de Windows. Evaluar consentimiento y alcance antes de implementar. |
| Colores y Wallpaper Engine | Fondo estático consultable en algunos casos. Integración animada opcional sujeta a interfaces documentadas. |
| Luna Core | Pendiente de conocer su contrato y autorización explícita para integración. |
