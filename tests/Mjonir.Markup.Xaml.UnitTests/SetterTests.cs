using Mjonir.Controls;
using Mjonir.Styling;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests;

public class SetterTests : XamlTestBase
{
    [Fact]
    public void SetterTargetType_Should_Understand_xType_Extensions()
    {
        using (UnitTestApplication.Start(TestServices.StyledWindow))
        {
            var xaml = @"
<Animation xmlns='https://github.com/Dargianz/Mjonir' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' x:SetterTargetType='{x:Type ContentControl}'>
    <KeyFrame>
        <Setter Property='Content' Value='{Binding}'/>
    </KeyFrame>
    <KeyFrame>
        <Setter Property='Content' Value='{Binding}'/>
    </KeyFrame> 
</Animation>";
            var animation = (Animation.Animation)MjonirRuntimeXamlLoader.Load(xaml);
            var setter = (Setter)animation.Children[0].Setters[0];

            Assert.NotNull(setter.Property);
            Assert.Equal(typeof(ContentControl), setter.Property.OwnerType);
        }
    }

    [Fact]
    public void SetterTargetType_Should_Understand_Type_From_Xmlns()
    {
        using (UnitTestApplication.Start(TestServices.StyledWindow))
        {
            var xaml = @"
<av:Animation xmlns:av='https://github.com/Dargianz/Mjonir' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' x:SetterTargetType='av:ContentControl'>
    <av:KeyFrame>
        <av:Setter Property='Content' Value='{av:Binding}'/>
    </av:KeyFrame>
    <av:KeyFrame>
        <av:Setter Property='Content' Value='{av:Binding}'/>
    </av:KeyFrame> 
</av:Animation>";
            var animation = (Animation.Animation)MjonirRuntimeXamlLoader.Load(xaml);
            var setter = (Setter)animation.Children[0].Setters[0];

            Assert.NotNull(setter.Property);
            Assert.Equal(typeof(ContentControl), setter.Property.OwnerType);
        }
    }
}
