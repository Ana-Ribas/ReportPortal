using OpenQA.Selenium;


namespace Portal.Business.Pages
{
    public partial class DemoSideBar
    {
        private readonly By _DashboardButton = By.XPath("//a[@href='#default_personal/dashboard']");
        private readonly By _FiltersButton =  By.XPath("//a[@href='#default_personal/filters']");       
        
    }
}
