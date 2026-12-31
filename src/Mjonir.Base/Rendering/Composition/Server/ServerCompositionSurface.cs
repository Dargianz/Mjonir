using System;
using Mjonir.Platform;
using Mjonir.Utilities;

namespace Mjonir.Rendering.Composition.Server
{
    internal abstract partial class ServerCompositionSurface : ServerObject
    {
        protected ServerCompositionSurface(ServerCompositor compositor) : base(compositor)
        {
        }
        
        public abstract IRef<IBitmapImpl>? Bitmap { get; }
        public Action? Changed { get; set; }
    }
}
