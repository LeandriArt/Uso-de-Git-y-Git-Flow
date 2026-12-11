using OpenQA.Selenium;
namespace Tienda.Inventario.Tests;
[TestFixture, NonParallelizable]
public class PruebasIncremento : PruebaBase
{
 [Test, Property("Historia", "HU06")]
 public void TC16_CerrarSesionBloqueaInventario() {
  Entrar(); Pulsar(By.Id("btn-logout")); EsperarRuta("/Cuenta/Login");
  Ir("/Productos"); EsperarRuta("/Cuenta/Login");
  Assert.That(Navegador.FindElements(By.CssSelector("tbody tr")), Is.Empty);
 }
 [Test, Property("Historia", "HU07")]
 public void TC17_BusquedaIgnoraAcentosYLimpiaSinResultados() {
  Entrar(); string n=NombreUnico("Café"); Crear(n,"Accesorio", "10", "2");
  Campo("product-search","CAFE"); Assert.That(Fila(n).Displayed, Is.True);
  Campo("product-search","zzzzsincoincidencia");
  Assert.That(Fila(n).Displayed, Is.False); Assert.That(Navegador.FindElement(By.Id("no-results")).Displayed, Is.True);
  Pulsar(By.Id("clear-filters")); Assert.That(Fila(n).Displayed, Is.True);
 }
 [Test, Property("Historia", "HU08")]
 public void TC18_FiltroExistenciasSeCombinaConBusqueda() {
  Entrar(); string a=NombreUnico("Disponible"), b=NombreUnico("Agotado"); Crear(a,"Prueba", "10", "2"); Crear(b,"Prueba", "10", "0");
  var filtro=Navegador.FindElement(By.Id("stock-filter"));
  filtro.FindElement(By.CssSelector("option[value=empty]")).Click(); Assert.That(Fila(a).Displayed, Is.False); Assert.That(Fila(b).Displayed, Is.True);
  Campo("product-search",a); Assert.That(Navegador.FindElement(By.Id("no-results")).Displayed, Is.True);
  Campo("product-search",""); filtro.FindElement(By.CssSelector("option[value=available]")).Click(); Assert.That(Fila(a).Displayed, Is.True); Assert.That(Fila(b).Displayed, Is.False);
 }
 [Test, Property("Historia", "HU09")]
 public void TC19_ResumenCalculaTotalesReales() {
  Entrar(); Crear(NombreUnico("Resumen"),"Resumen", "12.50", "4"); Crear(NombreUnico("SinStock"),"Resumen", "99", "0");
  var cifras=Navegador.FindElements(By.CssSelector(".stat-card > strong"));
  Assert.That(cifras[0].Text,Is.EqualTo("2")); Assert.That(cifras[1].Text,Is.EqualTo("4"));
  Assert.That(cifras[2].Text,Does.Contain("50.00")); Assert.That(cifras[3].Text,Is.EqualTo("1"));
 }
 [Test, Property("Historia", "HU10")]
 public void TC20_InterfazMovilSinDesbordamientoDePagina() {
  Entrar(); Crear(NombreUnico("Movil"),new string('d',500));
  Navegador.Manage().Window.Size=new System.Drawing.Size(390,844);
  long ancho=Convert.ToInt64(((IJavaScriptExecutor)Navegador).ExecuteScript("return document.documentElement.scrollWidth"));
  long ventana=Convert.ToInt64(((IJavaScriptExecutor)Navegador).ExecuteScript("return window.innerWidth"));
  Assert.That(ancho,Is.LessThanOrEqualTo(ventana));
  Assert.That(Navegador.FindElement(By.CssSelector("a[href='/Productos/Create']")).Displayed,Is.True);
 }
}

