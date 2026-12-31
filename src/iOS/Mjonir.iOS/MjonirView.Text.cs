using Mjonir.Input.TextInput;
using UIKit;

namespace Mjonir.iOS;

public partial class MjonirView
{
    private const string ImeLog = "IOSIME";
    private Rect _cursorRect;
    private TextInputOptions? _options;

    private static UIResponder? CurrentMjonirResponder { get; set; }
    public override bool BecomeFirstResponder()
    {
        var res = base.BecomeFirstResponder();
        if (res)
            CurrentMjonirResponder = this;
        return res;
    }

    public override bool ResignFirstResponder()
    {
        var res = base.ResignFirstResponder();
        if (res && ReferenceEquals(CurrentMjonirResponder, this))
            CurrentMjonirResponder = null;
        return res;
    }

    private bool IsDrivingText => CurrentMjonirResponder is TextInputResponder t && ReferenceEquals(t.NextResponder, this);

    void ITextInputMethodImpl.SetClient(TextInputMethodClient? client)
    {
        _client = client;
        if (_client == null && IsDrivingText)
            BecomeFirstResponder();            

        if (_client is { })
        {
            new TextInputResponder(this, _client).BecomeFirstResponder();
        }
    }

    void ITextInputMethodImpl.SetCursorRect(Rect rect) => _cursorRect = rect;

    void ITextInputMethodImpl.SetOptions(TextInputOptions options) => _options = options;

    void ITextInputMethodImpl.Reset()
    {
        // No-op
    }
}
