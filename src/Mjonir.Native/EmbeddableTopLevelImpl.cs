using Mjonir.Native.Interop;

namespace Mjonir.Native
{
    internal class EmbeddableTopLevelImpl : TopLevelImpl
    {
        public EmbeddableTopLevelImpl(IMjonirNativeFactory factory) : base(factory)
        {
            using (var e = new TopLevelEvents(this))
            {
                Init(new MacOSTopLevelHandle(factory.CreateTopLevel(e)));
            }
        }
    }
}
