using System;
using System.Reflection;
using Mjonir.Themes.Fluent;
using Mjonir.Themes.Fluent2;
using Mjonir.Themes.Simple;
using Mjonir.Themes.UnitTests.Utilities;
using Xunit;

namespace Mjonir.Themes.UnitTests;

[Trait("Category", "FluentTheme")]
public class FluentThemeClassTests() : ThemeClassTests(typeof(FluentTheme));
[Trait("Category", "Fluent2Theme")]
public class Fluent2ThemeClassTests() : ThemeClassTests(typeof(Fluent2Theme), "axaml");
[Trait("Category", "SimpleTheme")]
public class SimpleThemeClassTests() : ThemeClassTests(typeof(SimpleTheme));

public abstract class ThemeClassTests(Type typeEntryPoint, string extension = "xaml") : ThemeTestBase(typeEntryPoint)
{
    [Fact]
    public void Should_Have_ServiceProvider_Ctor()
    {
        var ctor = EntryPointClass.GetConstructor(
            BindingFlags.Public | BindingFlags.Instance, [typeof(IServiceProvider)]);
        Assert.NotNull(ctor);
    }

    [Fact]
    public void Should_Be_Reachable_With_Ctor()
    {
        var theme = CallCtor();
        Assert.NotNull(theme);
        Assert.IsType(EntryPointClass, theme);
    }

    [Fact]
    public void Should_Be_Reachable_With_Avares_Loader()
    {
        var theme = CallTryLoad($"{EntryPointClass.Name}.{extension}");
        Assert.NotNull(theme);
        Assert.IsType(EntryPointClass, theme);
    }
}
