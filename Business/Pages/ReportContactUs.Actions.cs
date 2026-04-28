using OpenQA.Selenium;
using Portal.Business.Models;
using Portal.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Business.Pages
{
    public partial class ReportContactUs
    {
        
        private readonly IWebDriver _driver;
        private readonly CommonActions _actions;

        public ReportContactUs(IWebDriver driver)
        {
            _driver = driver;
            _actions = new CommonActions(driver);
        }

        public void FillContactUsForm(ContactUsForm contactus)
        {
            // Fill in the contact us form fields using the driver
            _actions.EnterText(_firstNameField,contactus.FirstName);
            _actions.EnterText(_lastNameField, contactus.LastName); 
            _actions.EnterText(_emailField, contactus.Email);
            _actions.EnterText(_companyField, contactus.CompanyName);
            _actions.Click(_susbcribeBox);
            _actions.Click(_privacyPolicyBox);
        }

        public void SubmitContactUsForm()
        {
            _actions.Click(_sendRequestButton);
        }

        public bool IsThankYouMessageDisplayed()
        {
            try
            {
                _actions.WaitForElementToBeVisible(_thankYouMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
