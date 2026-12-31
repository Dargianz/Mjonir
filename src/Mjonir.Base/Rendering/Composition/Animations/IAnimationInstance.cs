using System;
using Mjonir.Rendering.Composition.Expressions;
using Mjonir.Rendering.Composition.Server;

namespace Mjonir.Rendering.Composition.Animations
{
    internal interface IAnimationInstance : IServerClockItem
    {
        ServerObject TargetObject { get; }
        ExpressionVariant Evaluate(TimeSpan now, ExpressionVariant currentValue);
        void Initialize(TimeSpan startedAt, ExpressionVariant startingValue, CompositionProperty property);
        void Activate();
        void Deactivate();
        void Invalidate();
    }
}
