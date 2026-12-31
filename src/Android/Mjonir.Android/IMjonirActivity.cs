using System;
using Mjonir.Controls.ApplicationLifetimes;

namespace Mjonir.Android;

public interface IMjonirActivity : IActivityResultHandler, IActivityNavigationService
{
    object? Content { get; set; }
    event EventHandler<ActivatedEventArgs>? Activated;
    event EventHandler<ActivatedEventArgs>? Deactivated;
}
