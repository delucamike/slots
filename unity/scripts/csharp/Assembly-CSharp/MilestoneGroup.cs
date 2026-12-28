using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001F4")]
public class MilestoneGroup
{
	[Token(Token = "0x4000A9A")]
	[FieldOffset(Offset = "0x10")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x82363C", Offset = "0x82363C")]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82363C", Offset = "0x82363C")]
	[SerializeField]
	private bool _giftAwarded;

	[Token(Token = "0x4000A9B")]
	[FieldOffset(Offset = "0x11")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8236AC", Offset = "0x8236AC")]
	[SerializeField]
	public bool _hasParticipated;

	[Token(Token = "0x4000A9C")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8236F8", Offset = "0x8236F8")]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x8236F8", Offset = "0x8236F8")]
	[SerializeField]
	public Dictionary<string, MilestoneCycle> _cycles;

	[Token(Token = "0x17000118")]
	public bool GiftAwarded
	{
		[Token(Token = "0x6000B4A")]
		[Address(RVA = "0x18ACA84", Offset = "0x18ACA84", VA = "0x18ACA84")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B4B")]
		[Address(RVA = "0x18ADC10", Offset = "0x18ADC10", VA = "0x18ADC10")]
		set
		{
		}
	}

	[Token(Token = "0x17000119")]
	public bool HasParticipated
	{
		[Token(Token = "0x6000B4C")]
		[Address(RVA = "0x18ADC08", Offset = "0x18ADC08", VA = "0x18ADC08")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B4D")]
		[Address(RVA = "0x18AD6E0", Offset = "0x18AD6E0", VA = "0x18AD6E0")]
		set
		{
		}
	}

	[Token(Token = "0x1700011A")]
	public IEnumerable<KeyValuePair<string, MilestoneCycle>> Cycles
	{
		[Token(Token = "0x6000B4E")]
		[Address(RVA = "0x18A9270", Offset = "0x18A9270", VA = "0x18A9270")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000B49")]
	[Address(RVA = "0x18B1DBC", Offset = "0x18B1DBC", VA = "0x18B1DBC")]
	public MilestoneGroup(int cyclesNumber)
	{
	}

	[Token(Token = "0x6000B4F")]
	[Address(RVA = "0x18A947C", Offset = "0x18A947C", VA = "0x18A947C")]
	public MilestoneCycle GetCycle(string id)
	{
		return null;
	}

	[Token(Token = "0x6000B50")]
	[Address(RVA = "0x18AD420", Offset = "0x18AD420", VA = "0x18AD420")]
	public MilestoneCycle GetOrAddCycle(string id)
	{
		return null;
	}
}
