using System;
using System.Collections.Generic;
using System.Text;
using XamlX;
using XamlX.Ast;
using XamlX.Transform;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers
{
    class MjonirXamlIlTransformSyntheticCompiledBindingMembers : IXamlAstTransformer
    {
        public IXamlAstNode Transform(AstTransformationContext context, IXamlAstNode node)
        {
            if (node is XamlAstNamePropertyReference prop
               && prop.TargetType is XamlAstClrTypeReference targetRef
               && targetRef.GetClrType().Equals(context.GetMjonirTypes().CompiledBindingExtension))
            {
                if (prop.Name == "ElementName")
                {
                    return new MjonirSyntheticCompiledBindingProperty(node,
                        SyntheticCompiledBindingPropertyName.ElementName);
                }
                else if (prop.Name == "RelativeSource")
                {
                    return new MjonirSyntheticCompiledBindingProperty(node,
                        SyntheticCompiledBindingPropertyName.RelativeSource);
                }
            }

            return node;
        }
    }

    enum SyntheticCompiledBindingPropertyName
    {
        ElementName,
        RelativeSource
    }

    class MjonirSyntheticCompiledBindingProperty : XamlAstNode, IXamlAstPropertyReference
    {
        public SyntheticCompiledBindingPropertyName Name { get; }

        public MjonirSyntheticCompiledBindingProperty(
            IXamlLineInfo lineInfo,
            SyntheticCompiledBindingPropertyName name)
            : base(lineInfo)
        {
            Name = name;
        }
    }
}
