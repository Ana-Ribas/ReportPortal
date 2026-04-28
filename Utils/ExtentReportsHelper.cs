using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Utils
{
    internal class ExtentReportsHelper
    {
        private static ExtentReports _extent;
        private static ExtentTest _test;
        public static void InitializeReport(string reportPath)
        {
            var htmlReporter = new ExtentSparkReporter(reportPath);
            _extent = new ExtentReports();
            _extent.AttachReporter(htmlReporter);
        }
        public static ExtentTest CreateTest(string testName)
        {
            _test = _extent.CreateTest(testName);
            return _test;
        }
        public static void Log(Status status, string details)
        {
            _test.Log(status, details);
        }
        public static void FinalizeReport()
        {
            _extent.Flush();
        }
    }
}
