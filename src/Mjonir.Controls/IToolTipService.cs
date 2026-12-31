using Mjonir.Input;
using Mjonir.Metadata;

namespace Mjonir.Controls;

[Unstable, PrivateApi]
internal interface IToolTipService
{
    void Update(IInputRoot root, Visual? candidateToolTipHost);
}
