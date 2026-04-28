using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Business.Pages
{
    public partial class DashboardPage
    {
        private readonly By _addDashboardButton = By.XPath("//div[contains(@class,'addDashboardButton__add-dashboard-btn')]//button");        
        private readonly By _dashboardNameField = By.XPath("//input[@placeholder='Enter dashboard name']");
        private readonly By _dashboardDescriptionField = By.XPath("//textarea[@placeholder='Enter dashboard description']");
        private readonly By _createDashboardButton = By.XPath("(//div[contains(@class,'modalFooter__button-container')]/button[contains(@class,'bigButton__big-button')])[last()]");        
        private readonly By _dashboardPageHeader = By.XPath($"//ul[contains(@class,'pageBreadcrumbs__page-breadcrumbs')]//span[@title='{_dashboardName}']");
        



    }
}



