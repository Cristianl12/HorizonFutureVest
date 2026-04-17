using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using HorizonFutureVest.UITests.PageObjects;
using System.IO;
using System;

namespace HorizonFutureVest.UITests
{
    [TestFixture]
    public class SimulationUITests
    {
        private IWebDriver _driver;
        private string _reportsFolder;

        [OneTimeSetUp]
        public void GlobalSetup()
        {
            var projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
            _reportsFolder = Path.Combine(projectDir, "TestReports");
            if (!Directory.Exists(_reportsFolder))
            {
                Directory.CreateDirectory(_reportsFolder);
            }
        }

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();
            // Descomentar si se quiere correr sin abrir ventana
            // options.AddArgument("--headless"); 
            options.AddArgument("--start-maximized");
            _driver = new ChromeDriver(options);
        }

        [Test]
        public void HU06_Simulacion_Exitosa_Con_Datos_Reales()
        {
            var simPage = new SimulationPage(_driver);
            
            // 1. Navegar
            simPage.EnsurePageOpen();

            // 2. Ingresar datos de semilla REALES (República Dominicana, 2024)
            simPage.FillSimulationForm("República Dominicana", "2024");

            // 3. Simular
            simPage.SubmitSimulation();

            // 4. Assert que contenga un porcentaje (el cálculo exacto podría variar pero debe decir %)
            var resultado = simPage.GetResultText();
            Assert.That(resultado.Contains("Resultado:"), Is.True, "El panel de alerta no apareció.");
            Assert.That(resultado.Contains("%"), Is.True, "No se generó el símbolo de porcentaje.");
            
            TakeScreenshot("TEST01_SimulacionExitosa_DOM2024");
        }

        [Test]
        public void HU06_Simulacion_Retorna_Datos_Insuficientes()
        {
            var simPage = new SimulationPage(_driver);
            
            // 1. Navegar
            simPage.EnsurePageOpen();

            // 2. Datos faltantes en BD (República Dominicana, 2025 o un año irreal)
            simPage.FillSimulationForm("República Dominicana", "2050");

            // 3. Simular
            simPage.SubmitSimulation();

            // 4. Assert
            var resultado = simPage.GetResultText();
            Assert.That(resultado.Contains("No hay datos suficientes"), Is.True, "No apareció el error de datos insuficientes.");
            
            TakeScreenshot("TEST02_SimulacionSinDatos_DOM2050");
        }

        [TearDown]
        public void Teardown()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                TakeScreenshot("TEST_FAILED_" + TestContext.CurrentContext.Test.Name);
            }

            _driver?.Quit();
            _driver?.Dispose();
        }

        private void TakeScreenshot(string fileName)
        {
            if (_driver is ITakesScreenshot takesScreenshot)
            {
                var screenshot = takesScreenshot.GetScreenshot();
                var path = Path.Combine(_reportsFolder, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                screenshot.SaveAsFile(path);
            }
        }
    }
}
