# Tienda.Inventario - proyecto final

Requisitos: .NET 10 y Microsoft Edge para las pruebas.

Ejecutar sistema:
```powershell
dotnet run --project .\Tienda.Inventario\Tienda.Inventario.csproj --launch-profile http
```
Abrir http://localhost:5231/Productos. Cuenta local de demostración: admin / Inventario123!. No es autenticación para producción.

Ejecutar pruebas:
```powershell
dotnet test .\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj --logger "trx;LogFileName=final.trx" --results-directory .\evidencias-final
```
La suite crea su servidor y SQLite temporal. Última verificación del 10/12/2026: 20 correctas, 0 fallos, 0 omitidas.

Jira: https://marcosmg0914.atlassian.net/jira/software/projects/TI/boards/36

El repositorio remoto aún requiere publicar el incremento: la conexión del asistente rechazó la escritura con HTTP 403. Este paquete contiene la versión probada y documentos; no incluye un video grabado.
