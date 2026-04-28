using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Business.Pages
{
    public partial class ReportDemoLogin
    {
        private readonly By _loginField = By.XPath("//input[@name='login']");
        private readonly By _passwordField = By.XPath("//input[@name='password']");       
        private readonly By _loginButton = By.XPath("//button[@class='bigButton__big-button--BmG4Q bigButton__rounded-corners--c_Xiz bigButton__color-organish--gj0Mz']");
    }
}
