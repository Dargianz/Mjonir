using System;
using System.Data;
using System.IO;
using Mjonir.Media;
using Mjonir.Media.Imaging;
using Mjonir.Platform;
using Mjonir.Rendering.Composition.Transport;
using Mjonir.Utilities;

namespace Mjonir.Rendering.Composition.Server;

internal sealed class ServerCompositionSimpleImageBrush : ServerCompositionSimpleTileBrush, 
    IImageBrush, IImageBrushSource
{
    public IImageBrushSource? Source => this;
    public IRef<IBitmapImpl>? Bitmap { get; private set; }
    
    internal ServerCompositionSimpleImageBrush(ServerCompositor compositor) : base(compositor)
    {
    }

    public override void Dispose()
    {
        Bitmap?.Dispose();
        Bitmap = null;
        base.Dispose();
    }


    protected override void DeserializeChangesCore(BatchStreamReader reader, TimeSpan committedAt)
    {
        base.DeserializeChangesCore(reader, committedAt);
        Bitmap?.Dispose();
        Bitmap = null;
        Bitmap = reader.ReadObject<IRef<IBitmapImpl>>();
    }
}
