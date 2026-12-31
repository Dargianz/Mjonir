using System;
using Mjonir.Input;
using Mjonir.Input.Raw;

namespace Mjonir.LinuxFramebuffer.Input
{
    public interface IInputBackend
    {
        void Initialize(IScreenInfoProvider info, Action<RawInputEventArgs> onInput);
        void SetInputRoot(IInputRoot root);
    }
}
