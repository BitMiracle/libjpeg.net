using System;
using System.IO;

using NUnit.Framework;

namespace UnitTests
{
    [SetUpFixture]
    public class CommonSetup
    {
        [OneTimeSetUp]
        public void RunBeforeAnyTests()
        {
            var dir = Path.GetDirectoryName(typeof(CommonSetup).Assembly.Location);
            Environment.CurrentDirectory = dir;
        }
    }
}
