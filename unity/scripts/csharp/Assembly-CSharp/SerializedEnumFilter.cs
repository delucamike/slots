using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000533")]
public class SerializedEnumFilter : SerializedIntFilter
{
	[Token(Token = "0x6001FAC")]
	[Address(RVA = "0x96C8A4", Offset = "0x96C8A4", VA = "0x96C8A4")]
	public SerializedEnumFilter()
	{
	}

	[Token(Token = "0x6001FAD")]
	public bool Validate<T>(T value, bool valueIfDisable = true) where T : struct, IFormattable, IConvertible, IComparable
	{
		return default;
	}
}
