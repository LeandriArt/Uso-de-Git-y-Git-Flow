using OpenQA.Selenium;

namespace Tienda.Inventario.Tests;

[TestFixture, NonParallelizable]
public class PruebasFlujos : PruebaBase
{
    [Test, Property("Historia", "HU01"), Category("Login")]
    public void TC01_LoginCorrecto()
    {
        Entrar();
        Assert.That(Navegador.FindElement(By.TagName("h1")).Text,
            Is.EqualTo("Inventario de productos."));
    }

    [Test, Property("Historia", "HU01"), Category("Login")]
    public void TC02_LoginCredencialesIncorrectas()
    {
        Ir("/Cuenta/Login");
        Campo("usuario", "admin");
        Campo("clave", "incorrecta");
        Pulsar(By.Id("btn-login"));
        Assert.That(Espera.Until(d => d.FindElement(By.Id("error-login"))).Text,
            Is.EqualTo("Usuario o contraseña incorrectos."));
        EsperarRuta("/Cuenta/Login");
        Ir("/Productos");
        EsperarRuta("/Cuenta/Login");
        Assert.That(Navegador.FindElements(By.CssSelector("tbody tr")), Is.Empty);
    }

    [Test, Property("Historia", "HU01"), Category("Login")]
    public void TC03_LoginLimitesDeLongitud()
    {
        Ir("/Cuenta/Login");
        Campo("usuario", new string('a', 51));
        Campo("clave", new string('b', 101));
        Assert.That(Navegador.FindElement(By.Id("usuario")).GetDomProperty("value")!.Length, Is.EqualTo(50));
        Assert.That(Navegador.FindElement(By.Id("clave")).GetDomProperty("value")!.Length, Is.EqualTo(100));
        Pulsar(By.Id("btn-login"));
        Assert.That(Espera.Until(d => d.FindElement(By.Id("error-login"))).Displayed, Is.True);
        EsperarRuta("/Cuenta/Login");
    }

    [Test, Property("Historia", "HU02"), Category("Crear")]
    public void TC04_CrearProductoCorrecto()
    {
        Entrar();
        string nombre = NombreUnico("Crear");
        Crear(nombre, "Producto creado con Selenium", "100", "2");
        Navegador.Navigate().Refresh();
        VerificarProducto(nombre, "Producto creado con Selenium", 100m, 2);
    }

    [Test, Property("Historia", "HU02"), Category("Crear")]
    public void TC05_CrearSinNombreEsRechazado()
    {
        Entrar();
        Ir("/Productos/Create");
        Formulario("", "No debe guardarse", "100", "2");
        Pulsar(By.CssSelector("main form button[type='submit']"));
        ErrorNombre();
        EsperarRuta("/Productos/Create");
        Assert.That(Navegador.FindElement(By.CssSelector("[data-valmsg-for='Nombre']")).Displayed, Is.True);
    }

    [Test, Property("Historia", "HU02"), Category("Crear")]
    public void TC06_CrearEnLosLimitesPermitidos()
    {
        Entrar();
        string nombre = NombreUnico("LimiteCrear").PadRight(100, 'x');
        string descripcion = new('d', 500);
        Crear(nombre, descripcion, "0.01", "0");
        Navegador.Navigate().Refresh();
        VerificarProducto(nombre, descripcion, 0.01m, 0);
    }

    [Test, Property("Historia", "HU03"), Category("Consultar")]
    public void TC07_ConsultarProductoPersistido()
    {
        Entrar();
        string nombre = NombreUnico("Consulta");
        Crear(nombre, "Evidencia de consulta", "25", "3");
        Navegador.Navigate().Refresh();
        VerificarProducto(nombre, "Evidencia de consulta", 25m, 3);
    }

    [Test, Property("Historia", "HU03"), Category("Consultar")]
    public void TC08_ConsultarSinSesionEsRechazado()
    {
        Ir("/Productos");
        EsperarRuta("/Cuenta/Login");
        Assert.That(Navegador.FindElement(By.Id("btn-login")).Displayed, Is.True);
        Assert.That(Navegador.FindElements(By.CssSelector("tbody tr")), Is.Empty);
    }

    [Test, Property("Historia", "HU03"), Category("Consultar")]
    public void TC09_ConsultarTextosEnLongitudMaxima()
    {
        Entrar();
        string nombre = NombreUnico("LimiteConsulta").PadRight(100, 'x');
        string descripcion = new('d', 500);
        Crear(nombre, descripcion, "25", "3");
        Navegador.Navigate().Refresh();
        VerificarProducto(nombre, descripcion, 25m, 3);
        // Los textos largos deben caber sin desplazar las acciones fuera de la página.
        long ancho = Convert.ToInt64(((IJavaScriptExecutor)Navegador).ExecuteScript("return document.documentElement.scrollWidth"));
        long ventana = Convert.ToInt64(((IJavaScriptExecutor)Navegador).ExecuteScript("return window.innerWidth"));
        Assert.That(ancho, Is.LessThanOrEqualTo(ventana));
    }

