using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000534")]
public class SerializedStringFilter : SerializedFilter<string>
{
	[Token(Token = "0x6001FAE")]
	[Address(RVA = "0x97665C", Offset = "0x97665C", VA = "0x97665C")]
	public SerializedStringFilter()
	{
	}

	[Token(Token = "0x6001FAF")]
	[Address(RVA = "0x9766AC", Offset = "0x9766AC", VA = "0x9766AC", Slot = "10")]
	protected override bool ValidateIsEqualTo(string value)
	{
		return default;
	}

	[Token(Token = "0x6001FB0")]
	[Address(RVA = "0x97672C", Offset = "0x97672C", VA = "0x97672C", Slot = "5")]
	protected override bool ValidateIsNotEqualTo(string value)
	{
		return default;
	}

	[Token(Token = "0x6001FB1")]
	[Address(RVA = "0x9767AC", Offset = "0x9767AC", VA = "0x9767AC", Slot = "11")]
	protected override bool ValidateIsNotIn(string value)
	{
		return default;
	}

	[Token(Token = "0x6001FB2")]
	[Address(RVA = "0x9768B8", Offset = "0x9768B8", VA = "0x9768B8", Slot = "12")]
	protected override bool ValidateIsIn(string value)
	{
		return default;
	}
}
