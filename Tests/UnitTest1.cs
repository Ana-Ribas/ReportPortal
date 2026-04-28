using AventStack.ExtentReports;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Portal.Business.Models;
using Portal.Business.Pages;
using Portal.Business.Pages.UIBuilder;
using Portal.Core.WebDriverProvider;
using Portal.Utils;
using Serilog;


namespace Portal.Tests
{
    public class Tests
    {
        IWebDriver driver;
        WebDriverWait wait;
        HomePageReportPortal page;
        ReportContactUs contactus;
        CookieBanner cookieBanner;
        ReportDemoLogin demologin;
        DemoSideBar demoSideBar;
        DashboardPage dashboardPage;

        private static ContactUsForm[] testData = LoadTestData();
        private static LoginForm[] loginData = LoadLoginData();

        private IConfiguration _config;
        private ExtentTest _test;

        private static ContactUsForm[] LoadTestData()
        {
            string json = File.ReadAllText("ContactUsData.json");
            return JsonConvert.DeserializeObject<ContactUsForm[]>(json);
        }

        private static LoginForm[] LoadLoginData()
        {
            string json = File.ReadAllText("LoginData.json");
            return JsonConvert.DeserializeObject<LoginForm[]>(json);
        }

        [OneTimeSetUp]
        public void InitializeReport()
        {
            // configure Serilog for console + rolling file
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs/tests-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
                .CreateLogger();

            Log.Information("Initializing reports and logger");

            ExtentReportsHelper.InitializeReport("ExtentReportsTestResults.html");
        }

        [SetUp]
        public void Setup()
        {
            DotNetEnv.Env.Load();
            var env = Environment.GetEnvironmentVariable("TEST_ENVIRONMENT") ?? "Staging";
            if (env != "Production" && env != "Staging")
                env = "Staging";

            _config = EnvironmentConfiguration.GetEnvConfiguration(env);

            var baseUrl = _config["TestSettings:BaseUrl"];
            var browser = _config["TestSettings:Browser"];
            var timeout = _config["TestSettings:Timeout"];
            var environment = _config["TestSettings:Environment"];

            Log.Information("BaseUrl: {BaseUrl}", baseUrl);
            Log.Information("Browser: {Browser}", browser);
            Log.Information("Timeout: {Timeout}", timeout);
            Log.Information("Environment: {Environment}", environment);

            driver = WebDriverFactory.CreateDriver(browser);
            driver.Manage().Window.Maximize();

            page = new HomePageReportPortal(driver);
            contactus = new ReportContactUs(driver);
            cookieBanner = new CookieBanner(driver);
            demologin = new ReportDemoLogin(driver);
            demoSideBar = new DemoSideBar(driver);
            dashboardPage = new DashboardPage(driver);  

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(2));


            driver.Navigate().GoToUrl(baseUrl);
            
            _test = ExtentReportsHelper.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        [Test]

        public void ValidateContactUsForm([ValueSource(nameof(testData))] ContactUsForm data)
        {
            page.GoToContactusPage();
            cookieBanner.AcceptCookies();

            try
            {
                var contactUsForm = new ContactUsBuilder(driver)
                    .FirstName(data.FirstName)
                    .LastName(data.LastName)
                    .Email(data.Email)
                    .CompanyName(data.CompanyName)
                    .Build();

                contactus.FillContactUsForm(contactUsForm);
                contactus.SubmitContactUsForm();

                Assert.That(contactus.IsThankYouMessageDisplayed(), "'Thank you' message should be displayed");
                Log.Information("ContactUs form submitted for {Email}", data?.Email);
                ExtentReportsHelper.Log(Status.Pass, "ValidateContactUsForm test passed!");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error filling contact us form for {Email}", data?.Email);
                ExtentReportsHelper.Log(Status.Fail, $"Test failed: {ex.Message}");
                Assert.Fail("Test failed due to an exception.");
            }
        }


        [Test]
        public void ValidateDemoLogin([ValueSource(nameof(loginData))] LoginForm data)
        {
            try
            {
                page.GoToDemoPage();                
                demologin.ValidateCurrentPage();
                Assert.That(demologin.AreLoginFieldsVisible(), "Login form fields should be visible");

                demologin.FillLoginForm(data.Login, data.Password);
                Assert.That(demologin.IsLoginSuccessful(), "Login should be successful");

                Log.Information("Demo login test passed for user {Login}", data?.Login);
                ExtentReportsHelper.Log(Status.Pass, "ValidateDemoLogin test passed!");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error filling demo login form for {Login}", data?.Login);
                ExtentReportsHelper.Log(Status.Fail, $"Test failed: {ex.Message}");
                Assert.Fail("Test failed due to an exception.");
            }
        }

        [Test]
        public void ValidateSideBarNavigation()
        {
            try
            {               
                page.GoToDemoPage();
                demologin.ValidateCurrentPage();
                demologin.ClickLoginButton();
                demoSideBar.ClickOnDashboardButton();
                

                Assert.That(demoSideBar.IsDashboardPageDisplayed(), "Dashboard page should be displayed after clicking the button");
                Log.Information("Sidebar navigation test passed");
                ExtentReportsHelper.Log(Status.Pass, "ValidateSidebarNavigation test passed!");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error during sidebar navigation test");
                ExtentReportsHelper.Log(Status.Fail, $"Test failed: {ex.Message}");
                Assert.Fail("Test failed due to an exception.");
            }
        }

        [Test]

        public void ValidateDashboardCreation() 
        {
                try
                {
                    page.GoToDemoPage();
                    demologin.ValidateCurrentPage();
                    demologin.ClickLoginButton();
                   
                    demoSideBar.ClickOnDashboardButton();                   
                    
                    Assert.That(demoSideBar.IsDashboardPageDisplayed(), "Dashboard page should be displayed after clicking the button");
                    Log.Information("Side bar navigation test passed");

                    dashboardPage.ValidateCTAAddDashboardButton();
                    dashboardPage.FillAndSaveDashboardForm();
                    
    
                    Assert.That(dashboardPage.IsDashboardCreated(), "New dashboard should be created and visible in the list");
    
                    Log.Information("Dashboard creation test passed");
                    ExtentReportsHelper.Log(Status.Pass, "ValidateDashboardCreation test passed!");
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error during dashboard creation test");
                    ExtentReportsHelper.Log(Status.Fail, $"Test failed: {ex.Message}");
                    Assert.Fail("Test failed due to an exception.");
            }
        }

        [TearDown]

        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }

            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            if (outcome == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                ExtentReportsHelper.Log(Status.Fail, "Test failed.");
                Log.Warning("Test {TestName} failed", TestContext.CurrentContext.Test.Name);
            }
            else
            {
                ExtentReportsHelper.Log(Status.Pass, "Test passed.");
                Log.Information("Test {TestName} passed", TestContext.CurrentContext.Test.Name);
            }

        }

        [OneTimeTearDown]
        public void FinalizeReport()
        {
            
            ExtentReportsHelper.FinalizeReport();

            // Ensure Serilog flushes any buffered events to sinks
            try
            {
                Log.CloseAndFlush();
            }
            catch
            {
                // swallow logging flush errors to avoid affecting test teardown
            }
        }
    }
}