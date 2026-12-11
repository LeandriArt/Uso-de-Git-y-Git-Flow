using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace Tienda.Inventario.Tests;

// Una ejecución usa su propio servidor y SQLite. Nunca usa la base del usuario.
[SetUpFixture]
public class EntornoPruebas
{
    private Process? servidor;
    private readonly StringBuilder salida = new();
    public static string Raiz { get; private set; } = "";
    public static string Url { get; private set; } = "";
    public static string Evidencias { get; private set; } = "";
    public static List<Resultado> Resultados { get; } = [];

    [OneTimeSetUp]
    public async Task Iniciar()
    {
        var carpeta = new DirectoryInfo(AppContext.BaseDirectory);
        while (carpeta != null && !File.Exists(Path.Combine(carpeta.FullName, "Tienda.Inventario.slnx")))
            carpeta = carpeta.Parent;
        Raiz = carpeta?.FullName ?? throw new InvalidOperationException("No se encontró la solución.");
        Evidencias = Path.Combine(Path.GetTempPath(), "TiendaInventarioPruebas",
            DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        Directory.CreateDirectory(Evidencias);
        Resultados.Clear();

        var puerto = new TcpListener(IPAddress.Loopback, 0);
        puerto.Start();
        int numero = ((IPEndPoint)puerto.LocalEndpoint).Port;
        puerto.Stop();
        Url = $"http://127.0.0.1:{numero}";

        string proyecto = Path.Combine(Raiz, "Tienda.Inventario", "Tienda.Inventario.csproj");
        var inicio = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = Raiz,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (string argumento in new[] { "run", "--no-build", "--project", proyecto,
                     "--no-launch-profile", "--urls", Url })
            inicio.ArgumentList.Add(argumento);
        inicio.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        inicio.Environment["ConnectionStrings__Inventario"] =
            $"Data Source={Path.Combine(Evidencias, "pruebas.db")}";
        inicio.Environment["DataProtection__KeyPath"] = Path.Combine(Evidencias, "claves");
        servidor = Process.Start(inicio) ?? throw new InvalidOperationException("No inició el servidor.");
        servidor.OutputDataReceived += (_, e) => { lock (salida) salida.AppendLine(e.Data); };
        servidor.ErrorDataReceived += (_, e) => { lock (salida) salida.AppendLine(e.Data); };
        servidor.BeginOutputReadLine();
        servidor.BeginErrorReadLine();

        using var cliente = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        for (int intento = 0; intento < 100; intento++)
        {
            if (servidor.HasExited)
                throw new InvalidOperationException("Falló el servidor: " + salida);
            try
            {
                if ((await cliente.GetAsync(Url + "/Cuenta/Login")).IsSuccessStatusCode)
                    return;
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            await Task.Delay(300);
        }
        throw new TimeoutException("El servidor no respondió: " + salida);
    }

    [OneTimeTearDown]
    public void Finalizar()
    {
        try
        {
            if (!string.IsNullOrEmpty(Evidencias))
            {
                Reporte.Generar(Evidencias, Resultados);
                File.WriteAllText(Path.Combine(Evidencias, "servidor.log"), salida.ToString());
                foreach (string nombre in new[] { "reporte.html", "resultados.json" })
                    File.Copy(Path.Combine(Evidencias, nombre), Path.Combine(Raiz, nombre), true);
                foreach (var resultado in Resultados.Where(r => r.Captura.Length > 0))
                    File.Copy(Path.Combine(Evidencias, resultado.Captura),
                        Path.Combine(Raiz, Path.GetFileName(resultado.Captura)), true);
                TestContext.Progress.WriteLine("PROYECTO: " + Raiz);
                TestContext.Progress.WriteLine("REPORTE HTML: " + Path.Combine(Raiz, "reporte.html"));
            }
        }
        finally
        {
            if (servidor is { HasExited: false }) servidor.Kill(entireProcessTree: true);
            servidor?.Dispose();
        }
    }
}

public record Resultado(string Nombre, string Historia, string Estado,
    double Segundos, string Captura, string Error);

public abstract class PruebaBase
{
    protected EdgeDriver Navegador = null!;
    protected WebDriverWait Espera = null!;
    private readonly HashSet<string> productosCreados = [];
    private readonly HashSet<string> nombresCreados = [];
    private Stopwatch reloj = null!;

    [SetUp]
    public void Preparar()
    {
        reloj = Stopwatch.StartNew();
        productosCreados.Clear();
        nombresCreados.Clear();
        var opciones = new EdgeOptions();
        if (Environment.GetEnvironmentVariable("SELENIUM_VISIBLE") != "1")
            opciones.AddArgument("--headless=new");
        opciones.AddArgument("--window-size=1440,1000");
        var servicio = EdgeDriverService.CreateDefaultService();
        servicio.HideCommandPromptWindow = true;
        Navegador = new EdgeDriver(servicio, opciones, TimeSpan.FromSeconds(60));
        Navegador.Manage().Window.Size = new System.Drawing.Size(1440, 1000);
        Espera = new WebDriverWait(Navegador, TimeSpan.FromSeconds(15));
        Espera.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    [TearDown]
    public void GuardarEvidenciaYCerrar()
    {
        var contexto = TestContext.CurrentContext;
        string captura = contexto.Test.Name.Split('_')[0] + ".png";
        string error = contexto.Result.Message ?? "";
        string estado = contexto.Result.Outcome.Status.ToString();
        string falloInfraestructura = "";
        try
        {
            if (Navegador != null)
            {
                Navegador.GetScreenshot().SaveAsFile(Path.Combine(EntornoPruebas.Evidencias, captura));
            }
            else throw new InvalidOperationException("No se creó el navegador.");
        }
        catch (Exception ex)
        {
            estado = "Failed";
            error += " Captura no disponible: " + ex.Message;
            falloInfraestructura = error;
            captura = "";
            TestContext.Error.WriteLine(error);
        }

        int indiceResultado = EntornoPruebas.Resultados.Count;
        EntornoPruebas.Resultados.Add(new Resultado(contexto.Test.Name,
            contexto.Test.Properties.Get("Historia")?.ToString() ?? "",
            estado, reloj?.Elapsed.TotalSeconds ?? 0, captura, error));

        try
        {
            // Solo se eliminan los productos creados por esta prueba en SQLite aislado.
            if (Navegador != null && (productosCreados.Count > 0 || nombresCreados.Count > 0))
            {
                Entrar();
                // Registrar también los guardados si falló una aserción antes de obtener su Id.
                foreach (var fila in Navegador.FindElements(By.CssSelector("tbody tr")))
                {
                    string nombre = fila.FindElement(By.CssSelector("[data-product-name]")).GetDomProperty("textContent") ?? "";
                    if (!nombresCreados.Contains(nombre)) continue;
                    var enlace = fila.FindElement(By.CssSelector("a[href*='/Edit/']"));
                    productosCreados.Add(new Uri(enlace.GetAttribute("href")!).AbsolutePath.Split('/').Last());
                }
                foreach (string id in productosCreados)
                {
                    Ir("/Productos/Delete/" + id);
                    if (Navegador.FindElements(By.CssSelector("form[action*='Delete']")).Count > 0)
                    {
                        Pulsar(By.CssSelector("main form button[type='submit']"));
                        EsperarRuta("/Productos");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Se registra el fallo de limpieza: no se oculta como una prueba correcta.
            TestContext.Error.WriteLine("Limpieza: " + ex.Message);
            falloInfraestructura += " No se pudo limpiar el producto de prueba: " + ex.Message;
        }
        finally { Navegador?.Quit(); Navegador?.Dispose(); }
        if (falloInfraestructura.Length > 0)
        {
            EntornoPruebas.Resultados[indiceResultado] =
                EntornoPruebas.Resultados[indiceResultado] with
                { Estado = "Failed", Error = error + " " + falloInfraestructura };
            Assert.Fail(falloInfraestructura);
        }
    }

    protected void Ir(string ruta) => Navegador.Navigate().GoToUrl(EntornoPruebas.Url + ruta);
    protected void EsperarRuta(string ruta) => Espera.Until(driver =>
        new Uri(driver.Url).AbsolutePath.Equals(ruta, StringComparison.OrdinalIgnoreCase));

    protected void Entrar()
    {
        Ir("/Cuenta/Login");
        Campo("usuario", "admin");
        Campo("clave", "Inventario123!");
        Pulsar(By.Id("btn-login"));
        EsperarRuta("/Productos");
    }

    protected void Campo(string id, string texto)
    {
        var campo = Espera.Until(driver => driver.FindElement(By.Id(id)));
        campo.Clear();
        if (texto.Length > 0) campo.SendKeys(texto);
    }

    protected void Pulsar(By selector) => Pulsar(Espera.Until(driver => driver.FindElement(selector)));
    protected void Pulsar(IWebElement elemento)
    {
        ((IJavaScriptExecutor)Navegador).ExecuteScript(
            "arguments[0].scrollIntoView({block:'center',inline:'center',behavior:'instant'});", elemento);
        // Activación de controles con el teclado, sin clics forzados por JavaScript.
        elemento.SendKeys(Keys.Enter);
    }

    protected void Formulario(string nombre, string descripcion, string precio, string cantidad)
    {
        Campo("Nombre", nombre);
        Campo("Descripcion", descripcion);
        Campo("Precio", precio);
        Campo("Cantidad", cantidad);
    }

    protected IWebElement Fila(string nombre) => Espera.Until(driver =>
        driver.FindElements(By.CssSelector("tbody tr")).FirstOrDefault(f =>
            f.FindElement(By.CssSelector("[data-product-name]")).GetDomProperty("textContent") == nombre))!;

    protected string RegistrarCreado(string nombre)
    {
        var enlace = Fila(nombre).FindElement(By.CssSelector("a[href*='/Edit/']"));
        string id = new Uri(enlace.GetAttribute("href")!).AbsolutePath.Split('/').Last();
        productosCreados.Add(id);
        return id;
    }

    protected string Crear(string nombre, string descripcion = "Producto de prueba", string precio = "50", string cantidad = "5")
    {
        nombresCreados.Add(nombre);
        Ir("/Productos/Create");
        Formulario(nombre, descripcion, precio, cantidad);
        Pulsar(By.CssSelector("main form button[type='submit']"));
        EsperarRuta("/Productos");
        return RegistrarCreado(nombre);
    }

    protected static string NombreUnico(string prefijo) => prefijo + "-" + Guid.NewGuid().ToString("N");

    protected void VerificarProducto(string nombre, string descripcion, decimal precio, int cantidad)
    {
        var fila = Fila(nombre);
        ((IJavaScriptExecutor)Navegador).ExecuteScript(
            "arguments[0].scrollIntoView({block:'center',behavior:'instant'});", fila);
        var celdas = fila.FindElements(By.TagName("td"));
        // textContent conserva el dato exacto aunque Edge lo ajuste en varias líneas.
        Assert.That(celdas[0].FindElement(By.CssSelector("[data-product-name]")).GetDomProperty("textContent"), Is.EqualTo(nombre));
        Assert.That(celdas[1].GetDomProperty("textContent"), Is.EqualTo(descripcion));
        string importe = celdas[2].Text.Replace("RD$", "").Trim();
        Assert.That(decimal.Parse(importe, CultureInfo.GetCultureInfo("en-US")), Is.EqualTo(precio));
        Assert.That(celdas[3].Text, Is.EqualTo(cantidad.ToString(CultureInfo.InvariantCulture)));
    }

    protected void ErrorNombre() => Espera.Until(driver =>
        driver.FindElement(By.CssSelector("[data-valmsg-for='Nombre']"))
            .Text.Contains("El nombre es obligatorio."));
}

public static class Reporte
{
    public static void Generar(string carpeta, List<Resultado> resultados)
    {
        string E(string texto) => WebUtility.HtmlEncode(texto);
        var ordenados = resultados.OrderBy(r => r.Nombre).ToList();
        int correctas = ordenados.Count(r => r.Estado == "Passed");
        string Id(Resultado resultado) => E(resultado.Nombre.Split('_')[0]);
        int capturasIncluidas = 0;
        var galeria = string.Join("", ordenados.Select(r =>
        {
            string archivo = Path.Combine(carpeta, r.Captura);
            string evidencia;
            if (r.Captura.Length > 0 && File.Exists(archivo))
            {
                string datos = Convert.ToBase64String(File.ReadAllBytes(archivo));
                evidencia = $"<img loading=\"lazy\" src=\"data:image/png;base64,{datos}\" alt=\"Captura de {E(r.Nombre)}\" />";
                capturasIncluidas++;
            }
            else evidencia = "<p class=\"error\">No se encontró la captura de este escenario.</p>";
            return $"""
                <details class="evidencia" id="{Id(r)}" open>
                <summary><strong>{E(r.Nombre)}</strong><span>{E(r.Historia)} · {(r.Estado == "Passed" ? "Correcta" : E(r.Estado))} · {r.Segundos.ToString("F2", CultureInfo.InvariantCulture)} s</span></summary>
                <figure>{evidencia}<figcaption>{E(r.Captura)} · Captura automática al finalizar el escenario.</figcaption></figure>
                </details>
                """;
        }));
        var filas = string.Join("", ordenados.Select(r => $"""
            <tr><td>{E(r.Historia)}</td><td>{E(r.Nombre)}</td>
            <td class="{(r.Estado == "Passed" ? "ok" : "error")}">{(r.Estado == "Passed" ? "Correcta" : E(r.Estado))}</td>
            <td>{r.Segundos.ToString("F2", CultureInfo.InvariantCulture)} s</td>
            <td><a href="#{Id(r)}">Ver captura</a></td></tr>
            {(r.Error.Length > 0 ? $"<tr><td colspan=\"5\"><pre>{E(r.Error)}</pre></td></tr>" : "")}
            """));
        string html = $$"""
            <!doctype html><html lang="es"><meta charset="utf-8">
            <meta name="viewport" content="width=device-width,initial-scale=1">
            <title>Tienda.Inventario · Reporte Selenium</title>
            <style>body{font:16px system-ui;background:#f4f6fa;color:#172238;margin:0;padding:40px}
            main{max-width:1250px;margin:auto}h1{margin-bottom:8px}.sub{color:#52647d}
            .cards{display:flex;gap:16px;margin:28px 0}.card{background:white;border-radius:12px;padding:22px;flex:1}
            .card b{display:block;font-size:32px}.ok{color:#08763e;font-weight:700}.error{color:#b42318;font-weight:700}
            table{width:100%;border-collapse:collapse;background:white}td,th{padding:15px;text-align:left;border-bottom:1px solid #e4e8ee}
            th{background:#182b49;color:white}a{color:#1755bd}pre{white-space:pre-wrap;overflow-wrap:anywhere}
            .tabla{overflow-x:auto}.evidencia{background:white;border:1px solid #dce3ed;border-radius:12px;margin:20px 0;scroll-margin-top:20px}
            summary{padding:20px;cursor:pointer}summary strong{overflow-wrap:anywhere}summary span{display:block;margin:8px 0 0 18px;color:#52647d;font-size:14px}
            figure{margin:0;padding:0 20px 20px}figure img{display:block;width:100%;height:auto;border:1px solid #e4e8ee;border-radius:6px}
            figcaption{padding-top:10px;color:#52647d;font-size:13px}h2{margin-top:36px}
            @media print{body{padding:0;background:white}summary{cursor:default}.evidencia{break-inside:avoid} }
            footer{margin:24px 0;color:#52647d} @media(max-width:700px){body{padding:12px}.cards{flex-wrap:wrap}td,th{padding:7px} }</style>
            <main><p class="sub">PROYECTO FINAL · PRUEBAS AUTOMATIZADAS</p><h1>Tienda.Inventario</h1>
            <p class="sub">Selenium WebDriver · C# · NUnit · Microsoft Edge · {{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}}</p>
            <div class="cards"><div class="card"><b>{{ordenados.Count}}</b>Escenarios ejecutados</div>
            <div class="card ok"><b>{{correctas}}</b>Correctos</div>
            <div class="card error"><b>{{ordenados.Count - correctas}}</b>Con incidencias</div>
            <div class="card"><b>{{capturasIncluidas}}</b>Capturas incluidas</div></div>
            <div class="tabla"><table><thead><tr><th>Historia</th><th>Escenario</th><th>Resultado</th><th>Duración</th><th>Evidencia</th></tr></thead>
            <tbody>{{filas}}</tbody></table></div>
            <h2>Capturas de los escenarios</h2>
            {{galeria}}
            <footer>Selenium WebDriver · NUnit · ASP.NET Core MVC · SQLite</footer></main></html>
            """;
        File.WriteAllText(Path.Combine(carpeta, "reporte.html"), html, Encoding.UTF8);
        File.WriteAllText(Path.Combine(carpeta, "resultados.json"), JsonSerializer.Serialize(ordenados,
            new JsonSerializerOptions { WriteIndented = true }), Encoding.UTF8);
    }
}

