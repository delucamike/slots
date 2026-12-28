using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000137")]
public class TypedPaytableCondition
{
	[Token(Token = "0x4000558")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private DynamicRTPInfos.Type _conditionType;

	[Token(Token = "0x4000559")]
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[AttributeAttribute(Name = "VisibilityAttribute", RVA = "0x81E370", Offset = "0x81E370")]
	private int _losingSpins;

	[Token(Token = "0x400055A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "VisibilityAttribute", RVA = "0x81E3C4", Offset = "0x81E3C4")]
	private long _maxBankAccount;

	[Token(Token = "0x400055B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[AttributeAttribute(Name = "VisibilityAttribute", RVA = "0x81E418", Offset = "0x81E418")]
	private int _levelRequirement;

	[Token(Token = "0x170000A3")]
	public DynamicRTPInfos.Type ConditionType
	{
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x8D95FC", Offset = "0x8D95FC", VA = "0x8D95FC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000605")]
	[Address(RVA = "0x8D95F4", Offset = "0x8D95F4", VA = "0x8D95F4")]
	public TypedPaytableCondition()
	{
	}

	[Token(Token = "0x6000607")]
	[Address(RVA = "0x8D9604", Offset = "0x8D9604", VA = "0x8D9604")]
	public IDynamicPaytableParameters GetParameters()
	{
		return null;
	}
}
