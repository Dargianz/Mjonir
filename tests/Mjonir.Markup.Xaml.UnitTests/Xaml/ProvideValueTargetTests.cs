using System;
using System.Collections.Generic;
using System.Linq;
using Mjonir.Controls;
using Mjonir.Controls.Documents;
using Mjonir.Data;
using Mjonir.Markup.Xaml.MarkupExtensions;
using Mjonir.Markup.Xaml.XamlIl.Runtime;
using Mjonir.Media;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml;

public class ProvideValueTargetTests : XamlTestBase
{
    [Fact]
    public void ProvideValueTarget_Has_Correct_Targets_Set()
    {
        using var _ = UnitTestApplication.Start(TestServices.StyledWindow);

        var capturedTargets = new CapturedTargets();
        MjonirLocator.CurrentMutable.BindToSelf(capturedTargets);

        MjonirRuntimeXamlLoader.Load(@"
<Window xmlns='https://github.com/Dargianz/Mjonir'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests.Xaml;assembly=Mjonir.Markup.Xaml.UnitTests'
        Foreground='{local:CapturingTargetsMarkup}'
        x:CompileBindings='True'>

  <TextBlock Tag='{Binding Source={local:CapturingTargetsMarkup}}'
             Background='{local:CapturingTargetsMarkup}' />

</Window>");

        Assert.Collection(capturedTargets.Targets,
            item =>
            {
                Assert.IsType<Window>(item.TargetObject);
                Assert.Equal(TextElement.ForegroundProperty, item.TargetProperty);
            },
            item =>
            {
                Assert.IsAssignableFrom<CompiledBindingExtension>(item.TargetObject);
                var prop = Assert.IsType<FunctionPointerPropertyInfo>(item.TargetProperty);
                Assert.Equal(nameof(Binding.Source), prop.Name);
            },
            item =>
            {
                Assert.IsType<TextBlock>(item.TargetObject);
                Assert.Equal(TextBlock.BackgroundProperty, item.TargetProperty);
            });
    }
}

public class CapturedTargets
{
    public List<(object TargetObject, object TargetProperty)> Targets { get; } = [];
}

public class CapturingTargetsMarkupExtension
{
    public object ProvideValue(IServiceProvider serviceProvider)
    {
        var parentsProvider = serviceProvider.GetRequiredService<IProvideValueTarget>();
        var capturedTargets = MjonirLocator.Current.GetRequiredService<CapturedTargets>();
        capturedTargets.Targets.Add((parentsProvider.TargetObject, parentsProvider.TargetProperty));
        return Brushes.DarkViolet;
    }
}
