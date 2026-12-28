using System;
using System.Text.RegularExpressions;
using Il2CppDummyDll;

namespace IGT.Game.Core.Communication.Foundation;

[Token(Token = "0x200084E")]
public static class Utility
{
	[Token(Token = "0x4002A6A")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Regex RgxCriticalDataName;

	[Token(Token = "0x6003157")]
	[Address(RVA = "0x9C8858", Offset = "0x9C8858", VA = "0x9C8858")]
	public static bool ValidateCriticalDataName(string name)
	{
		return default;
	}

	[Token(Token = "0x6003158")]
	[Address(RVA = "0x9C88D8", Offset = "0x9C88D8", VA = "0x9C88D8")]
	public static long ConvertToCredits(long valueInBaseDenom, long gameDenomination)
	{
		return default;
	}

	[Token(Token = "0x6003159")]
	[Address(RVA = "0x9C89CC", Offset = "0x9C89CC", VA = "0x9C89CC")]
	public static long ConvertToCredits(long valueInBaseDenom, long gameDenomination, bool roundedUp)
	{
		return default;
	}

	[Token(Token = "0x600315A")]
	[Address(RVA = "0x9C8B14", Offset = "0x9C8B14", VA = "0x9C8B14")]
	public static long ConvertToCents(long valueInCredits, long gameDenomination)
	{
		return default;
	}

	[Token(Token = "0x600315B")]
	[Address(RVA = "0x9C8BC4", Offset = "0x9C8BC4", VA = "0x9C8BC4")]
	public static string UniformSlashes(string path)
	{
		return null;
	}

	[Token(Token = "0x600315C")]
	[Address(RVA = "0x9C8BE8", Offset = "0x9C8BE8", VA = "0x9C8BE8")]
	public static string GetHistoryStepPath(int historyStep)
	{
		return null;
	}

	[Token(Token = "0x600315D")]
	public static TEnum ConvertEnum<TEnum>(this object value) where TEnum : struct, IConvertible
	{
		//IL_0002: Expected VT, but got Obj
		return (TEnum)null;
	}
}
