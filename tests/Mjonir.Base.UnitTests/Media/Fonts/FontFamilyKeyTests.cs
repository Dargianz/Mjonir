using System;
using Mjonir.Media.Fonts;
using Xunit;

namespace Mjonir.Base.UnitTests.Media.Fonts
{
    public class FontFamilyKeyTests
    {
        [Fact]
        public void Exception_Should_Be_Thrown_If_Source_Is_Null()
        {
            Assert.Throws<ArgumentNullException>(() => new FontFamilyKey(null!));
        }

        [Fact]
        public void Should_Initialize_With_Location()
        {
            var source = new Uri("resm:Mjonir.Visuals.UnitTests#MyFont");

            var fontFamilyKey = new FontFamilyKey(source);

            Assert.Equal(new Uri("resm:Mjonir.Visuals.UnitTests"), fontFamilyKey.Source);
        }

        [Fact]
        public void Should_Initialize_With_Location_And_Filename()
        {
            var source = new Uri("resm:Mjonir.Visuals.UnitTests.MyFont.ttf#MyFont");

            var fontFamilyKey = new FontFamilyKey(source);

            Assert.Equal(new Uri("resm:Mjonir.Visuals.UnitTests.MyFont.ttf"), fontFamilyKey.Source);
        }
    }
}
