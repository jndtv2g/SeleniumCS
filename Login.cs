using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using log4net;

namespace AnytimeMailbox.Pages
{
    public class Login
    {
        private IWebDriver driver;
        private static readonly ILog log = LogManager.GetLogger(typeof(Login)); // sets up logger for this Login class

        // Locators

        // [JNV 8/14] Locators for login button on homepage not working as expected.
        // private By homePageLoginBtn = By.ClassName("loginmenu");
        // private By homePageLoginBtn = By.XPath("//a[text()='LOG IN']");
        private By email = By.Id("f_uid");
        private By password = By.Id("f_pwd");
        private By loginButton = By.XPath("//button[@data-qa='login-button']");
        private By captcha = By.XPath("//div[@class='recaptcha-checkbox-border']");
        private By errorMessage = By.ClassName("alert");


        // Constructor to pass the driver from test class to this page
        public Login(IWebDriver driver)
        {
            this.driver = driver;
        }


        // Actions

        public void navigateToSite()
        {
            driver.Navigate().GoToUrl("https://signup.anytimemailbox.com/login");
            // Console.WriteLine("Navigated to site: " + driver.Url);
            log.Info("Navigated to site: " + driver.Url);
            System.Threading.Thread.Sleep(2000);
        }

        public void enterEmail(string userEmail)
        {
            driver.FindElement(email).SendKeys(userEmail);
            log.Info("Email entered: " + userEmail);
            System.Threading.Thread.Sleep(2000);
        }

        public void enterPassword(string userPassword)
        {
            driver.FindElement(password).SendKeys(userPassword);
            log.Info("Password entered");
            System.Threading.Thread.Sleep(2000);
        }

        public void clickCaptcha()
        {
            // This method is not implemented as the captcha requires manual intervention.
            driver.FindElement(captcha).Click();
            log.Info("Captcha clicked");
            System.Threading.Thread.Sleep(2000);
        }

        public void clickLoginButton()
        {
            driver.FindElement(loginButton).Click();
            log.Info("Clicked login button");
            System.Threading.Thread.Sleep(2000);
        }

        public string getErrorMessage()
        {
            return driver.FindElement(errorMessage).Text;
        }

        public void AssertInvalidLogin(string expectedMessage)
        {
            string actualMessage = getErrorMessage();
            log.Info("Actual error message: " + actualMessage);
            Assert.That(actualMessage, Is.EqualTo(expectedMessage),
                "The error message for invalid login is not as expected.");
        }
    }
}
