using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Mjonir
{
    /// <summary>
    /// Tracks registered <see cref="MjonirProperty"/> instances.
    /// </summary>
    public class MjonirPropertyRegistry
    {
        private readonly Dictionary<int, MjonirProperty> _properties =
            new Dictionary<int, MjonirProperty>();
        private readonly Dictionary<Type, Dictionary<int, MjonirProperty>> _registered =
            new Dictionary<Type, Dictionary<int, MjonirProperty>>();
        private readonly Dictionary<Type, Dictionary<int, MjonirProperty>> _attached =
            new Dictionary<Type, Dictionary<int, MjonirProperty>>();
        private readonly Dictionary<Type, Dictionary<int, MjonirProperty>> _direct =
            new Dictionary<Type, Dictionary<int, MjonirProperty>>();
        private readonly Dictionary<Type, List<MjonirProperty>> _registeredCache =
            new Dictionary<Type, List<MjonirProperty>>();
        private readonly Dictionary<Type, List<MjonirProperty>> _attachedCache =
            new Dictionary<Type, List<MjonirProperty>>();
        private readonly Dictionary<Type, List<MjonirProperty>> _directCache =
            new Dictionary<Type, List<MjonirProperty>>();
        private readonly Dictionary<Type, List<MjonirProperty>> _inheritedCache =
            new Dictionary<Type, List<MjonirProperty>>();

        /// <summary>
        /// Gets the <see cref="MjonirPropertyRegistry"/> instance
        /// </summary>
        public static MjonirPropertyRegistry Instance { get; }
            = new MjonirPropertyRegistry();

        /// <summary>
        /// Gets a list of all registered properties.
        /// </summary>
        internal IReadOnlyCollection<MjonirProperty> Properties => _properties.Values;

        private object _unregisteringLocker = new object();
        /// <summary>
        /// Unregisters property owners and metadata for the specified types.
        /// </summary>
        /// <param name="types">The types being unloaded.</param>
        /// <returns>Whether the registrations were successfully removed.</returns>
        /// <remarks>
        /// Properties owned by these types are removed from all registrations, including attached
        /// properties registered on surviving types. Shared properties owned by other types remain registered.
        /// Callers must first release controls, styles and subscriptions that reference the unloaded types.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="types"/> is null.</exception>
        public bool UnregisterByModule(IEnumerable<Type> types)
        {
            _ = types ?? throw new ArgumentNullException(nameof(types));

            lock (_unregisteringLocker)
            {
                try
                {
                    var owners = new HashSet<Type>(types);
                    if (owners.Count == 0)
                        return true;

                    // Direct properties can have owner-specific instances sharing the same ID.
                    var properties = new HashSet<MjonirProperty>(_properties.Values, ReferenceEqualityComparer.Instance);
                    foreach (var registrations in new[] { _registered, _attached, _direct })
                        foreach (var registered in registrations.Values)
                            properties.UnionWith(registered.Values);
                    foreach (var property in properties)
                        foreach (var type in owners)
                            property.Unregister(type);

                    var propertyIds = new HashSet<int>();
                    foreach (var property in _properties.Values)
                    {
                        if (owners.Contains(property.OwnerType))
                            propertyIds.Add(property.Id);
                    }

                    Unregister(_registered, owners, propertyIds);
                    Unregister(_attached, owners, propertyIds);
                    Unregister(_direct, owners, propertyIds);
                    foreach (var id in propertyIds)
                        _properties.Remove(id);

                    _registeredCache.Clear();
                    _attachedCache.Clear();
                    _directCache.Clear();
                    _inheritedCache.Clear();
                }
                catch (Exception)
                {
                    return false;
                }
            }

            return true;
        }

        private static void Unregister(
            Dictionary<Type, Dictionary<int, MjonirProperty>> dictionary,
            HashSet<Type> types,
            HashSet<int> propertyIds)
        {
            foreach (var type in types)
                dictionary.Remove(type);
            foreach (var properties in dictionary.Values)
                foreach (var id in propertyIds)
                    properties.Remove(id);
        }

        /// <summary>
        /// Gets all non-attached <see cref="MjonirProperty"/>s registered on a type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>A collection of <see cref="MjonirProperty"/> definitions.</returns>
        [UnconditionalSuppressMessage("Trimming", "IL2059", Justification = "If type was trimmed out, no properties were referenced")]
        public IReadOnlyList<MjonirProperty> GetRegistered(Type type)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            if (_registeredCache.TryGetValue(type, out var result))
            {
                return result;
            }

            var t = type;
            result = new List<MjonirProperty>();
            lock (_unregisteringLocker)
            {
                while (t != null)
                {
                    // Ensure the type's static ctor has been run.
                    RuntimeHelpers.RunClassConstructor(t.TypeHandle);
                    if (_registered.TryGetValue(t, out var registered))
                    {
                        result.AddRange(registered.Values);
                    }
                    t = t.BaseType;
                }
                _registeredCache.Add(type, result);
            }
            return result;
        }

        /// <summary>
        /// Gets all attached <see cref="MjonirProperty"/>s registered on a type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>A collection of <see cref="MjonirProperty"/> definitions.</returns>
        public IReadOnlyList<MjonirProperty> GetRegisteredAttached(Type type)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            if (_attachedCache.TryGetValue(type, out var result))
            {
                return result;
            }

            var t = type;
            result = new List<MjonirProperty>();
            lock (_unregisteringLocker)
            {
                while (t != null)
                {
                    if (_attached.TryGetValue(t, out var attached))
                    {
                        result.AddRange(attached.Values);
                    }
                    t = t.BaseType;
                }
                _attachedCache.Add(type, result);
            }
            return result;
        }

        /// <summary>
        /// Gets all direct <see cref="MjonirProperty"/>s registered on a type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>A collection of <see cref="MjonirProperty"/> definitions.</returns>
        public IReadOnlyList<MjonirProperty> GetRegisteredDirect(Type type)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            if (_directCache.TryGetValue(type, out var result))
            {
                return result;
            }

            var t = type;
            result = new List<MjonirProperty>();
            lock (_unregisteringLocker)
            {
                while (t != null)
                {
                    if (_direct.TryGetValue(t, out var direct))
                    {
                        result.AddRange(direct.Values);
                    }
                    t = t.BaseType;
                }
                _directCache.Add(type, result);
            }
            return result;
        }

        /// <summary>
        /// Gets all inherited <see cref="MjonirProperty"/>s registered on a type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>A collection of <see cref="MjonirProperty"/> definitions.</returns>
        public IReadOnlyList<MjonirProperty> GetRegisteredInherited(Type type)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            if (_inheritedCache.TryGetValue(type, out var result))
            {
                return result;
            }

            result = new List<MjonirProperty>();
            var visited = new HashSet<MjonirProperty>();

            var registered = GetRegistered(type);
            var registeredCount = registered.Count;

            for (var i = 0; i < registeredCount; i++)
            {
                var property = registered[i];

                if (property.Inherits)
                {
                    result.Add(property);
                    visited.Add(property);
                }
            }

            var registeredAttached = GetRegisteredAttached(type);
            var registeredAttachedCount = registeredAttached.Count;

            for (var i = 0; i < registeredAttachedCount; i++)
            {
                var property = registeredAttached[i];

                if (property.Inherits)
                {
                    if (!visited.Contains(property))
                    {
                        result.Add(property);
                    }
                }
            }

            lock (_unregisteringLocker)
            {
                _inheritedCache.Add(type, result);
            }
            
            return result;
        }

        /// <summary>
        /// Gets all <see cref="MjonirProperty"/>s registered on a object.
        /// </summary>
        /// <param name="o">The object.</param>
        /// <returns>A collection of <see cref="MjonirProperty"/> definitions.</returns>
        public IReadOnlyList<MjonirProperty> GetRegistered(MjonirObject o)
        {
            _ = o ?? throw new ArgumentNullException(nameof(o));

            return GetRegistered(o.GetType());
        }

        /// <summary>
        /// Gets a direct property as registered on an object.
        /// </summary>
        /// <param name="o">The object.</param>
        /// <param name="property">The direct property.</param>
        /// <returns>
        /// The registered.
        /// </returns>
        public DirectPropertyBase<T> GetRegisteredDirect<T>(
            MjonirObject o,
            DirectPropertyBase<T> property)
        {
            return (DirectPropertyBase<T>)GetRegisteredDirectUntyped(o, property);
        }

        internal MjonirProperty GetRegisteredDirectUntyped(MjonirObject o, MjonirProperty property)
        {
            return FindRegisteredDirectUntyped(o, property) ??
                   throw new ArgumentException($"Property '{property.Name} not registered on '{o.GetType()}");
        }

        /// <summary>
        /// Finds a registered property on a type by name.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="name">The property name.</param>
        /// <returns>
        /// The registered property or null if no matching property found.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// The property name contains a '.'.
        /// </exception>
        public MjonirProperty? FindRegistered(Type type, string name)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            _ = name ?? throw new ArgumentNullException(nameof(name));

            if (name.Contains('.'))
            {
                throw new InvalidOperationException("Attached properties not supported.");
            }

            var registered = GetRegistered(type);
            var registeredCount = registered.Count;

            for (var i = 0; i < registeredCount; i++)
            {
                MjonirProperty x = registered[i];

                if (x.Name == name)
                {
                    return x;
                }
            }

            return null;
        }

        /// <summary>
        /// Finds a registered property on an object by name.
        /// </summary>
        /// <param name="o">The object.</param>
        /// <param name="name">The property name.</param>
        /// <returns>
        /// The registered property or null if no matching property found.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// The property name contains a '.'.
        /// </exception>
        public MjonirProperty? FindRegistered(MjonirObject o, string name)
        {
            _ = o ?? throw new ArgumentNullException(nameof(o));
            _ = name ?? throw new ArgumentNullException(nameof(name));

            return FindRegistered(o.GetType(), name);
        }

        /// <summary>
        /// Finds a direct property as registered on an object.
        /// </summary>
        /// <param name="o">The object.</param>
        /// <param name="property">The direct property.</param>
        /// <returns>
        /// The registered property or null if no matching property found.
        /// </returns>
        public DirectPropertyBase<T>? FindRegisteredDirect<T>(
            MjonirObject o,
            DirectPropertyBase<T> property)
        {
            return (DirectPropertyBase<T>?)FindRegisteredDirectUntyped(o, property);
        }

        private MjonirProperty? FindRegisteredDirectUntyped(MjonirObject o, MjonirProperty property)
        {
            Debug.Assert(property.IsDirect);

            if (property.OwnerType == o.GetType())
            {
                return property;
            }

            var registeredDirect = GetRegisteredDirect(o.GetType());
            var registeredDirectCount = registeredDirect.Count;

            for (var i = 0; i < registeredDirectCount; i++)
            {
                var p = registeredDirect[i];

                if (p == property)
                {
                    return p;
                }
            }

            return null;
        }

        /// <summary>
        /// Finds a registered property by Id.
        /// </summary>
        /// <param name="id">The property Id.</param>
        /// <returns>The registered property or null if no matching property found.</returns>
        internal MjonirProperty? FindRegistered(int id)
        {
            return _properties.GetValueOrDefault(id);
        }

        /// <summary>
        /// Checks whether a <see cref="MjonirProperty"/> is registered on a type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="property">The property.</param>
        /// <returns>True if the property is registered, otherwise false.</returns>
        public bool IsRegistered(Type type, MjonirProperty property)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            _ = property ?? throw new ArgumentNullException(nameof(property));

            static bool ContainsProperty(IReadOnlyList<MjonirProperty> properties, MjonirProperty property)
            {
                var propertiesCount = properties.Count;

                for (var i = 0; i < propertiesCount; i++)
                {
                    if (properties[i] == property)
                    {
                        return true;
                    }
                }

                return false;
            }

            return ContainsProperty(Instance.GetRegistered(type), property) ||
                   ContainsProperty(Instance.GetRegisteredAttached(type), property);
        }

        /// <summary>
        /// Checks whether a <see cref="MjonirProperty"/> is registered on a object.
        /// </summary>
        /// <param name="o">The object.</param>
        /// <param name="property">The property.</param>
        /// <returns>True if the property is registered, otherwise false.</returns>
        public bool IsRegistered(object o, MjonirProperty property)
        {
            _ = o ?? throw new ArgumentNullException(nameof(o));
            _ = property ?? throw new ArgumentNullException(nameof(property));

            return IsRegistered(o.GetType(), property);
        }

        /// <summary>
        /// Registers a <see cref="MjonirProperty"/> on a type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="property">The property.</param>
        /// <remarks>
        /// You won't usually want to call this method directly, instead use the
        /// <see cref="MjonirProperty.Register{TOwner, TValue}(string, TValue, bool, Data.BindingMode, Func{TValue, bool}, Func{MjonirObject, TValue, TValue}, bool)"/>
        /// method.
        /// </remarks>
        public void Register(Type type, MjonirProperty property)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            _ = property ?? throw new ArgumentNullException(nameof(property));
            lock (_unregisteringLocker)
            {
                if (!_registered.TryGetValue(type, out var inner))
                {
                    inner = new Dictionary<int, MjonirProperty>();
                    inner.Add(property.Id, property);
                    _registered.Add(type, inner);
                }
                else if (!inner.ContainsKey(property.Id))
                {
                    inner.Add(property.Id, property);
                }

                if (property.IsDirect)
                {
                    if (!_direct.TryGetValue(type, out inner))
                    {
                        inner = new Dictionary<int, MjonirProperty>();
                        inner.Add(property.Id, property);
                        _direct.Add(type, inner);
                    }
                    else if (!inner.ContainsKey(property.Id))
                    {
                        inner.Add(property.Id, property);
                    }

                    _directCache.Clear();
                }

                if (!_properties.ContainsKey(property.Id))
                {
                    _properties.Add(property.Id, property);
                }
            
                _registeredCache.Clear();
                _inheritedCache.Clear();
            }
            
        }

        /// <summary>
        /// Registers an attached <see cref="MjonirProperty"/> on a type.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <param name="property">The property.</param>
        /// <remarks>
        /// You won't usually want to call this method directly, instead use the
        /// <see cref="MjonirProperty.RegisterAttached{THost, TValue}(string, Type, TValue, bool, Data.BindingMode, Func{TValue, bool}, Func{MjonirObject, TValue, TValue})"/>
        /// method.
        /// </remarks>
        public void RegisterAttached(Type type, MjonirProperty property)
        {
            _ = type ?? throw new ArgumentNullException(nameof(type));
            _ = property ?? throw new ArgumentNullException(nameof(property));
            
            if (!property.IsAttached)
            {
                throw new InvalidOperationException(
                    "Cannot register a non-attached property as attached.");
            }
            lock (_unregisteringLocker)
            {
                if (!_attached.TryGetValue(type, out var inner))
                {
                    inner = new Dictionary<int, MjonirProperty>();
                    inner.Add(property.Id, property);
                    _attached.Add(type, inner);
                }
                else
                {
                    inner.Add(property.Id, property);
                }
            
                _attachedCache.Clear();
                _inheritedCache.Clear();
            }
           
        }
    }
}
