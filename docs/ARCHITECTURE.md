# Arquitectura

## Propuesta inicial

| Componente | Responsabilidad | Dependencias |
| --- | --- | --- |
| LunaShell.App | Vistas WPF, modelos de vista, recursos visuales, composición y ciclo de vida | Core y adaptadores necesarios |
| LunaShell.Core | Modelos de configuración, reglas de posición y tema independientes de UI | Biblioteca estándar |
| LunaShell.Windows | Integración Win32 y Windows, monitores y señales del sistema | Core si necesita sus contratos |
| LunaShell.Infrastructure | Persistencia JSON local y acceso a archivos | Core |
| LunaShell.Core.Tests | Pruebas xUnit de reglas y modelos | Core |

Es una separación evaluada. En fase 1 comenzar con App, Core y Core.Tests. Incorporar Windows e Infrastructure cuando sus implementaciones tengan entidad propia. La persistencia inicial puede residir en App como servicio pequeño hasta justificar su extracción. Evitar referencias desde Core a WPF o a las capas externas. App actúa como raíz de composición.

## Flujo

Las vistas enlazan propiedades y comandos de modelos de vista. Estos validan acciones mediante Core y solicitan persistencia al servicio local. Los adaptadores Windows entregan cambios de estado a través de eventos cuando existan. Actualizar la interfaz en el Dispatcher y cancelar suscripciones al cerrar.

## Persistencia

JSON versionado en el directorio de datos locales del usuario. Validar valores y límites, guardar mediante archivo temporal y reemplazo seguro. Ante datos inválidos conservar el archivo y recuperar valores predeterminados. No guardar datos en el registro.

## Ventanas

Ventanas normales sin marco para elementos propios, sin reserva de espacio de trabajo. Evitar activación al mostrarse cuando corresponda y ofrecer acceso explícito al teclado. Usar ventanas pequeñas, cerrar paneles al salir y limitar el orden superior. Una AppBar registra su área en el shell y puede alterar el área útil de otras ventanas. Se descarta para el MVP por el requisito de separación del borde y la mínima interferencia. Cualquier adopción futura requiere evaluación y desregistro al cerrar.

## Extensión

Agregar contratos cuando existan dos implementaciones o una frontera real con el sistema. Los widgets futuros compartirán datos de posición y tamaño, con vistas independientes. Mantener los recursos de tema separados de la lógica.
