# Guion del video — Tarea 4: Pruebas automatizadas

**Duración orientativa:** 5–7 minutos. Las acciones entre paréntesis son instrucciones para ti: no se leen en voz alta. No tienes que leer todo el código; señala únicamente los fragmentos incluidos aquí. Graba ejecución real con Edge visible.

## Antes de grabar

(Abre este repositorio en Visual Studio Code. Deja a mano `PruebasFlujos.cs`, `Infraestructura.cs`, `Program.cs`, `CuentaController.cs` y `Producto.cs`. Abre el tablero de Jira o Azure DevOps una vez publicado. Inicia la grabación de pantalla y micrófono. No muestres contraseñas personales ni otras ventanas.)

(En la terminal de VS Code, situada en la raíz del proyecto, tendrás listo este comando. Ejecútalo cuando lo indique el guion.)

```powershell
.\Ejecutar-Pruebas.ps1 -Visible
```

(Si PowerShell bloquea la ejecución del archivo, no cambies políticas del equipo: usa estos dos comandos directamente.)

```powershell
$env:SELENIUM_VISIBLE = "1"
dotnet test .\Tienda.Inventario.Tests\Tienda.Inventario.Tests.csproj --logger "trx;LogFileName=resultados.trx"
```

## 1. Presentación — 20 segundos

(Muestra el repositorio en GitHub y su nombre.)

«Hola, mi nombre es Leandri Arturo Alcantara Ceballos. En esta tarea voy a presentar las pruebas automatizadas de mi sistema Tienda Inventario, desarrollado con ASP.NET Core MVC, C# y SQLite. La automatización utiliza Selenium WebDriver con NUnit y Microsoft Edge.»

«El sistema permite iniciar sesión y crear, consultar, editar y eliminar productos. Preparé quince escenarios, distribuidos entre cinco historias de usuario.»

## 2. Historias de usuario — 30 segundos

