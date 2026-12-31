using System;
using Android.OS;
using Mjonir.Android.Platform;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Platform;

namespace Mjonir.Android;

public class MjonirMainActivity : MjonirActivity
{
    private protected override void InitializeMjonirView(object? initialContent)
    {
        if (Application is IAndroidApplication application && application.Lifetime is { } lifetime)
        {
            initialContent ??= lifetime.MainViewFactory?.Invoke();

            _view = new MjonirView(this);

            Content = initialContent;
        }

        if (_view is null)
            throw new InvalidOperationException("Unknown error: MjonirView initialization has failed.");
    }

    protected override void OnResume()
    {
        base.OnResume();

        if (Mjonir.Application.Current?.TryGetFeature<IActivatableLifetime>()
            is AndroidActivatableLifetime activatableLifetime)
        {
            activatableLifetime.CurrentMainActivity = this;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (Mjonir.Application.Current?.TryGetFeature<IActivatableLifetime>()
            is AndroidActivatableLifetime activatableLifetime && activatableLifetime.CurrentMainActivity == this)
        {
            activatableLifetime.CurrentMainActivity = null;
        }
    }
}
