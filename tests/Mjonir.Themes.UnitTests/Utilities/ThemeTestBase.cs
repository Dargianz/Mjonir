using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mjonir.Markup.Xaml.XamlIl.Runtime;
using Mjonir.Platform;
using Mjonir.Styling;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Themes.UnitTests.Utilities;

public abstract class ThemeTestBase(Type typeEntryPoint) : IDisposable
{
    private readonly HeadlessUnitTestApplication.Scope _headlessScope = HeadlessUnitTestApplication.Start();

    static ThemeTestBase()
    {
        StandardAssetLoader.RegisterResUriParsers();
    }

    protected Assembly TestAssembly { get; } = typeEntryPoint.Assembly;
    protected Type EntryPointClass { get; } = typeEntryPoint;

    protected IEnumerable<MethodInfo> FindXamlPopulateMethods() =>
        TestAssembly.GetType("CompiledMjonirXaml.!MjonirResources", throwOnError: true)!
            .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            .Where(m => m.Name.StartsWith("Populate:"));

    protected IEnumerable<MethodInfo> FindXamlBuildMethods() =>
        TestAssembly.GetType("CompiledMjonirXaml.!MjonirResources", throwOnError: true)!
            .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            .Where(m => m.Name.StartsWith("Build:"));

    protected MethodInfo FindXamlLoader()
    {
        var loaderType = TestAssembly.GetType("CompiledMjonirXaml.!XamlLoader", throwOnError: true)!;
        var tryLoadMethod = loaderType.GetMethod("TryLoad", BindingFlags.Public | BindingFlags.Static, [typeof(IServiceProvider), typeof(string)]);
        Assert.NotNull(tryLoadMethod);
        return tryLoadMethod;
    }

    protected Styles CreateAttachedTheme(IStyleHost? host = null)
    {
        host ??= Application.Current ?? throw new InvalidOperationException("Application.Current should not be null.");
        var sp = XamlIlRuntimeHelpers.CreateRootServiceProviderV2();
        var theme = CallCtor(sp);
        host.Styles.Add(theme);
        return theme;
    }

    protected Styles CallCtor(IServiceProvider? sp = null)
    {
        var theme = Activator.CreateInstance(EntryPointClass, sp);
        return Assert.IsAssignableFrom<Styles>(theme);
    }

    protected object? CallTryLoad(string relativePath, IServiceProvider? sp = null)
    {
        var fullPath = $"avares://{TestAssembly.GetName().Name}/{relativePath}";
        Assert.True(Uri.TryCreate(fullPath, UriKind.Absolute, out _), "Invalid TryLoad URL");
        return FindXamlLoader().Invoke(null, [sp, fullPath]);
    }

    public void Dispose() => _headlessScope.Dispose();
}
