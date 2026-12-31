using System;
using System.IO;
using Mjonir.Controls.Platform;
using Mjonir.Native.Interop;
using Mjonir.Platform;

namespace Mjonir.Native
{
    internal class TrayIconImpl : ITrayIconWithIsTemplateImpl
    {
        private readonly IAvnTrayIcon _native;

        public TrayIconImpl(IMjonirNativeFactory factory)
        {
            _native = factory.CreateTrayIcon();

            MenuExporter = new MjonirNativeMenuExporter(_native, factory);
        }

        public Action? OnClicked { get; set; }

        public void Dispose()
        {
            _native.Dispose();
        }

        public unsafe void SetIcon(IWindowIconImpl? icon)
        {
            if (icon is null)
            {
                _native.SetIcon(null, IntPtr.Zero);
            }
            else
            {
                using (var ms = new MemoryStream())
                {
                    icon.Save(ms);

                    var imageData = ms.ToArray();

                    fixed (void* ptr = imageData)
                    {
                        _native.SetIcon(ptr, new IntPtr(imageData.Length));
                    }
                }
            }
        }

        public void SetToolTipText(string? text)
        {
            // The MicroCom string marshalling throws on null; an empty text clears the tooltip, like on Windows
            _native.SetToolTipText(text ?? "");
        }

        public void SetIsVisible(bool visible)
        {
            _native.SetIsVisible(visible.AsComBool());
        }

        public void SetIsTemplateIcon(bool isTemplateIcon)
        {
            _native.SetIsTemplateIcon(isTemplateIcon.AsComBool());
        }

        public INativeMenuExporter? MenuExporter { get; }
    }
}
