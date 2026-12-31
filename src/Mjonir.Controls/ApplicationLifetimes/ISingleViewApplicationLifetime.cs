using Mjonir.Metadata;

namespace Mjonir.Controls.ApplicationLifetimes
{
    [NotClientImplementable]
    public interface ISingleViewApplicationLifetime : IApplicationLifetime
    {
        Control? MainView { get; set; }
    }
}
