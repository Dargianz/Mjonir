# Mjonir.ShadUI

ShadUI controls and themes for Mjonir. The assembly and public namespaces keep the original ShadUI names so existing applications can keep their views and styles.

Source imported from [accntech/shad-ui at badba276](https://github.com/accntech/shad-ui/tree/badba276bf3bde9f50299a1718dcb44efc9cd6e4), the source revision used by AvaShell's ShadUI 0.2.4 dependency. See [LICENSE](LICENSE) for upstream copyright and license terms.

## Application setup

Call the initializer from your application's `Initialize()` override.

```csharp
ShadUI.ShadTheme.Initialize(this);
```

It loads ShadUI, starts in light mode, and applies ShadUI colors and corner radius to flyouts. Pass `initialVariant` to choose a different starting theme or `flyoutFontResource` to use an application font resource for flyouts.

## Radio tiles

Use `RadioTileTheme` with a regular `RadioButton`. Buttons with the same `GroupName` stay mutually exclusive. You can put an icon and label together in the button content.

```xml
<StackPanel Orientation="Horizontal" Spacing="8">
  <RadioButton Theme="{StaticResource RadioTileTheme}" GroupName="Role" IsChecked="True">Student</RadioButton>
  <RadioButton Theme="{StaticResource RadioTileTheme}" GroupName="Role">Teacher</RadioButton>
</StackPanel>
```

## Form dialogs

Attach your `DialogManager` to a `DialogHost`. Pass the form control, optional icon, and footer actions directly to a `FormDialog`.

```csharp
var cancel = new Button { Content = "Cancel" };
var form = new FormDialog
{
    Title = "New account",
    Content = new TextBox { Watermark = "Email" },
    Footer = cancel,
};
cancel.Click += (_, _) => dialogs.CloseForm(form);
dialogs.ShowForm(form, new DialogOptions { Dismissible = true, MaxWidth = 560 });
```

## On-screen keyboard

With `ShadTheme`, touching an editable `TextBox` in an Android browser opens the keyboard automatically. It follows the field being edited, keeps the Android input method closed while active, and supports masked fields and multiline fields. Set `AndroidOnScreenKeyboard.IsEnabled="False"` on a field to use its usual input behavior instead.

For manual hosting, place `OnScreenKeyboard` in a docked row and set `Target` to the active Avalonia `TextBox`. Disable automatic hosting on fields served by the manual keyboard.

```xml
<shad:OnScreenKeyboard xmlns:shad="using:ShadUI"
                       Target="{Binding #Description}"
                       KeyHeight="42" />
```

Letters and symbols use the same key positions. Hold a key for its alternatives, hold Backspace to repeat, or double-tap Shift for Caps Lock. Set `NextTarget` if the single-line action should advance to another field. Otherwise Done hides the keyboard and raises `DoneRequested`. Set `IsVisible` to show it again.

The control edits the assigned field directly.
