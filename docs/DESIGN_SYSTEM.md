# Sistema visual

## Principios

Superficies suaves, formas redondeadas y jerarquía clara. Los motivos decorativos son opcionales y sustituibles. Priorizar legibilidad, navegación por teclado y contraste suficiente.

## Recursos propuestos

- Colores semánticos: fondo, superficie, texto principal, texto secundario, acento, borde y estado de error.
- Espaciado base de 4 unidades independientes de dispositivo. Usar 8, 12, 16 y 24 para separar elementos.
- Radios orientativos de 12 a 20 unidades para superficies. Ajustar según tamaño.
- Tipografía del sistema con tamaños diferenciados para hora, títulos y texto.
- Movimiento breve de 150 a 250 ms mediante opacidad y desplazamiento pequeño. Respetar la preferencia de movimiento reducido de Windows y la opción propia.

## Temas

Definir recursos WPF intercambiables con claves semánticas. Comenzar con paletas claras y oscuras. La opacidad debe preservar la lectura. Una futura paleta derivada del fondo deberá limitar luminancia y saturación y comprobar contraste antes de aplicarse. Incluir una alternativa opaca para alto contraste o efectos desactivados.

## Componentes

Barra compacta con reloj y acceso visible al panel. Panel con calendario, controles de preferencias y cierre mediante Escape. Mostrar foco de teclado y estados de interacción. Evitar animaciones continuas en reposo.
