using OpenQA.Selenium;
using Portal.Core.Helpers;
using Serilog;


namespace Portal.Business.Pages
{
    public partial class HomePageReportPortal
    {
        private readonly IWebDriver _driver;
        private readonly CommonActions _actions;
        private readonly ReportHeader _reportHeader;
        

        public HomePageReportPortal(IWebDriver driver)
        {
            _driver = driver;
            _actions = new CommonActions(driver);

            _reportHeader = new ReportHeader(_driver);            
        }

        public ReportContactUs GoToContactusPage()
        {
            return _reportHeader.ClickOnContactusButton();
        }

        public void GoToDemoPage()
        {
            Log.Debug("Windows before click: {Count}", _driver.WindowHandles.Count);

            _actions.Click(_trydemoButton);
            System.Threading.Thread.Sleep(1000);

            Log.Debug("Windows after click: {Count}", _driver.WindowHandles.Count);

            // If a new window was opened, switch to it
            if (_driver.WindowHandles.Count > 1)
            {
                string newWindow = _driver.WindowHandles.Last();
                _driver.SwitchTo().Window(newWindow);
                Log.Debug("Switched to new window. URL: {Url}", _driver.Url);
            }
            
        }

    }
}
