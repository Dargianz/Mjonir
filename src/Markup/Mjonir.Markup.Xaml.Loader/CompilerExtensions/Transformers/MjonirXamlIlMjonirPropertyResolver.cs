using System.Linq;
using XamlX.Ast;
using XamlX.Transform;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers
{
    class MjonirXamlIlMjonirPropertyResolver : IXamlAstTransformer
    {
        public IXamlAstNode Transform(AstTransformationContext context, IXamlAstNode node)
        {
            if (node is XamlAstClrProperty prop)
            {
                var n = prop.Name + "Property";
                var field =
                    prop.DeclaringType.Fields
                    .FirstOrDefault(f => f.Name == n);
                if (field != null)
                    return new XamlIlMjonirProperty(prop, field, context.GetMjonirTypes());
            }

            return node;
        }
    }
}
