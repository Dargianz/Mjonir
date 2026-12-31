using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Mjonir.Controls;
using Mjonir.Data;
using Mjonir.UnitTests;

namespace Mjonir.Markup.Xaml.UnitTests
{
    public class XamlTestBase : ScopedTestBase
    {
        public XamlTestBase()
        {
            if (MjonirLocator.Current.GetService<MjonirXamlLoader.IRuntimeXamlLoader>() == null)
                MjonirLocator.CurrentMutable.Bind<MjonirXamlLoader.IRuntimeXamlLoader>()
                    .ToConstant(new TestXamlLoaderShim());
        }

        class TestXamlLoaderShim : MjonirXamlLoader.IRuntimeXamlLoader
        {
            public object Load(RuntimeXamlLoaderDocument document, RuntimeXamlLoaderConfiguration configuration) 
                => MjonirRuntimeXamlLoader.Load(document, configuration);
        }
    }
}
