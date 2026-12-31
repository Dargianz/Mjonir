using Mjonir.Controls;
using Mjonir.Controls.Platform;
using Mjonir.Native.Interop;

namespace Mjonir.Native
{
    internal class MacOSNativeMenuCommands : INativeApplicationCommands
    {
        private readonly IAvnApplicationCommands _commands;

        public MacOSNativeMenuCommands(IAvnApplicationCommands commands)
        {
            _commands = commands;
        }

        public void ShowApp()
        {
            _commands.UnhideApp();
        }

        public void HideApp()
        {
            _commands.HideApp();
        }

        public void ShowAll()
        {
            _commands.ShowAll();
        }

        public void HideOthers()
        {
            _commands.HideOthers();
        }

        public static readonly AttachedProperty<bool> IsServicesSubmenuProperty =
            MjonirProperty.RegisterAttached<MacOSNativeMenuCommands, NativeMenu, bool>("IsServicesSubmenu", false);
    }
}
