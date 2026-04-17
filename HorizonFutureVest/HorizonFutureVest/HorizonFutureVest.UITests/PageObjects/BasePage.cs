using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace HorizonFutureVest.UITests.PageObjects
{
    public class BasePage
    {
        protected IWebDriver Driver;
        protected WebDriverWait Wait;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }
    }
}
