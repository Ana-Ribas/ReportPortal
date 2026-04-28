using OpenQA.Selenium;
using Portal.Core.Helpers;


namespace Portal.Business.Pages
{
    public partial class DemoSideBar
    {
        private readonly IWebDriver _driver;
        private readonly CommonActions _actions;

        public DemoSideBar(IWebDriver driver)
        {
            _driver = driver;
            _actions = new CommonActions(driver);
        }

        public void ClickOnDashboardButton()
        {
            Console.WriteLine(" before Clicking on the sidebar Dashboard button");
            _actions.WaitForElementToBeVisible(_DashboardButton);
            Console.WriteLine("After Clicking on the sidebar Dashboard button");

            _actions.Click(_DashboardButton);
            _actions.WaitForUrlToContain("dashboard");                       
        }

        public bool IsDashboardPageDisplayed()
        {
            try
            {
                _actions.WaitForUrlToContain("dashboard");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
