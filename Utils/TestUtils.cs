using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumTests.Utils
{
    public class TestUtils
    {
        public static bool IsElementPresent(IWebDriver driver, By locator, int timeoutSeconds = 5)
        {
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds)).Until(d => d.FindElement(locator));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void WaitForElement(IWebDriver driver, By locator, int timeoutSeconds = 10)
        {
            new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds)).Until(d => d.FindElement(locator).Displayed);
        }
    }
}
