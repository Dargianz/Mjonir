using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Mjonir.Animation.Easings;
using Mjonir.Base.UnitTests.Rendering;
using Mjonir.Rendering;
using Mjonir.Rendering.Composition;
using Mjonir.Rendering.Composition.Expressions;
using Mjonir.Rendering.Composition.Server;
using Mjonir.Threading;
using Mjonir.UnitTests;
using Xunit;
using Xunit.Sdk;

namespace Mjonir.Base.UnitTests.Composition;

public class CompositionAnimationParserTests
{
    [Theory,
     InlineData("Vector3(0.5+(4.0-0.5)* -2, 1, 0).X", -6.5)]
    public void EvaluatesExpressionCorrectly(string expression, double value)
    {
        var expr = ExpressionParser.Parse(expression);
        var ctx = new ExpressionEvaluationContext
        {
            ForeignFunctionInterface = BuiltInExpressionFfi.Instance,
        };
        var res = expr.Evaluate(ref ctx);
        double doubleRes;
        if (res.Type == VariantType.Double)
            doubleRes = res.Double;
        else
            throw new Exception("Invalid result type: " + res.Type);
        Assert.Equal(value, doubleRes);
    }
}