    [Test, Property("Historia", "HU04"), Category("Editar")]
    public void TC10_EditarProductoCorrecto()
    {
        Entrar();
        string nombre = NombreUnico("Editar");
        Crear(nombre);
        Pulsar(Fila(nombre).FindElement(By.CssSelector("a[href*='/Edit/']")));
        Espera.Until(d => d.FindElement(By.Id("Id")));
        string nuevo = nombre + "-Modificado";
        Formulario(nuevo, "Descripcion modificada", "75", "8");
        Pulsar(By.CssSelector("main form button[type='submit']"));
        EsperarRuta("/Productos");
        Navegador.Navigate().Refresh();
        VerificarProducto(nuevo, "Descripcion modificada", 75m, 8);
        Assert.That(Navegador.FindElements(By.CssSelector("tbody tr"))
            .Any(f => f.FindElement(By.CssSelector("[data-product-name]")).Text == nombre), Is.False);
    }

    [Test, Property("Historia", "HU04"), Category("Editar")]
    public void TC11_EditarSinNombreConservaLosDatos()
    {
        Entrar();
        string nombre = NombreUnico("RechazoEditar");
        string id = Crear(nombre, "Descripcion original", "50", "5");
        Pulsar(Fila(nombre).FindElement(By.CssSelector("a[href*='/Edit/']")));
        Espera.Until(d => d.FindElement(By.Id("Id")));
        Formulario("", "No guardar", "75", "8");
        Pulsar(By.CssSelector("main form button[type='submit']"));
        ErrorNombre();
        EsperarRuta("/Productos/Edit/" + id);
        Ir("/Productos");
        VerificarProducto(nombre, "Descripcion original", 50m, 5);
    }

    [Test, Property("Historia", "HU04"), Category("Editar")]
    public void TC12_EditarEnLosLimitesPermitidos()
    {
        Entrar();
        string nombre = NombreUnico("LimiteEditar");
        Crear(nombre);
        Pulsar(Fila(nombre).FindElement(By.CssSelector("a[href*='/Edit/']")));
        Espera.Until(d => d.FindElement(By.Id("Id")));
        string nuevo = nombre.PadRight(100, 'x');
        string descripcion = new('d', 500);
        Formulario(nuevo, descripcion, "0.01", "0");
        Pulsar(By.CssSelector("main form button[type='submit']"));
        EsperarRuta("/Productos");
        Navegador.Navigate().Refresh();
        VerificarProducto(nuevo, descripcion, 0.01m, 0);
    }

    [Test, Property("Historia", "HU05"), Category("Eliminar")]
    public void TC13_EliminarSoloElProductoElegido()
    {
        Entrar();
        string elegido = NombreUnico("Eliminar");
        string conservar = NombreUnico("Conservar");
        Crear(elegido);
        Crear(conservar);
        Pulsar(Fila(elegido).FindElement(By.CssSelector("a[href*='/Delete/']")));
        Espera.Until(d => d.FindElement(By.CssSelector("form[action*='Delete']")));
        Assert.That(Navegador.FindElement(By.CssSelector("dl dd")).Text, Is.EqualTo(elegido));
        Pulsar(By.CssSelector("main form button[type='submit']"));
        EsperarRuta("/Productos");
        Navegador.Navigate().Refresh();
        Assert.That(Navegador.FindElements(By.CssSelector("tbody tr"))
            .Any(f => f.FindElement(By.CssSelector("[data-product-name]")).Text == elegido), Is.False);
        VerificarProducto(conservar, "Producto de prueba", 50m, 5);
    }

    [Test, Property("Historia", "HU05"), Category("Eliminar")]
    public void TC14_CancelarEliminacionConservaProducto()
    {
        Entrar();
        string nombre = NombreUnico("Cancelar");
        Crear(nombre);
        Pulsar(Fila(nombre).FindElement(By.CssSelector("a[href*='/Delete/']")));
        Espera.Until(d => d.FindElement(By.CssSelector("form[action*='Delete']")));
        Pulsar(By.LinkText("Cancelar"));
        EsperarRuta("/Productos");
        Navegador.Navigate().Refresh();
        VerificarProducto(nombre, "Producto de prueba", 50m, 5);
    }

    [Test, Property("Historia", "HU05"), Category("Eliminar")]
    public void TC15_EliminarUltimoProductoDejaListadoVacio()
    {
        Entrar();
        Assert.That(Navegador.FindElements(By.CssSelector("tbody tr")), Is.Empty,
            "La limpieza de escenarios anteriores debe dejar la base vacía.");
        string nombre = NombreUnico("Ultimo");
        Crear(nombre);
        Pulsar(Fila(nombre).FindElement(By.CssSelector("a[href*='/Delete/']")));
        Espera.Until(d => d.FindElement(By.CssSelector("form[action*='Delete']")));
        Pulsar(By.CssSelector("main form button[type='submit']"));
        EsperarRuta("/Productos");
        Navegador.Navigate().Refresh();
        Assert.That(Navegador.FindElements(By.CssSelector("tbody tr")), Is.Empty);
        Assert.That(Navegador.FindElement(By.CssSelector(".empty-state")).Text,
            Does.Contain("no hay productos registrados"));
    }
}
