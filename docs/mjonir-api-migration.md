# Mjonir API migration

The next API moves application code to the Mjonir namespace and assembly identities. Use these names when building against the migration source.

| Surface | Mjonir API |
| --- | --- |
| C# imports | `using Mjonir;` and `using Mjonir.Controls;` |
| XAML default namespace | `xmlns="https://github.com/Dargianz/Mjonir"` |
| Core assemblies | `Mjonir.Base.dll`, `Mjonir.Controls.dll` |
| Browser framework assets | `mjonir.js` and `mjonir-sw.js` |

The published compatibility bundle and template still target the earlier API. Release a separate bundle and template version together after verifying the new assemblies, browser assets, native hosts, and a generated consumer. Upgrade AvaShell Lab against that bundle before moving other frontends.

The original framework attribution and notices are in the [license](../licence.md) and [third-party notices](../NOTICE.md). Platform dependency work remains for the Windows ANGLE native package and the Linux accessibility D-Bus source.
