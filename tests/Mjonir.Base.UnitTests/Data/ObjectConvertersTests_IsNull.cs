using System.Globalization;
using Mjonir.Data.Converters;
using Xunit;

namespace Mjonir.Base.UnitTests.Data;

public class ObjectConvertersTests_IsNotNull
{
    [Fact]
    public void Returns_True_If_Value_Is_Not_Null()
    {
        var result = ObjectConverters.IsNotNull.Convert(new object(), typeof(object), null, CultureInfo.InvariantCulture);

        Assert.IsType<bool>(result);
        Assert.True(result is true);
    }

    [Fact]
    public void Returns_False_If_Value_Is_Null()
    {
        var result = ObjectConverters.IsNotNull.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        Assert.IsType<bool>(result);
        Assert.True(result is false);
    }
}
