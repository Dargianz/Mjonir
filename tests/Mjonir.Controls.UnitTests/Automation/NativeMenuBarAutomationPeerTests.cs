using Mjonir.Automation;
using Mjonir.Automation.Peers;
using Mjonir.Controls;
using Mjonir.Controls.Templates;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests.Automation;

public class NativeMenuBarAutomationPeerTests
{
    public class PeerCreation : ScopedTestBase
    {
        [Fact]
        public void Creates_NativeMenuBarAutomationPeer()
        {
            var control = new NativeMenuBar { Template = CreateTemplate() };
            var peer = ControlAutomationPeer.CreatePeerForElement(control);

            Assert.IsType<NativeMenuBarAutomationPeer>(peer);
        }

        [Fact]
        public void ControlType_Is_MenuBar()
        {
            var control = new NativeMenuBar { Template = CreateTemplate() };
            var peer = (NativeMenuBarAutomationPeer)ControlAutomationPeer.CreatePeerForElement(control);

            Assert.Equal(AutomationControlType.MenuBar, peer.GetAutomationControlType());
        }
    }

    private static FuncControlTemplate CreateTemplate()
    {
        return new FuncControlTemplate((_, ns) =>
            new Menu
            {
                Name = "PART_NativeMenuPresenter",
                Items =
                {
                    new MenuItem { Header = "File" },
                    new MenuItem { Header = "Edit" },
                },
            }.RegisterInNameScope(ns));
    }
}
