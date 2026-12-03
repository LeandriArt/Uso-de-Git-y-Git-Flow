# Tienda Inventario — Tarea 4: Selenium

Aplicación individual de Leandri Arturo Alcantara Ceballos: inventario de productos con ASP.NET Core MVC, .NET 10 y SQLite. Incluye inicio y cierre de sesión, CRUD y 15 escenarios automatizados con Selenium WebDriver y NUnit. No utiliza Selenium IDE.

## Requisitos

- .NET SDK 10.
- Microsoft Edge instalado.
- Acceso a NuGet para la primera restauración y al controlador compatible de Edge. Selenium Manager lo obtiene automáticamente si todavía no está disponible.

## Abrir la aplicación

Desde la raíz del repositorio:

```powershell
dotnet run --project .\Tienda.Inventario\Tienda.Inventario.csproj
```

Abrir la dirección indicada por la terminal. Cuenta **exclusiva de demostración académica**: usuario `admin`, contraseña `Inventario123!`. Es una cuenta fija de laboratorio; no es un sistema de gestión de usuarios preparado para producción. La sesión utiliza cookies y los formularios POST validan antifalsificación.

## Ejecutar todas las pruebas

```powershell
dotnet test .\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj --logger "trx;LogFileName=resultados.trx"
```

No hace falta iniciar el inventario manualmente. Las pruebas levantan una instancia local en un puerto disponible con su propia base SQLite y sus propias claves temporales. El inventario habitual no se modifica. Cada escenario crea y limpia sus propios productos.

Para mostrar Edge mientras se ejecutan las pruebas, por ejemplo al grabar el video:

```powershell
.\Ejecutar-Pruebas.ps1 -Visible
```

También puede activarse directamente:

```powershell
$env:SELENIUM_VISIBLE = "1"
dotnet test .\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj
Remove-Item Env:\SELENIUM_VISIBLE
```

## Historias y escenarios

| Historia | Flujo | Camino feliz | Negativo | Límite |
|---|---|---|---|---|
| HU01 | Iniciar sesión | TC01: credenciales válidas | TC02: credenciales incorrectas | TC03: usuario 50 y contraseña 100 caracteres |
| HU02 | Crear producto | TC04: guardar y verificar persistencia | TC05: nombre vacío | TC06: nombre 100, descripción 500, precio 0.01 y cantidad 0 |
| HU03 | Consultar productos | TC07: consultar datos persistidos | TC08: acceso sin sesión | TC09: textos máximos sin desbordamiento horizontal |
| HU04 | Editar producto | TC10: actualizar y verificar persistencia | TC11: nombre vacío conserva datos originales | TC12: actualizar con los límites permitidos |
| HU05 | Eliminar producto | TC13: borrar el elegido y conservar otro | TC14: cancelar conserva el producto | TC15: eliminar el último producto deja el listado vacío |

El escenario negativo de eliminación cubre el rechazo de la confirmación mediante **Cancelar**. El límite de eliminación es pasar de un producto a cero.

Los tres tipos de escenario cubren estos casos concretos; no implican cobertura exhaustiva de todas las reglas o vulnerabilidades.

## Reporte y evidencias

Cada ejecución crea `Evidencias/AAAAMMDD-HHMMSS/` con:

- `reporte.html`: resultados, duración y las capturas incrustadas en el mismo HTML; se abre sin internet y sin archivos externos.
- `capturas/TC01.png` a `TC15.png`: capturas automáticas antes de limpiar y cerrar Edge.
- `resultados.json`: resultados estructurados de esa ejecución.
- Archivos locales de diagnóstico, SQLite y claves de la instancia temporal, excluidos de Git.

El resultado TRX se guarda en `Tienda.Inventario.Tests/TestResults/`.

La evidencia de la ejecución de entrega se conserva en [docs/evidencias/reporte.html](docs/evidencias/reporte.html). Para verla con su diseño, descargar o abrir el HTML localmente; GitHub muestra el código fuente del HTML.

## Documentación de la entrega

- [Guion del video y fragmentos de código](GUION_VIDEO.md).
- [Historias con aceptación y rechazo, listas para el tablero](docs/HISTORIAS_USUARIO.md).
- [CSV para importar las historias a Jira](docs/historias-jira.csv).
- [Plan y trazabilidad de pruebas](docs/PLAN_PRUEBAS.md).
- [Estado de los enlaces de entrega](docs/ENTREGA.md).

Las cinco historias están publicadas en el [tablero de Jira](https://marcosmg0914.atlassian.net/jira/software/projects/TI/boards/36), de TI-1 a TI-5. Los documentos y el CSV son copias de preparación; no sustituyen ese tablero. Todavía debe confirmarse el acceso del docente a Jira. El video debe publicarse en YouTube o OneDrive y los tres enlaces deben ser accesibles al docente.

## Organización del código

| Archivo | Responsabilidad |
|---|---|
| `Tienda.Inventario/Program.cs` | SQLite, autenticación y autorización |
| `Tienda.Inventario/Controllers/CuentaController.cs` | Validación de credenciales, sesión y cierre |
| `Tienda.Inventario/Models/Producto.cs` | Reglas de validación de productos |
| `Tienda.Inventario/Controllers/ProductosController.cs` | Operaciones CRUD con Entity Framework Core |
| `Tienda.Inventario.Tests/PruebasFlujos.cs` | Los 15 escenarios y sus comprobaciones |
| `Tienda.Inventario.Tests/Infraestructura.cs` | Servidor aislado, navegador, esperas, datos, capturas y reporte |

## Git Flow del proyecto base

Se conservan las ramas `main`, `dev` y `qa`, y el historial de las cinco funcionalidades originales: `feature/product-model`, `feature/list-products`, `feature/create-product`, `feature/edit-product` y `feature/delete-product`. El CRUD base se integró mediante 15 PR hacia dev, qa y main. La ampliación de Selenium es posterior a ese trabajo.
