using System;
using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Tarea4SeleniumTests
{
    [TestFixture]
    public class InventarioSeleniumTests : BaseTest
    {
        private void AbrirAppYLimpiarStorage()
        {
            Driver.Navigate().GoToUrl(BaseUrl);
            Wait.Until(d => d.FindElement(By.Id("login-form")));
            ((IJavaScriptExecutor)Driver).ExecuteScript("localStorage.clear();");
            Driver.Navigate().Refresh();
            Wait.Until(d => d.FindElement(By.Id("login-form")));
        }

        private void LoginComoAdmin(string user = "admin", string pass = "Admin1234", bool resetStorage = true)
        {
            if (resetStorage)
            {
                AbrirAppYLimpiarStorage();
            }
            else
            {
                Driver.Navigate().GoToUrl(BaseUrl);
                Wait.Until(d => d.FindElement(By.Id("login-form")));
            }

            var userInput = Driver.FindElement(By.Id("username"));
            var passInput = Driver.FindElement(By.Id("password"));
            var loginBtn = Driver.FindElement(By.Id("btn-login"));

            userInput.Clear();
            if (!string.IsNullOrEmpty(user)) userInput.SendKeys(user);

            passInput.Clear();
            if (!string.IsNullOrEmpty(pass)) passInput.SendKeys(pass);

            loginBtn.Click();
        }

        private string ObtenerLoginError()
        {
            var el = Wait.Until(d => d.FindElement(By.Id("login-error")));
            return el.Text.Trim();
        }

        private string ObtenerCrudFeedback()
        {
            var el = Wait.Until(d => d.FindElement(By.Id("crud-feedback")));
            return el.Text.Trim();
        }

        private void CrearEquipo(string nombre, string categoriaValue, string cantidad)
        {
            var nameInput = Wait.Until(d => d.FindElement(By.Id("item-name")));
            var catSelect = new SelectElement(Driver.FindElement(By.Id("item-category")));
            var qtyInput = Driver.FindElement(By.Id("item-qty"));
            var saveBtn = Driver.FindElement(By.Id("btn-save-item"));

            nameInput.Clear();
            if (!string.IsNullOrEmpty(nombre)) nameInput.SendKeys(nombre);

            if (!string.IsNullOrEmpty(categoriaValue))
                catSelect.SelectByValue(categoriaValue);
            else
                catSelect.SelectByIndex(0);

            qtyInput.Clear();
            if (!string.IsNullOrEmpty(cantidad)) qtyInput.SendKeys(cantidad);

            saveBtn.Click();
        }

        // ================= HU-01: INICIO DE SESIÓN =================

        [Test, Order(1)]
        public void HU01_CP01_LoginExitoso_CaminoFeliz()
        {
            LoginComoAdmin("admin", "Admin1234");
            var dashboard = Wait.Until(d => d.FindElement(By.Id("dashboard-view")));
            var welcome = Wait.Until(d => d.FindElement(By.Id("welcome-user")));

            Assert.That(dashboard.Displayed, Is.True);
            Assert.That(welcome.Text, Does.Contain("admin"));
            GuardarEvidencia("HU01_CP01_Login_Feliz");
        }

        [Test, Order(2)]
        public void HU01_CP02_PasswordIncorrecto_PruebaNegativa()
        {
            LoginComoAdmin("admin", "ClaveIncorrecta99");
            string mensaje = ObtenerLoginError();

            Assert.That(mensaje, Does.Contain("Credenciales incorrectas."));
            GuardarEvidencia("HU01_CP02_Login_Negativa");
        }

        [Test, Order(3)]
        public void HU01_CP03_LongitudMinimaInvalida_PruebaLimites()
        {
            LoginComoAdmin("adm", "12345");
            string mensaje = ObtenerLoginError();

            Assert.That(mensaje, Does.Contain("Usuario mínimo 4 caracteres y contraseña mínimo 6."));
            GuardarEvidencia("HU01_CP03_Login_Limites");
        }

        // ================= HU-02: CREACIÓN (CREATE) =================

        [Test, Order(4)]
        public void HU02_CP04_CrearEquipoValido_CaminoFeliz()
        {
            LoginComoAdmin();
            CrearEquipo("Monitor Dell UltraSharp 27", "Computo", "6");

            string mensaje = ObtenerCrudFeedback();
            string tablaTexto = Driver.FindElement(By.Id("items-tbody")).Text;

            Assert.That(mensaje, Does.Contain("Equipo registrado correctamente."));
            Assert.That(tablaTexto, Does.Contain("Monitor Dell UltraSharp 27"));
            GuardarEvidencia("HU02_CP04_Crear_Feliz");
        }

        [Test, Order(5)]
        public void HU02_CP05_SinCategoria_PruebaNegativa()
        {
            LoginComoAdmin();
            CrearEquipo("Teclado Mecánico RGB", "", "3");

            string mensaje = ObtenerCrudFeedback();

            Assert.That(mensaje, Does.Contain("Debes seleccionar una categoría."));
            GuardarEvidencia("HU02_CP05_Crear_Negativa");
        }

        [Test, Order(6)]
        public void HU02_CP06_ValoresLimiteInferiorYSuperior_PruebaLimites()
        {
            LoginComoAdmin();
            CrearEquipo("UPS", "Perifericos", "100");

            string mensaje = ObtenerCrudFeedback();
            string tablaTexto = Driver.FindElement(By.Id("items-tbody")).Text;

            Assert.That(mensaje, Does.Contain("Equipo registrado correctamente."));
            Assert.That(tablaTexto, Does.Contain("UPS"));
            GuardarEvidencia("HU02_CP06_Crear_Limites");
        }

        // ================= HU-03: CONSULTA Y FILTRO (READ) =================

        [Test, Order(7)]
        public void HU03_CP07_FiltrarPorNombreExistente_CaminoFeliz()
        {
            LoginComoAdmin();
            var searchInput = Wait.Until(d => d.FindElement(By.Id("search-input")));
            searchInput.Clear();
            searchInput.SendKeys("Focusrite");

            var filas = Driver.FindElements(By.CssSelector("#items-tbody tr"));
            Assert.That(filas.Count, Is.GreaterThan(0));
            Assert.That(filas.First().Text, Does.Contain("Focusrite"));
            GuardarEvidencia("HU03_CP07_Buscar_Feliz");
        }

        [Test, Order(8)]
        public void HU03_CP08_FiltrarSinCoincidencias_PruebaNegativa()
        {
            LoginComoAdmin();
            var searchInput = Wait.Until(d => d.FindElement(By.Id("search-input")));
            searchInput.Clear();
            searchInput.SendKeys("ProyectorInexistente999");

            var filas = Driver.FindElements(By.CssSelector("#items-tbody tr"));
            var emptyMsg = Driver.FindElement(By.Id("empty-table-msg"));

            Assert.That(filas.Count, Is.EqualTo(0));
            Assert.That(emptyMsg.Displayed, Is.True);
            Assert.That(emptyMsg.Text, Does.Contain("No hay equipos registrados."));
            GuardarEvidencia("HU03_CP08_Buscar_Negativa");
        }

        [Test, Order(9)]
        public void HU03_CP09_FiltroUnCaracterYLimpieza_PruebaLimites()
        {
            LoginComoAdmin();
            var searchInput = Wait.Until(d => d.FindElement(By.Id("search-input")));
            searchInput.Clear();
            searchInput.SendKeys("L");
            searchInput.Clear();
            searchInput.SendKeys(" ");
            searchInput.SendKeys(Keys.Backspace);

            var filas = Driver.FindElements(By.CssSelector("#items-tbody tr"));
            Assert.That(filas.Count, Is.GreaterThanOrEqualTo(1));
            GuardarEvidencia("HU03_CP09_Buscar_Limites");
        }

        // ================= HU-04: ACTUALIZACIÓN (UPDATE) =================

        [Test, Order(10)]
        public void HU04_CP10_EditarEquipoValido_CaminoFeliz()
        {
            LoginComoAdmin();
            var editBtn = Wait.Until(d => d.FindElement(By.CssSelector("#items-tbody tr:first-child .btn-edit")));
            editBtn.Click();

            var nameInput = Driver.FindElement(By.Id("item-name"));
            var qtyInput = Driver.FindElement(By.Id("item-qty"));
            var saveBtn = Driver.FindElement(By.Id("btn-save-item"));

            nameInput.Clear();
            nameInput.SendKeys("Laptop Lenovo ThinkPad X1");
            qtyInput.Clear();
            qtyInput.SendKeys("8");
            saveBtn.Click();

            string mensaje = ObtenerCrudFeedback();
            string primeraFila = Driver.FindElement(By.CssSelector("#items-tbody tr:first-child")).Text;

            Assert.That(mensaje, Does.Contain("Equipo actualizado correctamente."));
            Assert.That(primeraFila, Does.Contain("Laptop Lenovo ThinkPad X1"));
            GuardarEvidencia("HU04_CP10_Editar_Feliz");
        }

        [Test, Order(11)]
        public void HU04_CP11_CantidadCeroInvalida_PruebaNegativa()
        {
            LoginComoAdmin();
            var editBtn = Wait.Until(d => d.FindElement(By.CssSelector("#items-tbody tr:first-child .btn-edit")));
            editBtn.Click();

            var qtyInput = Driver.FindElement(By.Id("item-qty"));
            var saveBtn = Driver.FindElement(By.Id("btn-save-item"));

            qtyInput.Clear();
            qtyInput.SendKeys("0");
            saveBtn.Click();

            string mensaje = ObtenerCrudFeedback();
            Assert.That(mensaje, Does.Contain("La cantidad debe estar entre 1 y 100."));
            GuardarEvidencia("HU04_CP11_Editar_Negativa");
        }

        [Test, Order(12)]
        public void HU04_CP12_Nombre40CharsYCantidadMinima1_PruebaLimites()
        {
            LoginComoAdmin();
            var editBtn = Wait.Until(d => d.FindElement(By.CssSelector("#items-tbody tr:first-child .btn-edit")));
            editBtn.Click();

            string nombre40 = new string('A', 40);
            var nameInput = Driver.FindElement(By.Id("item-name"));
            var qtyInput = Driver.FindElement(By.Id("item-qty"));
            var saveBtn = Driver.FindElement(By.Id("btn-save-item"));

            nameInput.Clear();
            nameInput.SendKeys(nombre40);
            qtyInput.Clear();
            qtyInput.SendKeys("1");
            saveBtn.Click();

            string mensaje = ObtenerCrudFeedback();
            Assert.That(mensaje, Does.Contain("Equipo actualizado correctamente."));
            GuardarEvidencia("HU04_CP12_Editar_Limites");
        }

        // ================= HU-05: ELIMINACIÓN (DELETE) =================

        [Test, Order(13)]
        public void HU05_CP13_EliminarPrimerEquipo_CaminoFeliz()
        {
            LoginComoAdmin();
            var delBtn = Wait.Until(d => d.FindElement(By.CssSelector("#items-tbody tr:first-child .btn-delete")));
            delBtn.Click();

            string mensaje = ObtenerCrudFeedback();
            Assert.That(mensaje, Does.Contain("Equipo eliminado correctamente."));
            GuardarEvidencia("HU05_CP13_Eliminar_Feliz");
        }

        [Test, Order(14)]
        public void HU05_CP14_PersistenciaTrasRefresh_PruebaNegativa()
        {
            LoginComoAdmin();
            var filasIniciales = Driver.FindElements(By.CssSelector("#items-tbody tr")).Count;

            var delBtn = Driver.FindElement(By.CssSelector("#items-tbody tr:first-child .btn-delete"));
            delBtn.Click();
            ObtenerCrudFeedback();

            Driver.Navigate().Refresh();
            LoginComoAdmin(resetStorage: false);

            var filasTrasRefresh = Driver.FindElements(By.CssSelector("#items-tbody tr")).Count;
            Assert.That(filasTrasRefresh, Is.EqualTo(filasIniciales - 1));
            GuardarEvidencia("HU05_CP14_Eliminar_Persistencia");
        }

        [Test, Order(15)]
        public void HU05_CP15_VaciarInventarioCompleto_PruebaLimites()
        {
            LoginComoAdmin();
            while (true)
            {
                var botonesEliminar = Driver.FindElements(By.CssSelector("#items-tbody tr .btn-delete"));
                if (botonesEliminar.Count == 0) break;
                botonesEliminar.First().Click();
                System.Threading.Thread.Sleep(150);
            }

            var emptyMsg = Driver.FindElement(By.Id("empty-table-msg"));
            Assert.That(emptyMsg.Displayed, Is.True);
            Assert.That(emptyMsg.Text, Does.Contain("No hay equipos registrados."));
            GuardarEvidencia("HU05_CP15_Eliminar_Vacio");
        }
    }
}
