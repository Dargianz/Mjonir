using System;
using Mjonir.Generators.Common;
using Mjonir.Generators.Common.Domain;
using Mjonir.Generators.NameGenerator;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Mjonir.Generators;

// When update these enum values, don't forget to update Mjonir.Generators.props.
internal enum BuildProperties
{
    MjonirNameGeneratorIsEnabled = 0,
    MjonirNameGeneratorBehavior = 1,
    MjonirNameGeneratorDefaultFieldModifier = 2,
    MjonirNameGeneratorFilterByPath = 3,
    MjonirNameGeneratorFilterByNamespace = 4,
    MjonirNameGeneratorViewFileNamingStrategy = 5,
    MjonirNameGeneratorAttachDevTools = 6,
    MjonirPropertyGeneratorIsEnabled = 7,
    // TODO add other generators properties here.
}

internal record GeneratorOptions
{
    public GeneratorOptions(AnalyzerConfigOptions options)
    {
        MjonirNameGeneratorIsEnabled = GetBoolProperty(
            options,
            BuildProperties.MjonirNameGeneratorIsEnabled,
            true);
        MjonirNameGeneratorBehavior = GetEnumProperty(
            options,
            BuildProperties.MjonirNameGeneratorBehavior,
            Behavior.InitializeComponent);
        MjonirNameGeneratorClassFieldModifier = GetEnumProperty(
            options,
            BuildProperties.MjonirNameGeneratorDefaultFieldModifier,
            NamedFieldModifier.Internal);
        MjonirNameGeneratorViewFileNamingStrategy = GetEnumProperty(
            options,
            BuildProperties.MjonirNameGeneratorViewFileNamingStrategy,
            ViewFileNamingStrategy.NamespaceAndClassName);
        MjonirNameGeneratorFilterByPath = new GlobPatternGroup(GetStringArrayProperty(
            options,
            BuildProperties.MjonirNameGeneratorFilterByPath,
            "*"));
        MjonirNameGeneratorFilterByNamespace = new GlobPatternGroup(GetStringArrayProperty(
            options,
            BuildProperties.MjonirNameGeneratorFilterByNamespace,
            "*"));
        MjonirNameGeneratorAttachDevTools = GetBoolProperty(
            options,
            BuildProperties.MjonirNameGeneratorAttachDevTools,
            true);
        MjonirPropertyGeneratorIsEnabled = GetBoolProperty(
            options,
            BuildProperties.MjonirPropertyGeneratorIsEnabled,
            true);
    }

    public bool MjonirNameGeneratorIsEnabled { get; }

    public Behavior MjonirNameGeneratorBehavior { get; }

    public NamedFieldModifier MjonirNameGeneratorClassFieldModifier { get; }

    public ViewFileNamingStrategy MjonirNameGeneratorViewFileNamingStrategy { get; }

    public IGlobPattern MjonirNameGeneratorFilterByPath { get; }

    public IGlobPattern MjonirNameGeneratorFilterByNamespace { get; }

    public bool MjonirNameGeneratorAttachDevTools { get; }

    public bool MjonirPropertyGeneratorIsEnabled { get; }

    private static string[] GetStringArrayProperty(AnalyzerConfigOptions options, BuildProperties name, string defaultValue)
    {
        var key = name.ToString();
        var value = options.GetMsBuildProperty(key, defaultValue);
        return value.Contains(";") ? value.Split(';') : [value];
    }

    private static TEnum GetEnumProperty<TEnum>(AnalyzerConfigOptions options, BuildProperties name, TEnum defaultValue) where TEnum : struct
    {
        var key = name.ToString();
        var value = options.GetMsBuildProperty(key, defaultValue.ToString());
        return Enum.TryParse(value, true, out TEnum behavior) ? behavior : defaultValue;
    }

    private static bool GetBoolProperty(AnalyzerConfigOptions options, BuildProperties name, bool defaultValue)
    {
        var key = name.ToString();
        var value = options.GetMsBuildProperty(key, defaultValue.ToString());
        return bool.TryParse(value, out var result) ? result : defaultValue;
    }
}
