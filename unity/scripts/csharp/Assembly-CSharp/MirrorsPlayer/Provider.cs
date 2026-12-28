using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E8")]
public class Provider
{
	[Token(Token = "0x400258A")]
	[FieldOffset(Offset = "0x10")]
	public string ProviderName;

	[Token(Token = "0x400258B")]
	[FieldOffset(Offset = "0x18")]
	public string ProviderId;

	[Token(Token = "0x60026E3")]
	[Address(RVA = "0xAA95EC", Offset = "0xAA95EC", VA = "0xAA95EC")]
	public Provider()
	{
	}

	[Token(Token = "0x60026E4")]
	[Address(RVA = "0xAA9674", Offset = "0xAA9674", VA = "0xAA9674")]
	public static State FromJson(string json)
	{
		return null;
	}

	[Token(Token = "0x60026E5")]
	[Address(RVA = "0xAA96E8", Offset = "0xAA96E8", VA = "0xAA96E8")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x60026E6")]
	[Address(RVA = "0xAA96F0", Offset = "0xAA96F0", VA = "0xAA96F0")]
	public static string ToJson(Provider provider)
	{
		return null;
	}

	[Token(Token = "0x60026E7")]
	[Address(RVA = "0xAA975C", Offset = "0xAA975C", VA = "0xAA975C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
