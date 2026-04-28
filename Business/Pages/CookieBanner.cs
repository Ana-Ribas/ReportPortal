using OpenQA.Selenium;
using Portal.Core.Helpers;


namespace Portal.Business.Pages
{
    public class CookieBanner
    {

        private readonly By acceptCookiesButton = By.Id("onetrust-accept-btn-handler");
        private readonly CommonActions _actions;

        public CookieBanner(IWebDriver driver) 
        {
            
            _actions = new CommonActions(driver);
        }

        public void AcceptCookies()
        {
            _actions.WaitForElementToBeVisible(acceptCookiesButton);
            _actions.Click(acceptCookiesButton);
        }
    }
}
