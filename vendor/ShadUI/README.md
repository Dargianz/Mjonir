# Mjonir.ShadUI

ShadUI controls and themes for Mjonir. The assembly and public namespaces keep the original ShadUI names so existing applications can keep their views and styles.

Source imported from [accntech/shad-ui at badba276](https://github.com/accntech/shad-ui/tree/badba276bf3bde9f50299a1718dcb44efc9cd6e4), the source revision used by AvaShell's ShadUI 0.2.4 dependency. See [LICENSE](LICENSE) for upstream copyright and license terms.

## On-screen keyboard

Place `OnScreenKeyboard` in a docked row and set `Target` to the active Avalonia `TextBox`. Update the target when the user switches fields. The same keyboard can serve a single-line field, a masked field, or a multiline `TextBox` with `AcceptsReturn="True"`.

```xml
<shad:OnScreenKeyboard xmlns:shad="using:ShadUI"
                       Target="{Binding #Description}"
                       KeyHeight="42" />
```

Letters and symbols use the same key positions. Hold a key for its alternatives, hold Backspace to repeat, or double-tap Shift for Caps Lock. Set `NextTarget` if the single-line action should advance to another field. Otherwise Done hides the keyboard and raises `DoneRequested`. Set `IsVisible` to show it again.

The host application decides when to show the dock and when to use the Android system keyboard. The control edits the assigned field directly.
