using Mjonir.Controls.Primitives;
using Mjonir.Metadata;

namespace Mjonir.Controls.Templates
{
    /// <summary>
    /// Interface representing a template used to build a <see cref="TemplatedControl"/>.
    /// </summary>
    [ControlTemplateScope]
    public interface IControlTemplate : ITemplate<TemplatedControl, TemplateResult<Control>?>
    {
    }
}
