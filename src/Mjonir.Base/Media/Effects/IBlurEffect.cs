// ReSharper disable once CheckNamespace

using Mjonir.Animation.Animators;

namespace Mjonir.Media;

public interface IBlurEffect : IEffect
{
    double Radius { get; }
}

public class ImmutableBlurEffect : IBlurEffect, IImmutableEffect
{
    static ImmutableBlurEffect()
    {
        EffectAnimator.EnsureRegistered();
    }
    
    public ImmutableBlurEffect(double radius)
    {
        Radius = radius;
    }

    public double Radius { get; }

    public bool Equals(IEffect? other) =>
        // ReSharper disable once CompareOfFloatsByEqualityOperator
        other is IBlurEffect blur && blur.Radius == Radius;
}