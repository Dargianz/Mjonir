using System;
using Mjonir.Metadata;

namespace Mjonir.Controls.ApplicationLifetimes
{
    [NotClientImplementable]
    public interface IActivityApplicationLifetime : IApplicationLifetime
    {
        Func<Control>? MainViewFactory { get; set; }
    }
}
