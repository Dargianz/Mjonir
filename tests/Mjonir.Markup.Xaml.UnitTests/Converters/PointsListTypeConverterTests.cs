using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mjonir.Controls.Shapes;
using Mjonir.Data;
using Mjonir.Markup.Xaml.Converters;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests.Converters
{
    public class PointsListTypeConverterTests : XamlTestBase
    {
        static PointsListTypeConverterTests()
        {
            RuntimeHelpers.RunClassConstructor(typeof(RelativeSource).TypeHandle);
        }

        [Theory]
        [InlineData("1,2 3,4")]
        [InlineData("1 2 3 4")]
        [InlineData("1 2,3 4")]
        [InlineData("1,2,3,4")]
        public void TypeConverter_Should_Parse(string input)
        {
            var conv = new PointsListTypeConverter();

            var points = (IList<Point>)conv.ConvertFrom(input)!;

            Assert.Equal(2, points.Count);
            Assert.Equal(new Point(1, 2), points[0]);
            Assert.Equal(new Point(3, 4), points[1]);
        }

        [Theory]
        [InlineData("1,2 3,4")]
        [InlineData("1 2 3 4")]
        [InlineData("1 2,3 4")]
        [InlineData("1,2,3,4")]
        public void Should_Parse_Points_in_Xaml(string input)
        {
            var xaml = $"<Polygon xmlns='https://github.com/Dargianz/Mjonir' Points='{input}' />";
            var polygon = (Polygon)MjonirRuntimeXamlLoader.Load(xaml);

            var points = polygon.Points;

            Assert.Equal(2, points.Count);
            Assert.Equal(new Point(1, 2), points[0]);
            Assert.Equal(new Point(3, 4), points[1]);
        }
    }
}
