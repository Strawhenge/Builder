using System;
using Strawhenge.Common.Logging;
using Xunit.Abstractions;

namespace Strawhenge.Builder.Tests
{
    class TestOutputLogger : ILogger
    {
        readonly ITestOutputHelper _testOutput;

        public TestOutputLogger(ITestOutputHelper testOutput)
        {
            _testOutput = testOutput;
        }

        public void LogError(string message) => _testOutput.WriteLine($"[Error] {message}");

        public void LogException(Exception exception) => _testOutput.WriteLine(exception.ToString());

        public bool IsEnabled(LogLevel level) => true;

        public void LogInformation(string message) => _testOutput.WriteLine(message);

        public void LogWarning(string message) => _testOutput.WriteLine($"[Warning] {message}");
    }
}