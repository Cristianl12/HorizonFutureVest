using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using HorizonFutureVest.UITests.PageObjects;
using System.IO;
using System;

namespace HorizonFutureVest.UITests
{
    [TestFixture]
    public class CountryUITests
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
            options.AddArgument("--start-maximized");
            _driver = new ChromeDriver(options);
        }

        [Test]
        public void HU01_HU02_Prueba_Ciclo_Vida_CRUD_Pais()
        {
            var countryPage = new CountriesPage(_driver);
            string baseName = "CostaRica_" + Guid.NewGuid().ToString().Substring(0, 4);
            string initialName = baseName + "_New";
            string editedName = baseName + "_Edited";
            string iso = "CR";

            // 1. CREATE
            countryPage.NavigateToIndex();
            countryPage.ClickCreateNew();
            countryPage.FillCountryForm(initialName, iso);
            countryPage.SubmitForm();
            Assert.That(countryPage.TableContainsCountry(initialName), Is.True, "Fallo al crear el país.");
            TakeScreenshot("CRUD_01_Created");

            // 2. UPDATE
            countryPage.ClickEditForCountry(initialName);
            countryPage.FillCountryForm(editedName, "CR"); 
            countryPage.SubmitForm();
            Assert.That(countryPage.TableContainsCountry(editedName), Is.True, "Fallo al editar el país.");
            TakeScreenshot("CRUD_02_Updated");

            // 3. DELETE
            countryPage.ClickDeleteForCountry(editedName);
            TakeScreenshot("CRUD_03_ConfirmDeletePage");
            countryPage.ConfirmDelete();
            
            // 4. VERIFY DEletion
            Assert.That(countryPage.TableContainsCountry(editedName), Is.False, "Fallo: El país sigue apareciendo tras eliminarlo.");
            TakeScreenshot("CRUD_04_DeletedVerification");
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
