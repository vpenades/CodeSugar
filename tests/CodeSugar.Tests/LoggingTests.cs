using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeSugar
{
    internal class LoggingTests
    {
        [Explicit]
        [Test]
        public void RegisterLoggerToAppDomain()
        {
            System.AppDomain.CurrentDomain.RedirectCrashLoggingToConsole();

            
        }

        [Test]
        public async Task TestSharedlogger()
        {
            var logger1 = typeof(LoggingTests).GetSharedLogger();
            await Assert.That(logger1.GetType().Name).StartsWith("_NullProgressSink");

            System.AppDomain.CurrentDomain.SetLog4netSharedLogger();

            var logger2 = typeof(LoggingTests).GetSharedLogger();
            await Assert.That(logger2.GetType().Name).IsEqualTo("_Log4NetToProgressAdapter");            

            logger2.LogInformation("hello world");
        }

        [Explicit]
        [Test]
        public async Task TestLogToFile()
        {
            var path = System.IO.Path.Combine(AppContext.BaseDirectory, "CrashLog1.txt");

            using (var logContext = System.AppDomain.CurrentDomain.RedirectConsoleOutputToFile(path))
            {
                var log = typeof(LoggingTests).GetProgressToConsoleLogger();
                log.LogInformation("Hello world!");
            }

            var finfo = new System.IO.FileInfo(path);

            await Assert.That(finfo.Exists).IsTrue();

            var text = finfo.GetStreamFunction().ReadAllText();

            await Assert.That(text.Contains("Hello world!")).IsTrue();
        }
    }
}