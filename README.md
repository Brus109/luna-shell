# Luna Shell

Aplicación nativa WPF para personalizar el escritorio de Windows con una barra flotante y paneles temáticos.

## Estado

Fase 1 aprobada funcionalmente. La fase 1.1 está pendiente de revisión. Consulta el [informe de refinamiento](docs/PHASE_1_1_REPORT.md) y el [informe de fase 1](docs/PHASE_1_REPORT.md).

## Ejecutar

Se requiere Windows y el SDK .NET 10. Desde la raíz del proyecto, si se dispone del SDK en el sistema

```powershell
dotnet restore LunaShell.slnx
dotnet build LunaShell.slnx
dotnet test LunaShell.slnx
dotnet run --project src/LunaShell.App
```

En este equipo se instaló además el SDK oficial local en `.dotnet`. Se puede usar directamente

```powershell
& .\.dotnet\dotnet.exe run --project src/LunaShell.App
```

La barra aparece a la izquierda. El botón de configuración permite aplicar temas, posición, tamaño, separación, opacidad, animaciones y formato de hora. El botón de cierre termina Luna Shell. Las preferencias se guardan en `%LOCALAPPDATA%\LunaShell\settings.json`.

## Estructura

- `src/LunaShell.App` — interfaz WPF, modelos de vista, recursos y servicios de Windows.
- `src/LunaShell.Core` — configuración, persistencia JSON y reglas de posición.
- `tests/LunaShell.Core.Tests` — pruebas xUnit.
- `assets` — recursos gráficos futuros.

## Documentación

[Especificación](docs/PROJECT_SPEC.md) · [Arquitectura](docs/ARCHITECTURE.md) · [Roadmap](docs/ROADMAP.md) · [MVP](docs/MVP.md) · [Diseño](docs/DESIGN_SYSTEM.md) · [Riesgos](docs/TECHNICAL_RISKS.md) · [Entrega](docs/PHASE_1_REPORT.md)

## Diagnóstico visual

El diagnóstico usa una configuración temporal, renderiza las vistas y toma muestras breves de rendimiento. Para ejecutarlo

```powershell
dotnet run --project src/LunaShell.App -- --diagnostics "$PWD\docs\screenshots"
```

El directorio indicado se crea si no existe y sus imágenes de diagnóstico se sobrescriben.
