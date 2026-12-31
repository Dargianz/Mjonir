using System;
using System.Collections.Generic;
using Mjonir.Metadata;

#pragma warning disable CS1591 // Enable me later

namespace Mjonir
{
    [PrivateApi]
    public class MjonirLocator : IMjonirDependencyResolver
    {
        private readonly IMjonirDependencyResolver? _parentScope;
        public static IMjonirDependencyResolver Current { get; set; }
        public static MjonirLocator CurrentMutable { get; set; }
        private readonly Dictionary<Type, Func<object?>> _registry = new Dictionary<Type, Func<object?>>();

        static MjonirLocator()
        {
            Current = CurrentMutable = new MjonirLocator();
        }

        public MjonirLocator()
        {
            
        }

        public MjonirLocator(IMjonirDependencyResolver parentScope)
        {
            _parentScope = parentScope;
        }

        public object? GetService(Type t)
        {
            return _registry.TryGetValue(t, out var rv) ? rv() : _parentScope?.GetService(t);
        }

        public class RegistrationHelper<TService>
        {
            private readonly MjonirLocator _locator;

            public RegistrationHelper(MjonirLocator locator)
            {
                _locator = locator;
            }

            public MjonirLocator ToConstant<TImpl>(TImpl constant) where TImpl : TService
            {
                _locator._registry[typeof (TService)] = () => constant;
                return _locator;
            }

            public MjonirLocator ToFunc<TImlp>(Func<TImlp> func) where TImlp : TService
            {
                _locator._registry[typeof (TService)] = () => func();
                return _locator;
            }

            public MjonirLocator ToLazy<TImlp>(Func<TImlp> func) where TImlp : TService
            {
                var constructed = false;
                TImlp? instance = default;
                _locator._registry[typeof (TService)] = () =>
                {
                    if (!constructed)
                    {
                        instance = func();
                        constructed = true;
                    }

                    return instance;
                };
                return _locator;
            }
            
            public MjonirLocator ToSingleton<TImpl>() where TImpl : class, TService, new()
            {
                TImpl? instance = null;
                return ToFunc(() => instance ?? (instance = new TImpl()));
            }

            public MjonirLocator ToTransient<TImpl>() where TImpl : class, TService, new() => ToFunc(() => new TImpl());
        }

        public RegistrationHelper<T> Bind<T>() => new RegistrationHelper<T>(this);


        public MjonirLocator BindToSelf<T>(T constant)
            => Bind<T>().ToConstant(constant);

        public MjonirLocator BindToSelfSingleton<T>() where T : class, new() => Bind<T>().ToSingleton<T>();

        class ResolverDisposable : IDisposable
        {
            private readonly IMjonirDependencyResolver _resolver;
            private readonly MjonirLocator _mutable;

            public ResolverDisposable(IMjonirDependencyResolver resolver, MjonirLocator mutable)
            {
                _resolver = resolver;
                _mutable = mutable;
            }

            public void Dispose()
            {
                Current = _resolver;
                CurrentMutable = _mutable;
            }
        }


        public static IDisposable EnterScope()
        {
            var d = new ResolverDisposable(Current, CurrentMutable);
            Current = CurrentMutable =  new MjonirLocator(Current);
            return d;
        }
    }

    [PrivateApi]
    public interface IMjonirDependencyResolver
    {
        object? GetService(Type t);
    }

    [PrivateApi]
    public static class LocatorExtensions
    {
        public static T? GetService<T>(this IMjonirDependencyResolver resolver)
        {
            return (T?) resolver.GetService(typeof (T));
        }

        public static object GetRequiredService(this IMjonirDependencyResolver resolver, Type t)
        {
            return resolver.GetService(t) ?? throw new InvalidOperationException($"Unable to locate '{t}'.");
        }

        public static T GetRequiredService<T>(this IMjonirDependencyResolver resolver)
        {
            return (T?)resolver.GetService(typeof(T)) ?? throw new InvalidOperationException($"Unable to locate '{typeof(T)}'.");
        }
    }
}

