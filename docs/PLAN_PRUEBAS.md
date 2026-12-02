# Plan de pruebas — Tarea 4

Aplicación individual: Tienda.Inventario. Automatización: C# / Selenium WebDriver / NUnit / Microsoft Edge. Persistencia: SQLite aislado por ejecución. Las historias HU01–HU05 deben residir también en Jira o Azure DevOps.

## Matriz de trazabilidad

| Caso | Historia | Tipo | Pasos principales | Resultado esperado |
|---|---|---|---|---|
| TC01 | HU01 | Feliz | Abrir login, escribir credenciales de demostración, entrar | Inventario visible y sesión autorizada |
| TC02 | HU01 | Negativo | Intentar entrar con contraseña incorrecta, solicitar inventario | Mensaje de error y acceso redirigido al login |
| TC03 | HU01 | Límites | Escribir 51/101 caracteres, comprobar 50/100, enviar | Campos limitados y credenciales rechazadas |
| TC04 | HU02 | Feliz | Crear producto con precio 100 y cantidad 2, recargar | Todos los datos persistidos coinciden |
| TC05 | HU02 | Negativo | Intentar guardar sin nombre | Error de nombre y formulario conservado |
| TC06 | HU02 | Límites | Crear con nombre 100, descripción 500, precio 0.01 y cantidad 0 | Datos aceptados y persistidos sin cambios |
| TC07 | HU03 | Feliz | Crear dato propio, recargar listado | Datos del producto coinciden |
| TC08 | HU03 | Negativo | Abrir inventario con un navegador sin sesión | Login visible y tabla de productos ausente |
| TC09 | HU03 | Límites | Consultar textos máximos en escritorio | Textos completos, sin desbordamiento horizontal |
| TC10 | HU04 | Feliz | Abrir Editar, cambiar los cuatro campos, guardar y recargar | Cambios persistidos; nombre anterior ausente |
| TC11 | HU04 | Negativo | Borrar nombre, modificar otros campos, intentar guardar y volver | Error; datos originales intactos |
| TC12 | HU04 | Límites | Editar con los mínimos numéricos y máximos de texto | Datos límite aceptados y persistidos |
| TC13 | HU05 | Feliz | Crear dos productos y confirmar eliminar uno | Solo desaparece el elegido |
| TC14 | HU05 | Negativo | Abrir confirmación y pulsar Cancelar | Producto y datos conservados |
| TC15 | HU05 | Límites | Crear un único producto y eliminarlo | Cero filas y mensaje de inventario vacío |

## Ejecución y evidencias

1. Ejecutar `dotnet test .\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj` desde la raíz.
2. El entorno levanta su servidor, puerto y base de prueba, sin depender del inventario abierto manualmente.
3. Cada prueba utiliza un nuevo Edge, esperas explícitas y datos únicos. Los controles se activan con Enter mediante Selenium.
4. Al finalizar cada escenario, se captura la página, se registra el resultado real de NUnit y se limpian exclusivamente los productos de esa prueba.
5. Se escribe un reporte HTML con duración y enlaces a capturas; el TRX queda disponible para contrastar resultados.

## Alcance y límites

Son 15 escenarios funcionales de escritorio. No se realizan pruebas de carga, seguridad exhaustiva, móviles ni de todas las combinaciones de datos. La cuenta fija es académica y la validación negativa de eliminación significa cancelar la confirmación. No se declara que todos los criterios posibles estén automatizados.

## Acceso para evaluación

El docente debe poder abrir el repositorio, el tablero y el video sin solicitar permisos. Las historias no pueden sustituirse por este documento. La URL del tablero y del video se incorporarán en `ENTREGA.md` cuando estén publicados y comprobados.
