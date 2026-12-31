using System.Linq;
using XamlX.Ast;
using XamlX.Transform;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers
{
    class MjonirXamlIlCompiledBindingsMetadataRemover : IXamlAstTransformer
    {
        public IXamlAstNode Transform(AstTransformationContext context, IXamlAstNode node)
        {
            while (true)
            {
                if (node is NestedScopeMetadataNode nestedScope)
                    node = nestedScope.Value;
                else if (node is MjonirXamlIlDataContextTypeMetadataNode dataContextType)
                    node = dataContextType.Value;
                else if (node is MjonirXamlIlCompileBindingsNode compileBindings)
                    node = compileBindings.Value;
                else
                    return node;
            }
        }
    }
}
