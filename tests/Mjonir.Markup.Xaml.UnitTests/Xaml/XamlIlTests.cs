using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Mjonir.Controls;
using Mjonir.Data.Converters;
using Mjonir.Markup.Xaml.XamlIl.Runtime;
using Mjonir.Markup.Xaml.UnitTests.Xaml;
using Mjonir.Media;
using Mjonir.Threading;
using Mjonir.UnitTests;
using Mjonir.VisualTree;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests
{
    public class XamlIlTests : XamlTestBase
    {
        [Fact]
        public void Transitions_Should_Be_Properly_Parsed()
        {
            var parsed = (Grid)MjonirRuntimeXamlLoader.Parse(@"
<Grid xmlns='https://github.com/Dargianz/Mjonir' >
  <Grid.Transitions>
    <Transitions>
      <DoubleTransition Property='Opacity'
        Easing='CircularEaseIn'
        Duration='0:0:0.5' />
    </Transitions>
  </Grid.Transitions>
</Grid>");
            Assert.NotNull(parsed.Transitions);
            Assert.Equal(1, parsed.Transitions.Count);
            Assert.Equal(Visual.OpacityProperty, parsed.Transitions[0].Property);
        }

        [Fact]
        public void Parser_Should_Override_Precompiled_Xaml()
        {
            var precompiled = new XamlIlClassWithPrecompiledXaml();
            Assert.Equal(Brushes.Red, precompiled.Background);
            Assert.Equal(1, precompiled.Opacity);
            var loaded = (XamlIlClassWithPrecompiledXaml)MjonirRuntimeXamlLoader.Parse(@"
<UserControl xmlns='https://github.com/Dargianz/Mjonir'
             xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
             x:Class='Mjonir.Markup.Xaml.UnitTests.XamlIlClassWithPrecompiledXaml'
             Opacity='0'>
    
</UserControl>");
            Assert.Equal(loaded.Opacity, 0);
            Assert.Null(loaded.Background);
            
        }

        [Fact]
        public void RelativeSource_TemplatedParent_Works()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {
                MjonirRuntimeXamlLoader.Load(@"
<Application
  xmlns='https://github.com/Dargianz/Mjonir'
  xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
>
<Application.Styles>
    <Style Selector='Button'>
      <Setter Property='Template'>
        <ControlTemplate>
          <Grid><Grid><Grid>
            <Canvas>
              <Canvas.Background>
                <SolidColorBrush>
                  <SolidColorBrush.Color>
                    <MultiBinding>
                      <MultiBinding.Converter>
                          <local:XamlIlBugTestsBrushToColorConverter/>
                      </MultiBinding.Converter>
                      <Binding Path='Background' RelativeSource='{RelativeSource TemplatedParent}'/>
                      <Binding Path='Background' RelativeSource='{RelativeSource TemplatedParent}'/>
                      <Binding Path='Background' RelativeSource='{RelativeSource TemplatedParent}'/>
                    </MultiBinding>
                  </SolidColorBrush.Color>
                </SolidColorBrush>
              </Canvas.Background>
            </Canvas>
          </Grid></Grid></Grid>
        </ControlTemplate>
      </Setter>
    </Style>
  </Application.Styles>
</Application>",
                    null, Application.Current); 
                var parsed = (Window)MjonirRuntimeXamlLoader.Parse(@"
<Window
  xmlns='https://github.com/Dargianz/Mjonir'
  xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
>
  
  <Button Background='Red' />

</Window>
");
                var btn = (Button)parsed.Content!;
                btn.ApplyTemplate();
                var canvas = (Canvas)btn.GetVisualChildren().First()
                    .VisualChildren.First()
                    .VisualChildren.First()
                    .VisualChildren.First();
                Assert.Equal(Brushes.Red.Color, ((ISolidColorBrush)canvas.Background!).Color);
            }
        }

        [Fact]
        public void Event_Handlers_Should_Work_For_Templates()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {
                var w =new XamlIlBugTestsEventHandlerCodeBehind();
                w.ApplyTemplate();
                w.Show();

                Dispatcher.UIThread.RunJobs(null, TestContext.Current.CancellationToken);

                var itemsPresenter = ((ItemsControl)w.Content!).GetVisualChildren().FirstOrDefault();
                Assert.NotNull(itemsPresenter);

                var item = itemsPresenter
                    .GetVisualChildren().First()
                    .GetVisualChildren().First()
                    .GetVisualChildren().First();

                ((Control)item).DataContext = "test";
                Assert.Equal("test", w.SavedContext);
            }
        }
        
        [Fact]
        public void Custom_Properties_Should_Work_With_XClass()
        {
            var precompiled = new XamlIlClassWithCustomProperty();
            Assert.Equal("123", precompiled.Test);
            var loaded = (XamlIlClassWithCustomProperty)MjonirRuntimeXamlLoader.Parse(@"
<UserControl xmlns='https://github.com/Dargianz/Mjonir'
             xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
             x:Class='Mjonir.Markup.Xaml.UnitTests.XamlIlClassWithCustomProperty'
             Test='321'>

</UserControl>");
            Assert.Equal("321", loaded.Test);
            
        }

        [Fact]
        public void XClass_With_DllImport_Should_Be_Compiled()
        {
            var precompiled = new XamlIlClassWithDllImport();
            Assert.Equal(Brushes.Red, precompiled.Background);
        }

        [Fact]
        public void Attached_Properties_From_Static_Types_Should_Work_In_Style_Setters_Bug_2561()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {

                var parsed = (Window)MjonirRuntimeXamlLoader.Parse(@"
<Window
  xmlns='https://github.com/Dargianz/Mjonir'
  xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
>
  <Window.Styles>
    <Style Selector='TextBox'>
      <Setter Property='local:XamlIlBugTestsStaticClassWithAttachedProperty.TestInt' Value='100'/>
    </Style>
  </Window.Styles>
  <TextBox/>

</Window>
");
                var tb = (TextBox)parsed.Content!;
                parsed.Show();
                tb.ApplyTemplate();
                Assert.Equal(100, XamlIlBugTestsStaticClassWithAttachedProperty.GetTestInt(tb));
            }
        }

        [Fact]
        public void Provide_Value_Target_Should_Provide_Clr_Property_Info()
        {
            var parsed = MjonirRuntimeXamlLoader.Parse<XamlIlClassWithClrPropertyWithValue>(@"
<XamlIlClassWithClrPropertyWithValue 
    xmlns='clr-namespace:Mjonir.Markup.Xaml.UnitTests'
    Count='{XamlIlCheckClrPropertyInfo ExpectedPropertyName=Count}'
/>", typeof(XamlIlClassWithClrPropertyWithValue).Assembly);
            Assert.Equal(6, parsed.Count);
        }

        [Fact]
        public void DataContextType_Resolution()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {
                var parsed = MjonirRuntimeXamlLoader.Parse<UserControl>(@"
<UserControl 
    xmlns='https://github.com/Dargianz/Mjonir'
    xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' x:DataType='local:XamlIlBugTestsDataContext' />");
            }
        }

        [Fact]
        public void DataTemplates_Should_Resolve_Named_Controls_From_Parent_Scope()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {
                var parsed = (Window)MjonirRuntimeXamlLoader.Parse(@"
<Window
  xmlns='https://github.com/Dargianz/Mjonir'
  xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
>
  <StackPanel>
    <StackPanel.DataTemplates>
      <DataTemplate DataType='{x:Type x:String}'>
       <TextBlock Classes='target' Text='{Binding #txt.Text}'/>
      </DataTemplate>
    </StackPanel.DataTemplates>
    <TextBlock Text='Test' Name='txt'/>
    <ContentControl Content='tst'/>
  </StackPanel>
</Window>
");
                parsed.DataContext = new List<string>() {"Test"};
                parsed.Show();
                parsed.ApplyTemplate();
                var cc = (ContentControl)((StackPanel)parsed.Content!).Children.Last();
                cc.ApplyTemplate();
                var templated = cc.GetVisualDescendants().OfType<TextBlock>()
                    .First(x => x.Classes.Contains("target"));
                Assert.Equal("Test", templated.Text);
            }
        }

        [Fact]
        public void Should_Work_With_Base_Property()
        {
            var parsed = (ListBox)MjonirRuntimeXamlLoader.Load(@"
<ListBox
  xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
  xmlns='https://github.com/Dargianz/Mjonir'
  xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
>
    <ItemsControl.ItemTemplate>
      <DataTemplate>
        <ContentControl Content='{Binding}' />
      </DataTemplate>
    </ItemsControl.ItemTemplate>
</ListBox>");

            Assert.NotNull(parsed.ItemTemplate);
        }
        
        [Fact]
        public void Runtime_Loader_Should_Pass_Parents_From_ServiceProvider()
        {
            var sp = new TestServiceProvider
            {
                ParentsStack = new List<object>
                {
                    new UserControl { Resources = { ["Resource1"] = new SolidColorBrush(Colors.Blue) } }
                }
            };
            var document = new RuntimeXamlLoaderDocument(@"
<Button xmlns='https://github.com/Dargianz/Mjonir' Background='{StaticResource Resource1}' />")
            {
                ServiceProvider = sp
            };
            
            var parsed = (Button)MjonirRuntimeXamlLoader.Load(document);
            Assert.Equal(Colors.Blue, ((ISolidColorBrush)parsed.Background!).Color);
        }

        [Fact]
        public void Style_Parser_Throws_For_Duplicate_Setter()
        {
            using var _ = UnitTestApplication.Start(TestServices.StyledWindow);

            var xaml = @"
<Window xmlns='https://github.com/Dargianz/Mjonir'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests.Xaml;assembly=Mjonir.Markup.Xaml.UnitTests'>
    <Window.Styles>
        <Style Selector='TextBlock'>
            <Setter Property='Width' Value='100'/>
            <Setter Property='Height' Value='20'/>
            <Setter Property='Height' Value='30'/>
        </Style>
    </Window.Styles>
    <TextBlock/>
</Window>";
            var diagnostics = new List<RuntimeXamlDiagnostic>();
            // We still have a runtime check in the StyleInstance class, but in this test we only care about compile warnings.
            Assert.Throws<InvalidOperationException>(() => MjonirRuntimeXamlLoader.Load(new RuntimeXamlLoaderDocument(xaml), new RuntimeXamlLoaderConfiguration
            {
                LocalAssembly = typeof(XamlIlTests).Assembly,
                DiagnosticHandler = diagnostic =>
                {
                    diagnostics.Add(diagnostic);
                    return diagnostic.Severity;
                }
            }));
            var warning = Assert.Single(diagnostics);
            Assert.Equal(RuntimeXamlDiagnosticSeverity.Warning, warning.Severity);
            Assert.StartsWith("Duplicate setter encountered for property 'Height'", warning.Title);
        }

        [Fact]
        public void Control_Theme_Parser_Throws_For_Duplicate_Setter()
        {
            using var _ = UnitTestApplication.Start(TestServices.StyledWindow);

            var xaml = @"
<Window xmlns='https://github.com/Dargianz/Mjonir'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
        xmlns:u='using:Mjonir.Markup.Xaml.UnitTests.Xaml'>
    <Window.Resources>
        <ControlTheme x:Key='MyTheme' TargetType='u:TestTemplatedControl'>
            <Setter Property='Width' Value='100'/>
            <Setter Property='Height' Value='20'/>
            <Setter Property='Height' Value='30'/>
        </ControlTheme>
    </Window.Resources>

    <u:TestTemplatedControl Theme='{StaticResource MyTheme}'/>
</Window>";
            var diagnostics = new List<RuntimeXamlDiagnostic>();
            // We still have a runtime check in the StyleInstance class, but in this test we only care about compile warnings.
            Assert.Throws<InvalidOperationException>(() => MjonirRuntimeXamlLoader.Load(new RuntimeXamlLoaderDocument(xaml), new RuntimeXamlLoaderConfiguration
            {
                LocalAssembly = typeof(XamlIlTests).Assembly,
                DiagnosticHandler = diagnostic =>
                {
                    diagnostics.Add(diagnostic);
                    return diagnostic.Severity;
                }
            }));
            var warning = Assert.Single(diagnostics);
            Assert.Equal(RuntimeXamlDiagnosticSeverity.Warning, warning.Severity);
            Assert.StartsWith("Duplicate setter encountered for property 'Height'", warning.Title);
        }

        [Fact]
        public void Item_Container_Inside_Of_ItemTemplate_Should_Be_Warned()
        {
            using var _ = UnitTestApplication.Start(TestServices.StyledWindow);

            var xaml = new RuntimeXamlLoaderDocument(@"
<ListBox xmlns='https://github.com/Dargianz/Mjonir'
         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <ListBox.ItemTemplate>
        <DataTemplate>
            <ListBoxItem />
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>");
            var diagnostics = new List<RuntimeXamlDiagnostic>();
            // We still have a runtime check in the StyleInstance class, but in this test we only care about compile warnings.
            var listBox = (ListBox)MjonirRuntimeXamlLoader.Load(xaml, new RuntimeXamlLoaderConfiguration
            {
                DiagnosticHandler = diagnostic =>
                {
                    diagnostics.Add(diagnostic);
                    return diagnostic.Severity;
                }
            });
            // ItemTemplate should still work as before, creating whatever object user put inside
            Assert.IsType<ListBoxItem>(listBox.ItemTemplate!.Build(null));

            // But invalid usage should be warned:
            var warning = Assert.Single(diagnostics);
            Assert.Equal(RuntimeXamlDiagnosticSeverity.Warning, warning.Severity);
            Assert.Equal("AVLN2208", warning.Id);
        }

        [Fact]
        public void Item_Container_Inside_Of_DataTemplates_Should_Be_Warned()
        {
            using var _ = UnitTestApplication.Start(TestServices.StyledWindow);

            var xaml = new RuntimeXamlLoaderDocument(@"
<TabControl xmlns='https://github.com/Dargianz/Mjonir'
         xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <TabControl.DataTemplates>
        <DataTemplate x:DataType='x:Object'>
            <TabItem />
        </DataTemplate>
    </TabControl.DataTemplates>
</TabControl>");
            var diagnostics = new List<RuntimeXamlDiagnostic>();
            // We still have a runtime check in the StyleInstance class, but in this test we only care about compile warnings.
            var tabControl = (TabControl)MjonirRuntimeXamlLoader.Load(xaml, new RuntimeXamlLoaderConfiguration
            {
                DiagnosticHandler = diagnostic =>
                {
                    diagnostics.Add(diagnostic);
                    return diagnostic.Severity;
                }
            });
            // ItemTemplate should still work as before, creating whatever object user put inside
            Assert.IsType<TabItem>(tabControl.DataTemplates[0]!.Build(null));

            // But invalid usage should be warned:
            var warning = Assert.Single(diagnostics);
            Assert.Equal(RuntimeXamlDiagnosticSeverity.Warning, warning.Severity);
            Assert.Equal("AVLN2208", warning.Id);
        }
        
        [Fact]
        public void Type_Converters_Should_Work_When_Specified_With_Attributes_On_Mjonir_Properties()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {

                var parsed = (XamlIlClassWithTypeConverterOnMjonirProperty)
                    MjonirRuntimeXamlLoader.Parse(@"
<XamlIlClassWithTypeConverterOnMjonirProperty
    xmlns='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
    MyProp='a,b,c'/>",
                        typeof(XamlIlBugTestsEventHandlerCodeBehind).Assembly);
            
                Assert.Equal((IEnumerable<string>)["a", "b", "c"], parsed.MyProp.Select(x => x.Value));
            }
        }

        [Fact]
        public void Compiled_Binding_Should_Resolve_Named_Root_DataContext_In_ItemTemplate()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {
                var parsed = (ListBox)MjonirRuntimeXamlLoader.Parse(@"
<ListBox Name='ListBoxRoot' ItemsSource='{CompiledBinding Items}'
    xmlns='https://github.com/Dargianz/Mjonir'
    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
    xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
    x:DataType='local:CompiledBindingRootMock'>
    <ListBox.ItemTemplate>
        <DataTemplate x:DataType='local:CompiledBindingItemMock'>
            <TextBlock Text='{CompiledBinding #ListBoxRoot.DataContext.RootProperty}' />
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>");
                Assert.NotNull(parsed.ItemTemplate);
            }
        }

        [Fact]
        public void Compiled_Binding_Should_Resolve_Root_Command_From_Nested_ItemTemplate_Namescope()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {
                 var parsed = (ListBox)MjonirRuntimeXamlLoader.Parse(@"
<ListBox Name='ListBoxRoot' ItemsSource='{CompiledBinding Items}'
    xmlns='https://github.com/Dargianz/Mjonir'
    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
    xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
    x:DataType='local:CompiledBindingRootMock'>
    <ListBox.ItemTemplate>
        <DataTemplate x:DataType='local:CompiledBindingItemMock'>
            <ListBox ItemsSource='{CompiledBinding InnerItems}'>
                <ListBox.ItemTemplate>
                    <DataTemplate x:DataType='local:CompiledBindingItemMock'>
                        <TextBlock Text='{CompiledBinding #ListBoxRoot.DataContext.RootProperty}' />
                    </DataTemplate>
                </ListBox.ItemTemplate>
            </ListBox>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>");
                Assert.NotNull(parsed.ItemTemplate);
            }
        }

        // Mono's full AOT compiler relies on a local to generate the FunctionPointerPropertyInfo methods.
        // See XamlIlRuntimeHelpers.GetTypedPropertyInfoFromPointers. Remove only when Mono becomes unsupported.
        [Fact]
        public void GetTypedPropertyInfoFromPointers_Should_Have_A_Local_Of_Concrete_PropertyInfo_Type()
        {
            var method = typeof(XamlIlRuntimeHelpers).GetMethod(nameof(XamlIlRuntimeHelpers.GetTypedPropertyInfoFromPointers));
            Assert.NotNull(method);
            var body = method.GetMethodBody();
            Assert.NotNull(body);

            Assert.Contains(
                body.LocalVariables,
                l => l.LocalType.IsGenericType && l.LocalType.GetGenericTypeDefinition() == typeof(FunctionPointerPropertyInfo<,>));
        }
    }

    public class XamlIlBugTestsEventHandlerCodeBehind : Window
    {
        public object? SavedContext;
        public void HandleDataContextChanged(object? sender, EventArgs args)
        {
            SavedContext = ((Control)sender!).DataContext;
        }

        public XamlIlBugTestsEventHandlerCodeBehind()
        {
            MjonirRuntimeXamlLoader.Load(@"
<Window x:Class='Mjonir.Markup.Xaml.UnitTests.XamlIlBugTestsEventHandlerCodeBehind'
  xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
  xmlns='https://github.com/Dargianz/Mjonir'
  xmlns:local='clr-namespace:Mjonir.Markup.Xaml.UnitTests;assembly=Mjonir.Markup.Xaml.UnitTests'
>
  <ItemsControl>
    <ItemsControl.ItemTemplate>
      <DataTemplate>
        <Button DataContextChanged='HandleDataContextChanged' Content='{Binding .}' />
      </DataTemplate>
    </ItemsControl.ItemTemplate>
  </ItemsControl>
</Window>
", typeof(XamlIlBugTestsEventHandlerCodeBehind).Assembly, this);
            ((ItemsControl)Content!).ItemsSource = new[] {"123"};
        }
    }
    
    public class XamlIlClassWithCustomProperty : UserControl
    {
        public string? Test { get; set; }

        public XamlIlClassWithCustomProperty()
        {
            MjonirXamlLoader.Load(this);
        }
    }

    public class XamlIlBugTestsBrushToColorConverter : IMultiValueConverter
    {
        public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            return (values[0] as ISolidColorBrush)?.Color;
        }
    }

    public class XamlIlBugTestsDataContext : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class XamlIlClassWithPrecompiledXaml : UserControl
    {
    }

    public static class XamlIlBugTestsStaticClassWithAttachedProperty
    {
        public static readonly MjonirProperty<int> TestIntProperty = MjonirProperty
            .RegisterAttached<Control, int>("TestInt", typeof(XamlIlBugTestsStaticClassWithAttachedProperty));

        public static void SetTestInt(Control control, int value)
        {
            control.SetValue(TestIntProperty, value);
        }

        public static int GetTestInt(Control control)
        {
            return (int)control.GetValue(TestIntProperty)!;
        }
    }

    public class XamlIlCheckClrPropertyInfoExtension
    {
        public string? ExpectedPropertyName { get; set; }

        public object ProvideValue(IServiceProvider prov)
        {
            var pvt = prov.GetRequiredService<IProvideValueTarget>();
            var info = Assert.IsType<FunctionPointerPropertyInfo>(pvt.TargetProperty);
            var v = (int)info.Get(pvt.TargetObject)!;
            return v + 1;
        }
    }

    public class XamlIlClassWithClrPropertyWithValue
    {
        public int Count { get; set; }= 5;
    }

    public class XamlIlClassWithTypeConverterOnMjonirProperty : MjonirObject
    {
        public class MyType(string value)
        {
            public string Value => value;
        }
        
        public class MyTypeConverter : TypeConverter
        {
            public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
            {
                return sourceType == typeof(string);
            }

            public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
            {
                if (value is string s)
                    return s.Split([','], StringSplitOptions.RemoveEmptyEntries).Select(x => new MyType(x.Trim()));
                return base.ConvertFrom(context, culture, value);
            }
        }

        public static readonly StyledProperty<IEnumerable<MyType>> MyPropProperty = MjonirProperty.Register<XamlIlClassWithTypeConverterOnMjonirProperty, IEnumerable<MyType>>(
            "MyProp");

        [TypeConverter(typeof(MyTypeConverter))]
        public IEnumerable<MyType> MyProp
        {
            get => GetValue(MyPropProperty);
            set => SetValue(MyPropProperty, value);
        }
        
    }

    public class CompiledBindingRootMock : UserControl
    {
        public string Greeting => "Hello";
        public string RootProperty => "RootValue";
        public IReadOnlyList<CompiledBindingItemMock> Items { get; } = [new() { Name = "Outer", InnerItems = [new() { Name = "Inner" }] }];
    }

    public class CompiledBindingItemMock
    {
        public string Name { get; set; } = string.Empty;
        public IReadOnlyList<CompiledBindingItemMock> InnerItems { get; set; } = Array.Empty<CompiledBindingItemMock>();
    }
}
