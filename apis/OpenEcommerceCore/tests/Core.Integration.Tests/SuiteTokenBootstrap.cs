using System;
using System.Runtime.CompilerServices;

namespace Core.Integration.Tests;

internal static class SuiteTokenBootstrap
{
    [ModuleInitializer]
    internal static void EnableSuiteToken()
    {
        Environment.SetEnvironmentVariable("OPEN_ECOMMERCE_TEST_TOKEN", "true");
    }
}