(Abre https://marcosmg0914.atlassian.net/jira/software/projects/TI/boards/36. Muestra las historias TI-1 a TI-5 y abre TI-1 para enseñar los criterios de aceptación y rechazo. Las cinco ya están publicadas; el documento de GitHub no sustituye el tablero.)

«Las cinco historias corresponden al inicio de sesión y a las cuatro operaciones del CRUD. Cada historia tiene sus criterios de aceptación y rechazo y tres escenarios: un camino feliz, uno negativo y uno de límites.»

«Por ejemplo, al crear un producto, el camino feliz comprueba que se guarde correctamente. La prueba negativa intenta registrarlo sin nombre. La de límites utiliza el máximo permitido de texto, el precio mínimo y una cantidad de cero.»

## 3. Iniciar la ejecución real — 15 segundos y aproximadamente un minuto de ejecución

(Vuelve a VS Code. Ejecuta `Ejecutar-Pruebas.ps1 -Visible`. Muestra cómo Selenium abre Edge, escribe y navega automáticamente. Deja visibles varios escenarios de login, creación, edición y eliminación. La duración puede variar; la ejecución verificada tardó alrededor de un minuto, sin contar restauración y compilación.)

«Voy a ejecutar las quince pruebas. El entorno inicia automáticamente su propio servidor y una base de datos independiente para esta ejecución. Por eso, las pruebas pueden repetirse sin modificar el inventario que utilizo normalmente.»

«Cada escenario abre un navegador nuevo. Los datos de prueba son únicos y al finalizar se limpian los productos que ese escenario creó.»

(Mientras corre, señala una entrada automática, un producto creado, una edición y una confirmación de eliminación. No interrumpas la ejecución. Cuando termine, muestra el resumen real de la terminal. Solo di la siguiente frase si el resultado es efectivamente 15/15.)

«La ejecución terminó con quince pruebas correctas, cero errores y cero omitidas.»

## 4. Código del login y validaciones — 45 segundos

(Abre `Tienda.Inventario/Program.cs`. Señala estos fragmentos.)

```csharp
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });
```

«Aquí configuro la autenticación con cookies. La sesión tiene una duración de treinta minutos y el acceso sin sesión se dirige a la pantalla de login.»

(En el mismo archivo, señala la política de autorización.)

```csharp
options.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();
```

«Esta política exige una sesión para acceder a las páginas del inventario. El login está marcado como acceso anónimo para que pueda abrirse antes de iniciar sesión.»

(Abre `Controllers/CuentaController.cs`. Señala el `if` de credenciales y `HttpContext.SignInAsync`.)

«El controlador valida las credenciales y, si son correctas, crea la identidad del usuario e inicia la sesión. Para esta demostración académica se utiliza una cuenta fija. Los formularios POST incluyen validación antifalsificación.»

(Abre `Models/Producto.cs`. Señala estas reglas.)

```csharp
[Required(ErrorMessage = "El nombre es obligatorio.")]
[StringLength(100)]
public string Nombre { get; set; } = string.Empty;

[StringLength(500)]
public string? Descripcion { get; set; }

[Range(typeof(decimal), "0.01", "99999999",
    ErrorMessage = "El precio debe ser mayor que cero.")]
public decimal Precio { get; set; }

[Range(0, int.MaxValue,
    ErrorMessage = "La cantidad no puede ser negativa.")]
public int Cantidad { get; set; }
```

«El modelo define las reglas: nombre obligatorio con un máximo de cien caracteres, descripción de hasta quinientos, precio mayor que cero y cantidad no negativa. Estas reglas son la base de varios escenarios negativos y de límites.»

## 5. Código de las pruebas — 1 minuto y 30 segundos

(Abre `Tienda.Inventario.Tests/PruebasFlujos.cs`. Señala `TC01_LoginCorrecto`.)

```csharp
[Test, Property("Historia", "HU01"), Category("Login")]
public void TC01_LoginCorrecto()
{
    Entrar();
    Assert.That(Navegador.FindElement(By.TagName("h1")).Text,
        Is.EqualTo("Inventario de productos"));
}
```

«El atributo Test identifica una prueba de NUnit. La propiedad Historia la relaciona con HU01 y Category permite agruparla. Después de entrar, el Assert comprueba que realmente se muestre el inventario. No basta con que el navegador abra una página: verificamos el resultado.»

(Abre `Infraestructura.cs`. Busca el método `Entrar`.)

```csharp
Ir("/Cuenta/Login");
Campo("usuario", "admin");
Campo("clave", "Inventario123!");
Pulsar(By.Id("btn-login"));
EsperarRuta("/Productos");
```

«Selenium localiza los campos por su identificador, escribe las credenciales de demostración y activa Entrar. Las acciones sobre los controles se realizan con la tecla Enter a través de Selenium.»

(Busca `WebDriverWait` y `EsperarRuta`.)

```csharp
Espera = new WebDriverWait(Navegador, TimeSpan.FromSeconds(15));
```

«Utilizo esperas explícitas. La prueba espera una condición concreta, como que cambie la ruta o aparezca un elemento, con un máximo de quince segundos. Así no depende de pausas fijas.»

(Vuelve a `PruebasFlujos.cs`. Señala `TC11_EditarSinNombreConservaLosDatos`.)

```csharp
Formulario("", "No guardar", "75", "8");
Pulsar(By.CssSelector("main form button[type='submit']"));
ErrorNombre();
EsperarRuta("/Productos/Edit/" + id);
Ir("/Productos");
VerificarProducto(nombre, "Descripcion original", 50m, 5);
```

«Esta es una prueba negativa de edición. Intento guardar un nombre vacío y cambiar otros datos. Después verifico el error y consulto nuevamente el producto para asegurarme de que los valores originales siguen intactos.»

(Señala `TC12_EditarEnLosLimitesPermitidos`.)

```csharp
string nuevo = nombre.PadRight(100, 'x');
string descripcion = new('d', 500);
Formulario(nuevo, descripcion, "0.01", "0");
```

«Aquí pruebo los límites: cien caracteres en el nombre, quinientos en la descripción, precio de cero punto cero uno y cantidad cero. Luego verifico los valores guardados después de recargar la página.»

(Señala los nombres de `TC13`, `TC14` y `TC15`.)

«Para eliminar, compruebo que se borre únicamente el producto seleccionado, que Cancelar conserve el registro y que eliminar el último producto deje el listado vacío. En este flujo, el caso negativo es rechazar la confirmación y el límite es pasar de un producto a cero.»

## 6. Capturas y reporte HTML — 45 segundos

(Abre `Infraestructura.cs` y busca `GuardarEvidenciaYCerrar`.)

```csharp
[TearDown]
public void GuardarEvidenciaYCerrar()
```

«TearDown se ejecuta al terminar cada escenario. Aquí tomo la captura antes de limpiar los datos y cerrar el navegador, y registro el resultado real que entrega NUnit.»

(Señala la llamada de captura.)

```csharp
Navegador.GetScreenshot().SaveAsFile(
    Path.Combine(EntornoPruebas.Evidencias, captura));
```

«Esta línea guarda automáticamente la evidencia de cada escenario.»

(Abre el `reporte.html` de la ejecución que acabas de grabar, desde la carpeta indicada por la terminal en `Evidencias`. Muestra los resultados y abre al menos una captura. Puedes abrir el archivo en el navegador desde el Explorador de archivos.)

«El reporte HTML muestra los quince escenarios, su historia de usuario, el estado, la duración y las capturas incrustadas en el mismo archivo. Se puede abrir sin internet. También se genera un archivo TRX con los resultados de ejecución.»

## 7. Cierre — 15 segundos

(Vuelve a GitHub y muestra que están disponibles el código, la solución, las pruebas y las evidencias. Si el tablero ya está publicado, muestra también su enlace.)

«El repositorio contiene la aplicación, las pruebas automatizadas y las evidencias. Las cinco historias están documentadas en el tablero con criterios de aceptación y rechazo. Con esto concluye la demostración de las pruebas del login y del CRUD de Tienda Inventario.»

(La frase sobre el tablero solo se utiliza cuando realmente esté publicado. Detén la grabación, sube el video a YouTube o OneDrive y comprueba el acceso al enlace. Entrega los enlaces de GitHub, tablero y video en el campo Texto en línea.)
