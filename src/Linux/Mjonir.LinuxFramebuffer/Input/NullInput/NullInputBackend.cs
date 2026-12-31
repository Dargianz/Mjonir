using System;
using Mjonir.Input;
using Mjonir.Input.Raw;

namespace Mjonir.LinuxFramebuffer.Input.NullInput;

public class NullInputBackend : IInputBackend
{
    public void Initialize(IScreenInfoProvider screen, Action<RawInputEventArgs> onInput)
    {
    }

    public void SetInputRoot(IInputRoot root)
    {
    }
}
