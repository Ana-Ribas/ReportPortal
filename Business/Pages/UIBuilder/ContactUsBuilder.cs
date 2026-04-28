using OpenQA.Selenium;
using Portal.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Business.Pages.UIBuilder
{
    public class ContactUsBuilder
    {
        private readonly ContactUsForm _contactus = new ContactUsForm();
        private IWebDriver driver;

        public ContactUsBuilder(IWebDriver driver)
        {
            this.driver = driver;
        }

        public ContactUsBuilder FirstName (string firstName)
            {
            _contactus.FirstName = firstName;
            return this;
        }

        public ContactUsBuilder LastName(string lastName)
        {
            _contactus.LastName = lastName;
            return this;
        }

        public ContactUsBuilder Email(string email)
        {
            _contactus.Email = email;
            return this;
        }

        public ContactUsBuilder CompanyName(string companyName)
        {
            _contactus.CompanyName = companyName;
            return this;
        }

        public ContactUsForm Build()
        { 
            return _contactus;

        }
    }
}
