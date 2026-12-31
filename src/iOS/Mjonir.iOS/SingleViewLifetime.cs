using Mjonir.Controls;
using Mjonir.Controls.ApplicationLifetimes;

namespace Mjonir.iOS;

internal class SingleViewLifetime : ISingleViewApplicationLifetime, ISingleTopLevelApplicationLifetime
{
    private Control? _mainView;
    private MjonirView? _view;

    public MjonirView? View
    {
        get => _view;
        internal set
        {
            if (_view != null)
            {
                _view.Content = null;
                _view.Dispose();
            }
            _view = value;
            _view?.Content = _mainView;
        }
    }

    public Control? MainView
    {
        get => _mainView;
        set
        {
            if (_mainView != value)
            {
                _mainView = value;
                _view?.Content = _mainView;
            }
        }
    }

    public TopLevel? TopLevel => View?.TopLevel;
}
