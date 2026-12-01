using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace Tarea4SeleniumTests
{
    public class BaseTest
    {
        protected IWebDriver Driver { get; private set; } = null!;
        protected WebDriverWait Wait { get; private set; } = null!;
        protected string BaseUrl => "http://localhost:8080";
        private string? _lastScreenshotFileName;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            ReportHelper.Reset();
        }

        [SetUp]
        public void SetUp()
        {
            _lastScreenshotFileName = null;

            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-search-engine-choice-screen");

            Driver = new ChromeDriver(options);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        }

        protected void GuardarEvidencia(string nombreBase)
        {
            try
            {
                if (Driver is ITakesScreenshot screenshotDriver)
                {
                    string cleanName = string.Concat(nombreBase.Split(Path.GetInvalidFileNameChars()));
                    string fileName = $"{cleanName}_{DateTime.Now:HHmmssfff}.png";
                    string fullPath = Path.Combine(ReportHelper.ScreenshotsFolder, fileName);

                    var screenshot = screenshotDriver.GetScreenshot();
                    screenshot.SaveAsFile(fullPath);
                    _lastScreenshotFileName = fileName;
                }
            }
            catch (Exception ex)
            {
                TestContext.WriteLine($"No se pudo guardar captura '{nombreBase}': {ex.Message}");
            }
        }

        [TearDown]
        public void TearDown()
        {
            string testName = TestContext.CurrentContext.Test.Name;
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            string message = TestContext.CurrentContext.Result.Message ?? "";

            bool passed = outcome == TestStatus.Passed;
            if (!passed && string.IsNullOrEmpty(_lastScreenshotFileName))
            {
                GuardarEvidencia($"{testName}_FAIL");
            }

            ReportHelper.AddRecord(new TestExecutionRecord
            {
                TestName = testName,
                Status = passed ? "PASS" : "FAIL",
                Details = passed ? "Ejecución completada según criterio esperado." : message.Trim(),
                ScreenshotFileName = _lastScreenshotFileName ?? "",
                Timestamp = DateTime.Now
            });

            if (Driver != null)
            {
                Driver.Quit();
                Driver.Dispose();
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            ReportHelper.GenerateHtmlReport();
        }
    }
}