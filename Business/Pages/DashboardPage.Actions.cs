using OpenQA.Selenium;
using Portal.Core.Helpers;


namespace Portal.Business.Pages
{
    public partial class DashboardPage
    {
        private readonly IWebDriver _driver;
        private readonly CommonActions _actions;
        private const string _dashboardName = "Test Dashboard";        

        public DashboardPage(IWebDriver driver)
        {
            _driver = driver;
            _actions = new CommonActions(driver);
        }

        public void ValidateCTAAddDashboardButton()
        {
            _actions.WaitForElementToBeVisible(_addDashboardButton);
            _actions.Click(_addDashboardButton);
        }

        public void FillAndSaveDashboardForm()
        {
            _actions.WaitForElementToBeVisible(_dashboardNameField);
            _actions.EnterText(_dashboardNameField, _dashboardName);
            _actions.EnterText(_dashboardDescriptionField, _dashboardName);
            _actions.Click(_createDashboardButton);
        }
         
        public bool IsDashboardCreated()
        {
            try
            {
                _actions.WaitForElementToBeVisible(_dashboardPageHeader);
                return true;
            }
            catch
            {
                return false;
            }
        }


    }
}
