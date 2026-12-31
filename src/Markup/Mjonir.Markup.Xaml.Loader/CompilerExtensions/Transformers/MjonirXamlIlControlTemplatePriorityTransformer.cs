using System.Collections.Generic;
using System.Linq;
using Mjonir.Data;
using XamlX.Ast;
using XamlX.Transform;

namespace Mjonir.Markup.Xaml.XamlIl.CompilerExtensions.Transformers
{
    /// <summary>
    /// Transforms property assignments within ControlTemplates to use Style priority where possible.
    /// </summary>
    class MjonirXamlIlControlTemplatePriorityTransformer : IXamlAstTransformer
    {
        public IXamlAstNode Transform(AstTransformationContext context, IXamlAstNode node)
        {
            var bindingPriorityType = context.GetMjonirTypes().BindingPriority;

            // The node is a candidate for transformation if:
            // - It's a property assignment to an Mjonir property
            // - There's a ControlTemplate ancestor
            // - The property has a single value
            if (node is XamlPropertyAssignmentNode prop &&
                prop.Property is XamlIlMjonirProperty avaloniaProperty &&
                context.ParentNodes().Any(c => c is MjonirXamlIlTargetTypeMetadataNode
                {
                    ScopeType: MjonirXamlIlTargetTypeMetadataNode.ScopeTypes.ControlTemplate
                }) &&
                prop.Values.Count == 1)
            {
                var priorityValueSetters = new List<IXamlPropertySetter>();

                // Iterate through the possible setters, trying to find a setter on the property 
                // which has a BindingPriority parameter followed by the parameter of the existing
                // setter.
                foreach (var setter in prop.PossibleSetters)
                {
                    var s = avaloniaProperty.Setters.FirstOrDefault(x => 
                        x.Parameters[0] == bindingPriorityType &&
                        x.Parameters[1] == setter.Parameters[0]);
                    if (s != null)
                        priorityValueSetters.Add(s);
                }

                // If any BindingPriority setters were found, use those.
                if (priorityValueSetters.Count > 0)
                {
                    prop.PossibleSetters = priorityValueSetters;
                    prop.Values.Insert(0, new XamlConstantNode(node, bindingPriorityType, (int)BindingPriority.Template));
                }
            }

            return node;
        }
    }
}
