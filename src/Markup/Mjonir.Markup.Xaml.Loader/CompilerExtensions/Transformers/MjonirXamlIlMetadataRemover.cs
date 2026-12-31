using XamlX.Ast;
using XamlX.Transform;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers
{
    class MjonirXamlIlMetadataRemover : IXamlAstTransformer
    {
        public IXamlAstNode Transform(AstTransformationContext context, IXamlAstNode node)
        {
            while (node is MjonirXamlIlTargetTypeMetadataNode targetType)
                node = targetType.Value;

            return node;
        }
    }
}
