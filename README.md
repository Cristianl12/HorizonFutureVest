# HorizonFutureVest

Este es mi proyecto. Es una pequeña aplicación web en ASP.NET Core para simular una tasa de retorno a partir de indicadores macroeconómicos por país y año.

Por qué lo hice

- Para probar cómo distintos indicadores y pesos afectan una estimación de retorno.
- Para generar reportes que pueda descargar en Excel o PDF.

Tecnologías principales

- ASP.NET Core 8
- Entity Framework Core
- SQL Server
- AutoMapper
- EPPlus (Excel)
- QuestPDF (PDF)

Cómo lo uso (rápido)

1. Abrir la solución en Visual Studio o VS Code.
2. Ajustar la cadena de conexión en `HorizonFutureVest.Web/appsettings.json` a mi servidor SQL.
3. Restaurar paquetes: `dotnet restore`.
4. Aplicar migraciones: `dotnet ef database update` (desde la carpeta del proyecto web).
5. Ejecutar: `dotnet run` o desde Visual Studio.

Dónde mirar el código importante

- Controllers: HorizonFutureVest.Web/Controllers (Simulation, Reports, etc.)
- Lógica de simulación: HorizonFutureVest.Infrastructure/Services/SimulationService.cs
- DbContext y entidades: HorizonFutureVest.Persistence
- Vistas de reportes: HorizonFutureVest.Web/Views/Reports

Notas prácticas

- En desarrollo uso QuestPDF con licencia Community.
- Si no aparecen datos, revisa que el DataSeeder haya corrido y las migraciones estén aplicadas.
- Cambios en pesos o rangos de indicadores modifican directamente la tasa resultante.

Si quieres que lo deje más ordenado o adapto el README a otro estilo, dime qué tono prefieres (más técnico, más corto o una versión para onboarding).
