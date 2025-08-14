using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using log4net;

namespace AnytimeMailbox.Pages
{
    public class Locations
    {
        private IWebDriver driver;
        private static readonly ILog log = LogManager.GetLogger(typeof(Locations)); // sets up logger for this Locations class

        // Locators
        private By addressSearch = By.Id("lookup");
        

        // Constructor to pass the driver from test class to this page
        public Locations(IWebDriver driver)
        {
            this.driver = driver;
        }


        // Actions

        public void navigateToSite()
        {
            driver.Navigate().GoToUrl("https://anytimemailbox.com/");
            log.Info("Navigated to site: " + driver.Url);
            System.Threading.Thread.Sleep(2000); // wait for page load
        }

        public void enterValidSearchAddress(string userAddressSearch)
        {
            driver.FindElement(addressSearch).SendKeys(userAddressSearch);
            log.Info("Entered search query: " + userAddressSearch);
            Thread.Sleep(2000); 
            driver.FindElement(addressSearch).SendKeys(Keys.Enter); // submit search
            Thread.Sleep(2000); // wait for results to load
        }

        public void enterInvalidSearchAddress(string userAddressSearch)
        {
            driver.FindElement(addressSearch).SendKeys(userAddressSearch);
            log.Info("Entered search query: " + userAddressSearch);
            Thread.Sleep(2000); 
            driver.FindElement(addressSearch).SendKeys(Keys.Enter); // submit search
            Thread.Sleep(2000); // wait for results to load
        }

        public void AssertValidSearchResultsPresent()
        {
            string pageText = driver.FindElement(By.TagName("body")).Text;
            log.Info("Checking if results contain 'locations found'");
            Assert.IsTrue(pageText.Contains("locations found"));
        }

        public void AssertInvalidSearchResults()
        {
            string pageText = driver.FindElement(By.TagName("body")).Text;
            log.Info("Checking if results contain 'locations found'");
            Assert.IsTrue(pageText.Contains("We are unable to locate the place you entered. Please try again."));
        }
    }
}
