using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace HorizonFutureVest.UITests.PageObjects
{
    public class CountriesPage : BasePage
    {
        private readonly string _url = "http://localhost:5218/Countries";

        public CountriesPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By PageTitle => By.TagName("h2");
        private By CreateButton => By.CssSelector("a.btn.btn-primary");
        private By TableRows => By.CssSelector("table.table tbody tr");
        private By NameInput => By.Id("Name");
        private By IsoCodeInput => By.Id("IsoCode");
        private By SaveButton => By.CssSelector("button[type='submit']");
        private By BackButton => By.CssSelector("a.btn.btn-secondary");

        public void NavigateToIndex()
        {
            Driver.Navigate().GoToUrl(_url);
            Wait.Until(ExpectedConditions.ElementIsVisible(PageTitle));
        }

        public string GetPageTitle()
        {
            return Driver.FindElement(PageTitle).Text;
        }

        public int GetRowCount()
        {
            var rows = Driver.FindElements(TableRows);
            return rows.Count;
        }

        public bool TableContainsCountry(string countryName)
        {
            var rows = Driver.FindElements(TableRows);
            foreach (var row in rows)
            {
                if (row.Text.Contains(countryName))
                    return true;
            }
            return false;
        }

        public void ClickCreateNew()
        {
            Driver.FindElement(CreateButton).Click();
            Wait.Until(ExpectedConditions.ElementIsVisible(NameInput));
        }

        public void FillCountryForm(string name, string isoCode)
        {
            var nameField = Wait.Until(ExpectedConditions.ElementIsVisible(NameInput));
            nameField.Clear();
            nameField.SendKeys(name);

            var isoField = Driver.FindElement(IsoCodeInput);
            isoField.Clear();
            isoField.SendKeys(isoCode);
        }

        public void SubmitForm()
        {
            Driver.FindElement(SaveButton).Click();
        }

        public void ClickEditForCountry(string countryName)
        {
            var rows = Driver.FindElements(TableRows);
            foreach (var row in rows)
            {
                if (row.Text.Contains(countryName))
                {
                    row.FindElement(By.CssSelector("a.btn.btn-warning")).Click();
                    Wait.Until(ExpectedConditions.ElementIsVisible(NameInput));
                    return;
                }
            }
            throw new Exception($"No se encontró el país {countryName} para editar.");
        }

        public void ClickDeleteForCountry(string countryName)
        {
            var rows = Driver.FindElements(TableRows);
            foreach (var row in rows)
            {
                if (row.Text.Contains(countryName))
                {
                    row.FindElement(By.CssSelector("a.btn.btn-danger")).Click();
                    Wait.Until(ExpectedConditions.TextToBePresentInElement(Driver.FindElement(PageTitle), "Eliminar"));
                    return;
                }
            }
            throw new Exception($"No se encontró el país {countryName} para eliminar.");
        }

        public void ConfirmDelete()
        {
            Driver.FindElement(By.CssSelector("button.btn.btn-danger")).Click();
            Wait.Until(ExpectedConditions.ElementIsVisible(PageTitle));
        }

        public void ClickBack()
        {
            Driver.FindElement(BackButton).Click();
        }
    }
}
