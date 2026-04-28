using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Portal.Core.Helpers;

namespace Portal.Business.Pages
{
    public partial class ReportHeader
    {
        private readonly IWebDriver _driver;
        private readonly CommonActions _actions;
        public ReportHeader(IWebDriver driver)
        {
            _driver = driver;
            _actions = new CommonActions(driver);
        }

        public ReportContactUs ClickOnContactusButton()
        {
            //driver.FindElement(_contactusButton).Click();
            _actions.Click(_contactusButton);
            return new ReportContactUs(_driver);
        }
    }
}
