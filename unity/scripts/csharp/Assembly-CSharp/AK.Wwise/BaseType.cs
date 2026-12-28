using System;
using Il2CppDummyDll;

namespace AK.Wwise;

[Serializable]
[Token(Token = "0x20009E8")]
public class BaseType
{
	[Token(Token = "0x4003264")]
	[FieldOffset(Offset = "0x10")]
	public int ID;

	[Token(Token = "0x60046E2")]
	[Address(RVA = "0x197902C", Offset = "0x197902C", VA = "0x197902C")]
	public BaseType()
	{
	}

	[Token(Token = "0x60046E3")]
	[Address(RVA = "0x19797D8", Offset = "0x19797D8", VA = "0x19797D8")]
	protected uint GetID()
	{
		return default;
	}

	[Token(Token = "0x60046E4")]
	[Address(RVA = "0x1979798", Offset = "0x1979798", VA = "0x1979798", Slot = "4")]
	public virtual bool IsValid()
	{
		return default;
	}

	[Token(Token = "0x60046E5")]
	[Address(RVA = "0x19797E0", Offset = "0x19797E0", VA = "0x19797E0")]
	public bool Validate()
	{
		return default;
	}

	[Token(Token = "0x60046E6")]
	[Address(RVA = "0x19798F4", Offset = "0x19798F4", VA = "0x19798F4")]
	protected void Verify(AKRESULT result)
	{
	}
}
