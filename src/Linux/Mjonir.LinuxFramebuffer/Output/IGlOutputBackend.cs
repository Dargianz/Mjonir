using Mjonir.Platform;

namespace Mjonir.LinuxFramebuffer.Output
{
    public interface IGlOutputBackend : IOutputBackend
    {
        public IPlatformGraphics PlatformGraphics { get; }
    }
}
