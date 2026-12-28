using Il2CppDummyDll;

namespace GameConfiguration;

[Token(Token = "0x2000010")]
public static class ConfigurationKeys
{
	[Token(Token = "0x4000054")]
	[FieldOffset(Offset = "0x0")]
	public static string sXPGainModifierKey;

	[Token(Token = "0x4000055")]
	[FieldOffset(Offset = "0x8")]
	public static string sCollectionXPGainModifierKey;

	[Token(Token = "0x4000056")]
	[FieldOffset(Offset = "0x10")]
	public static string sIAPPricingKey;

	[Token(Token = "0x4000057")]
	[FieldOffset(Offset = "0x18")]
	public static string sRewardsContentKey;

	[Token(Token = "0x4000058")]
	[FieldOffset(Offset = "0x20")]
	public static string sFeatureUnlockState;

	[Token(Token = "0x4000059")]
	[FieldOffset(Offset = "0x28")]
	public static string sPiggyCycleValueModifier;

	[Token(Token = "0x400005A")]
	[FieldOffset(Offset = "0x30")]
	public static string sInitialBetsValueKey;

	[Token(Token = "0x400005B")]
	[FieldOffset(Offset = "0x38")]
	public static string sQualifyingBetsValueKey;
}
