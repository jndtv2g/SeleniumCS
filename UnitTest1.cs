using AnytimeMailbox.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using log4net;

namespace AnytimeMailbox
{
    public class AnytimeMailbox
    {
        IWebDriver driver;
        Login login;
        Locations locations;

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized"); // start browser maximized

            driver = new ChromeDriver(options); // pass options to ChromeDriver

            // Initialize the Login page object
            login = new Login(driver);

            // Initialize the Locations page object
            locations = new Locations(driver);
        }

        [Test]
        public void VerifyInvalidLogin()
        {
            login.navigateToSite();
            login.enterEmail("invalid@email.com");
            login.enterPassword("password123");
            login.clickCaptcha(); // This will require manual intervention to solve the captcha
            login.clickLoginButton();

            // Assert that the error message is displayed
            login.AssertInvalidLogin("Invalid credentials, please try again!");
        }

        [Test]
        public void VerifyValidAddressSearchReturnsLocation()
        {
            locations.navigateToSite();
            // Enter a search address
            string userAddressSearch = "509 Amsterdam Ave";
            locations.enterValidSearchAddress(userAddressSearch);

            // Assert that search results are present
            locations.AssertValidSearchResultsPresent();
        }

        [Test]
        public void VerifyInvalidAddressSearchError()
        {
            locations.navigateToSite();
            // Enter a search address
            string userAddressSearch = "akjdshambzmakdjhqwemnb2019783109";
            locations.enterValidSearchAddress(userAddressSearch);

            // Assert that search results did not return any locations and returned error instead
            locations.AssertInvalidSearchResults();
        }



        [TearDown]
        public void CloseBrowser()
        {
            driver.Quit();
        }
    }
}
