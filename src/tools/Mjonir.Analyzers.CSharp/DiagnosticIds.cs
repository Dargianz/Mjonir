namespace Mjonir.Analyzers;

public static class DiagnosticIds
{
    public const string OnPropertyChangedOverride = "AVA2001";
    public const string Bitmap = "AVA2002";
    public const string ApplicationLifetimeCast = "AVA2003";
    // Mjonir property diagnostics.
    public const string MjonirPropertyAssociatedProperty = "AVP0001";
    public const string MjonirPropertyInappropriateAssignment = "AVP1000";
    public const string MjonirPropertyInappropriateRegistration = "AVP1001";
    public const string MjonirPropertyOwnedByGenericType = "AVP1002";
    public const string MjonirPropertyOwnerDoesNotMatchOuterType = "AVP1010";
    public const string MjonirPropertyUnexpectedAccess = "AVP1011";
    public const string MjonirPropertySettingOwnStyledValue = "AVP1012";
    public const string MjonirPropertySuperfluousAddOwnerCall = "AVP1013";
    public const string MjonirPropertyDuplicateName = "AVP1020";
    public const string MjonirPropertyAmbiguousName = "AVP1021";
    public const string MjonirPropertyNameMismatch = "AVP1022";
    public const string MjonirPropertyAccessorSideEffects = "AVP1030";
    public const string MjonirPropertyMissingAccessor = "AVP1031";
    public const string MjonirPropertyInconsistentAccessibility = "AVP1032";
    public const string MjonirPropertyTypeMismatch = "AVP1040";

    // Property source generator diagnostics.
    public const string GeneratedPropertyOwnerNotMjonirObject = "AVP2001";
    public const string GeneratedPropertyConflictingArguments = "AVP2002";
    public const string GeneratedPropertyIncompatibleConstant = "AVP2003";
    public const string GeneratedPropertyAddOwnerSourceMissing = "AVP2004";
    public const string GeneratedPropertyInvalidAttachedShape = "AVP2005";
    public const string GeneratedPropertyUnboundCallback = "AVP2006";
    public const string GeneratedPropertyNotPartial = "AVP2007";
    public const string GeneratedPropertyInvalidShape = "AVP2008";
    public const string GeneratedPropertyNameSuffix = "AVP2100";
    public const string GeneratedPropertyStyledNonPublicSetter = "AVP2101";
    public const string GeneratedPropertyConvertible = "AVP2102";
}
