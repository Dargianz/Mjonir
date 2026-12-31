using System.Linq;
using Mjonir.Controls.Templates;
using Mjonir.Data;
using Mjonir.Markup.Xaml.Templates;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class TreeDataTemplateTests : XamlTestBase
    {
        [Fact]
        public void Binding_Should_Be_Assigned_To_ItemsSource_Instead_Of_Bound()
        {
            using (UnitTestApplication.Start(TestServices.MockPlatformWrapper))
            {
                var xaml = "<DataTemplates xmlns='https://github.com/Dargianz/Mjonir'><TreeDataTemplate DataType='Control' ItemsSource='{Binding}'/></DataTemplates>";
                var templates = (DataTemplates)MjonirRuntimeXamlLoader.Load(xaml);
                var template = (TreeDataTemplate)(templates.First());

                Assert.IsType<ReflectionBinding>(template.ItemsSource);
            }                
        }
        
        [Fact]
        public void XDataType_Should_Be_Assigned_To_Clr_Property()
        {
            using (UnitTestApplication.Start(TestServices.MockPlatformWrapper))
            {
                var xaml = @"
<DataTemplates xmlns='https://github.com/Dargianz/Mjonir'
               xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <TreeDataTemplate x:DataType='x:String' />
</DataTemplates>";
                var templates = (DataTemplates)MjonirRuntimeXamlLoader.Load(xaml);
                var template = (TreeDataTemplate)(templates.First());

                Assert.Equal(typeof(string), template.DataType);
            }                
        }
    }
}
