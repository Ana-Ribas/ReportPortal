using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace Portal.Core.WebDriverProvider
{
    public static class WebDriverFactory
    {
        public static IWebDriver CreateDriver(string browser)
        {
            var driver = new DriverManager();
            switch (browser)
            {
                case "Chrome":
                    driver.SetUpDriver(new ChromeConfig());
                    return new ChromeDriver();
                case "Firefox":
                    driver.SetUpDriver(new FirefoxConfig());
                    return new FirefoxDriver();
                case "Edge":
                    driver.SetUpDriver(new EdgeConfig());
                    return new EdgeDriver();
                default:
                    throw new ArgumentException($"Unsupported browser: {browser}");
            }
        }
    }
}
