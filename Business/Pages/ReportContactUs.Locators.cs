using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Business.Pages
{
    public partial class ReportContactUs
    {
        private readonly By _firstNameField = By.XPath("//input[@name='first_name']");
        private readonly By _lastNameField = By.XPath("//input[@name='last_name']");
        private readonly By _emailField = By.XPath("//input[@name='email']");
        private readonly By _companyField = By.XPath("//input[@name='company']");
        private readonly By _susbcribeBox = By.XPath("//form[@class='contact-us-form']/label[1]/div[@class='custom-checkbox__checkmark']");
        private readonly By _privacyPolicyBox = By.XPath("//label[2]/div[@class='custom-checkbox__checkmark']");
        private readonly By _sendRequestButton = By.XPath("//button[@class='btn btn--primary btn--large']");
        private readonly By _thankYouMessage = By.XPath("//strong[@class='contact-us-form__title how-did-you-hear__title']");

    }
}
