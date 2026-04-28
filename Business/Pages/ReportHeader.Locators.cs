using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Business.Pages
{
    public partial class ReportHeader
    {
        private readonly By _contactusButton = By.XPath("//div[@class='navigation__auth-button-group']/a[.='Contact us']");
    }
}
