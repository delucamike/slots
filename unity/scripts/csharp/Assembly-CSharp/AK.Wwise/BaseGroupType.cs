using System;
using Il2CppDummyDll;

namespace AK.Wwise;

[Serializable]
[Token(Token = "0x20009E9")]
public class BaseGroupType : BaseType
{
	[Token(Token = "0x4003265")]
	[FieldOffset(Offset = "0x14")]
	public int groupID;

	[Token(Token = "0x60046E7")]
	[Address(RVA = "0x19797A8", Offset = "0x19797A8", VA = "0x19797A8")]
	public BaseGroupType()
	{
	}

	[Token(Token = "0x60046E8")]
	[Address(RVA = "0x19797B0", Offset = "0x19797B0", VA = "0x19797B0")]
	protected uint GetGroupID()
	{
		return default;
	}

	[Token(Token = "0x60046E9")]
	[Address(RVA = "0x19797B8", Offset = "0x19797B8", VA = "0x19797B8", Slot = "4")]
	public override bool IsValid()
	{
		return default;
	}
}
