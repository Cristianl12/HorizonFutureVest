using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace HorizonFutureVest.UITests.PageObjects
{
    public class SimulationPage : BasePage
    {
        private readonly string _url = "http://localhost:5218/Simulation";

        public SimulationPage(IWebDriver driver) : base(driver) { }

        // Locators
        private By CountryDropdown => By.Name("countryId");
        private By YearInput => By.Name("year");
        private By SubmitButton => By.CssSelector("button[type='submit']");
        private By ResultAlert => By.CssSelector(".alert.alert-info");

        public void EnsurePageOpen()
        {
            if (Driver.Url != _url)
            {
                Driver.Navigate().GoToUrl(_url);
            }
        }

        public void FillSimulationForm(string countryName, string year)
        {
            Wait.Until(ExpectedConditions.ElementIsVisible(CountryDropdown));
            var selectElement = new SelectElement(Driver.FindElement(CountryDropdown));
            selectElement.SelectByText(countryName);

            var yearField = Driver.FindElement(YearInput);
            yearField.Clear();
            yearField.SendKeys(year);
        }

        public void SubmitSimulation()
        {
            Driver.FindElement(SubmitButton).Click();
        }

        public string GetResultText()
        {
            Wait.Until(ExpectedConditions.ElementIsVisible(ResultAlert));
            return Driver.FindElement(ResultAlert).Text;
        }
    }
}
