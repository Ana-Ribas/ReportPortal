using OpenQA.Selenium;
using Portal.Core.Helpers;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Business.Pages
{
    public partial class ReportDemoLogin
    {
        private readonly IWebDriver _driver;
        private readonly CommonActions _actions;
        private const string ExpectedLoginUrl = "https://demo.reportportal.io/ui/#login";
        private const string LoginUrlPart = "#login";
        private const string UrlPart = "launches";

        public ReportDemoLogin(IWebDriver driver) 
        {
            _driver = driver;
            _actions = new CommonActions(driver);
        }

        public void ValidateCurrentPage()
        {
            // Wait for the URL to contain the expected part
            _actions.WaitForUrlToContain(LoginUrlPart);

            string currentURL = _driver.Url;
            Log.Debug("Current URL: {CurrentUrl}", currentURL);
            if (!currentURL.Contains(ExpectedLoginUrl))
            {
                throw new Exception($"Expected URL to contain: {ExpectedLoginUrl}, but got: {currentURL}");
            }
        }

        public void FillLoginForm(string username, string password)
        {
            _actions.WaitForElementToBeVisible(_loginField);

            _actions.FindElement(_loginField);
            Log.Debug("Page container found, proceeding to fill login form.");
            _actions.ClearAndEnterText(_loginField, username);
            Log.Debug("Filling login form with username: {Username}", username);
            _actions.ClearAndEnterText(_passwordField, password);
            Log.Debug("Filling login form with password for user: {Username}", username);
            _actions.Click(_loginButton);
        }

        public void ClickLoginButton()
        {
            _actions.Click(_loginButton);
        }

        public bool AreLoginFieldsVisible()
        {
            try
            {
                _actions.IsElementDisplayed(_loginField);
                _actions.IsElementDisplayed(_passwordField);
                return true;
            }
            catch
            {
                return false;
            }
        }


        public bool IsLoginSuccessful()
        {
            try
            {
                _actions.WaitForUrlToContain(UrlPart);
                return true;
            }
            catch
            {
                return false;
            }
        }        

    }
}
