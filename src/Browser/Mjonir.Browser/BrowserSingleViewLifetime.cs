using System;
using System.Diagnostics.CodeAnalysis;
using Mjonir.Browser;
using Mjonir.Controls;
using Mjonir.Controls.ApplicationLifetimes;

namespace Mjonir;

internal class BrowserSingleViewLifetime : ISingleViewApplicationLifetime, ISingleTopLevelApplicationLifetime
{
    public MjonirView? View;

    public Control? MainView
    {
        get
        {
            EnsureView();
            return View.Content;
        }
        set
        {
            EnsureView();
            View.Content = value;
        }
    }

    [MemberNotNull(nameof(View))]
    private void EnsureView()
    {
        if (View is null)
        {
            throw new InvalidOperationException(
                "Browser lifetime was not initialized. Make sure AppBuilder.StartBrowserAppAsync was called.");
        }
    }

    public TopLevel? TopLevel => View?.TopLevel;
}
