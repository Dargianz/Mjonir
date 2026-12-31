using System.Collections.Generic;
using System.Linq;

namespace Mjonir.Markup.Xaml.XamlIl.Runtime;

/// <summary>
/// Wraps a <see cref="IMjonirXamlIlParentStackProvider"/> into a <see cref="IMjonirXamlIlEagerParentStackProvider"/>,
/// for backwards compatibility.
/// </summary>
internal sealed class XamlIlParentStackProviderWrapper : IMjonirXamlIlEagerParentStackProvider
{
    private readonly IMjonirXamlIlParentStackProvider _provider;

    private IReadOnlyList<object>? _directParentsStack;

    public XamlIlParentStackProviderWrapper(IMjonirXamlIlParentStackProvider provider)
        => _provider = provider;

    public IEnumerable<object> Parents
        => _provider.Parents;

    public IReadOnlyList<object> DirectParentsStack
        => _directParentsStack ??= _provider.Parents.Reverse().ToArray();

    public IMjonirXamlIlEagerParentStackProvider? ParentProvider
        => null;
}
