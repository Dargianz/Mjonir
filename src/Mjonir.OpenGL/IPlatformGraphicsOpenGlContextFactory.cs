using System.Collections.Generic;

namespace Mjonir.OpenGL;

public interface IPlatformGraphicsOpenGlContextFactory
{
    IGlContext CreateContext(IEnumerable<GlVersion>? versions);
}
