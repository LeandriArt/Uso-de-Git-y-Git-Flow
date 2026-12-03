# Tienda.Inventario

Sistema de inventario desarrollado con ASP.NET Core MVC, C# y SQLite. Incluye inicio de sesión, registro, consulta, edición y eliminación de productos.

## Requisitos

- .NET SDK 10.
- Microsoft Edge para las pruebas automatizadas.

## Ejecutar la aplicación

```powershell
dotnet run --project .\Tienda.Inventario\Tienda.Inventario.csproj
```

Cuenta de demostración: **admin** / **Inventario123!**.

## Ejecutar las pruebas

```powershell
dotnet test .\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj --logger "trx;LogFileName=resultados.trx" --results-directory .
```

Las pruebas inician su propio servidor y usan una base de datos temporal. Cada escenario abre un navegador, comprueba el resultado y guarda una captura.

Para mostrar el navegador durante la ejecución:

```powershell
$env:SELENIUM_VISIBLE = "1"
dotnet test .\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj --logger "trx;LogFileName=resultados.trx" --results-directory .
```

## Escenarios

| Historia | Flujo | Casos |
|---|---|---|
| HU01 | Inicio de sesión | TC01–TC03 |
| HU02 | Crear producto | TC04–TC06 |
| HU03 | Consultar productos | TC07–TC09 |
| HU04 | Editar producto | TC10–TC12 |
| HU05 | Eliminar producto | TC13–TC15 |

Cada flujo incluye un camino feliz, un caso negativo y un caso de límites.

## Resultados y documentación

- [Reporte HTML con las capturas](reporte.html).
- [Resultados de ejecución](resultados.json).
- [Resultados TRX](resultados.trx).
- Capturas individuales: `TC01.png` a `TC15.png`.
- [Historias de usuario](HISTORIAS_USUARIO.md).
- [Plan de pruebas](PLAN_PRUEBAS.md).
- [Enlaces del proyecto](ENTREGA.md).
- [Tablero de Jira](https://marcosmg0914.atlassian.net/jira/software/projects/TI/boards/36).

El reporte y las capturas se actualizan en la raíz al ejecutar las pruebas.

## Proyectos de la solución

| Proyecto | Contenido |
|---|---|
| Tienda.Inventario | Aplicación web, controladores, vistas y modelo Producto |
| Tienda.Inventario.Tests | Pruebas Selenium, preparación del entorno y reporte HTML |

## Git Flow

Ramas principales: `main`, `dev` y `qa`. El CRUD se desarrolló con las ramas `feature/product-model`, `feature/list-products`, `feature/create-product`, `feature/edit-product` y `feature/delete-product`, integradas mediante 15 pull requests.
