using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001F5")]
public class MilestoneCycle
{
	[Token(Token = "0x20001F6")]
	public enum CycleState
	{
		[Token(Token = "0x4000AA0")]
		NotPassed,
		[Token(Token = "0x4000AA1")]
		NotShown,
		[Token(Token = "0x4000AA2")]
		Missed,
		[Token(Token = "0x4000AA3")]
		Completed
	}

	[Token(Token = "0x4000A9D")]
	[FieldOffset(Offset = "0x10")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823768", Offset = "0x823768")]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x823768", Offset = "0x823768")]
	[SerializeField]
	private bool _giftAwarded;

	[Token(Token = "0x4000A9E")]
	[FieldOffset(Offset = "0x14")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8237D8", Offset = "0x8237D8")]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x8237D8", Offset = "0x8237D8")]
	[SerializeField]
	private CycleState _state;

	[Token(Token = "0x1700011B")]
	public bool GiftAwarded
	{
		[Token(Token = "0x6000B52")]
		[Address(RVA = "0x18A6080", Offset = "0x18A6080", VA = "0x18A6080")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B53")]
		[Address(RVA = "0x18A6088", Offset = "0x18A6088", VA = "0x18A6088")]
		set
		{
		}
	}

	[Token(Token = "0x1700011C")]
	public CycleState State
	{
		[Token(Token = "0x6000B54")]
		[Address(RVA = "0x18A6128", Offset = "0x18A6128", VA = "0x18A6128")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0x18A6130", Offset = "0x18A6130", VA = "0x18A6130")]
		set
		{
		}
	}

	[Token(Token = "0x6000B51")]
	[Address(RVA = "0x18A6078", Offset = "0x18A6078", VA = "0x18A6078")]
	public MilestoneCycle()
	{
	}
}
