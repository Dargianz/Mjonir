using System;
using System.Reflection;

namespace Mjonir.Data.Core.Parsers;

/// <summary>
/// Stores reflection members used by <see cref="BindingExpressionVisitor{TIn}"/> outside of the
/// generic class to avoid duplication for each generic instantiation.
/// </summary>
internal static class BindingExpressionVisitorMembers
{
    static BindingExpressionVisitorMembers()
    {
        MjonirObjectIndexer = typeof(MjonirObject).GetProperty(CommonPropertyNames.IndexerName, [typeof(MjonirProperty)])!;
        CreateDelegateMethod = typeof(MethodInfo).GetMethod(nameof(MethodInfo.CreateDelegate), [typeof(Type), typeof(object)])!;
    }

    public static readonly PropertyInfo MjonirObjectIndexer;
    public static readonly MethodInfo CreateDelegateMethod;
}
