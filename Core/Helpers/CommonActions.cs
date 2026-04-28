using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Serilog;


namespace Portal.Core.Helpers
{
    public class CommonActions
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public CommonActions(IWebDriver driver, int timeoutSeconds = 10)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }
        public IWebElement FindElement(By locator)
        {
            
            return _wait.Until<IWebElement>(driver =>
            {
                try
                {
                    Log.Debug("Attempting to find element located by: {Locator}", locator);
                    var elementToBeDisplayed = driver.FindElement(locator);
                    Log.Debug("Element found, checking if displayed for locator: {Locator}", locator);
                    return elementToBeDisplayed.Displayed ? elementToBeDisplayed : null;
                }
                catch (StaleElementReferenceException)
                {
                    Log.Debug("StaleElementReferenceException caught while finding element located by: {Locator}", locator);
                    return null;
                }
                catch (NoSuchElementException)
                {
                    Log.Debug("NoSuchElementException caught while finding element located by: {Locator}", locator);
                    return null;
                }
            });
        }

        public void Click(By locator)
        {
            Log.Debug("Clicking element located by: {Locator}", locator);

            const int maxAttempts = 3;
            int attempts = 0;

            while (true)
            {
                try
                {
                    // Wait until element is clickable
                    var element = _wait.Until(driver =>
                    {
                        try
                        {
                            var el = driver.FindElement(locator);
                            return (el.Displayed && el.Enabled) ? el : null;
                        }
                        catch
                        {
                            return null;
                        }
                    });

                    try
                    {
                        element.Click();
                        return;
                    }
                    catch (ElementClickInterceptedException ex)
                    {
                        Log.Warning(ex, "ElementClickInterceptedException for locator: {Locator} - attempting recovery.", locator);

                        // Try scrolling into view and retry
                        try
                        {
                            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
                        }
                        catch { /* ignore JS errors */ }

                        Thread.Sleep(200);

                        // Re-find and attempt JS click as fallback
                        var refreshed = FindElement(locator);
                        try
                        {
                            refreshed.Click();
                            return;
                        }
                        catch (ElementClickInterceptedException)
                        {
                            try
                            {
                                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", refreshed);
                                return;
                            }
                            catch (Exception jsEx)
                            {
                                Log.Error(jsEx, "JS click failed for locator: {Locator}", locator);
                                throw;
                            }
                        }
                    }
                }
                catch (StaleElementReferenceException ex)
                {
                    attempts++;
                    Log.Warning(ex, "StaleElementReferenceException while clicking locator: {Locator}. Attempt {Attempt} of {Max}.", locator, attempts, maxAttempts);
                    if (attempts >= maxAttempts) throw;
                    Thread.Sleep(200);
                }
                catch (WebDriverTimeoutException ex)
                {
                    Log.Error(ex, "Timeout waiting for element to be clickable: {Locator}", locator);
                    throw;
                }
            }
        }

        public void ClearAndEnterText(By locator, string text)
        {
            Log.Debug("Clearing and entering text '{Text}' into element located by: {Locator}", text, locator);
            FindElement(locator).Click();
            Log.Debug("Element clicked, now performing Ctrl+A and Delete to clear existing text.");

            Actions actions = new Actions(_driver);
            actions.KeyDown(Keys.Control)
                   .SendKeys("a")
                   .KeyUp(Keys.Control)
                   .SendKeys(Keys.Delete)
                   .Perform();

            // Optional fallback if needed
            try
            {
                FindElement(locator).Clear();
            }
            catch { /* ignore if unsupported */ }
           
            FindElement(locator).SendKeys(text);
            
        }

        public void EnterText(By locator, string text)
        {
            FindElement(locator).SendKeys(text);
        }

        public void WaitForElementToBeVisible(By locator)
        {
            
            Log.Debug("Waiting for element located by: {Locator} to be visible.", locator);
            _ = _wait.Until(driver =>
            {
                try
                {
                    Log.Debug("Checking visibility of element located by: {Locator}", locator);
                    var element = FindElement(locator);
                    FindElement(locator);
                    Log.Debug("Element found, displayed status: {IsDisplayed} for locator: {Locator}", element.Displayed, locator);
                    return element.Displayed;
                }
                catch (StaleElementReferenceException)
                {
                    Log.Debug("StaleElementReferenceException caught while waiting for element located by: {Locator} to be visible.", locator);
                    return false;
                }
                catch (NoSuchElementException)
                {
                    Log.Debug("NoSuchElementException caught while waiting for element located by: {Locator} to be visible.", locator);
                    return false;
                }

            });
        }

        public bool IsElementDisplayed(By locator)
        {
            Log.Debug("Checking if element located by: {Locator} is displayed.", locator);
            try
            {
                var element = _driver.FindElement(locator);
                bool isDisplayed = element.Displayed;
                Log.Debug("Element is displayed: {IsDisplayed} for locator: {Locator}", isDisplayed, locator);
                return isDisplayed;
            }
            catch (NoSuchElementException)
            {
                Log.Debug("Element not found located by: {Locator}", locator);
                return false;
            }
            catch (StaleElementReferenceException)
            {
                Log.Debug("StaleElementReferenceException caught for element located by: {Locator}", locator);
                return false;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception checking element visibility for locator: {Locator}", locator);
                return false;
            }
        }

        public void WaitForUrlToContain(string urlPart)
        {
            Log.Debug("Waiting for URL to contain: {UrlPart}", urlPart);
            _wait.Until(driver =>
            {
                string currentUrl = driver.Url;
                Log.Debug("Current URL: {CurrentUrl}", currentUrl);
                return currentUrl.Contains(urlPart);
            });
            Log.Debug("URL successfully contains: {UrlPart}", urlPart);
        }



    }
}
