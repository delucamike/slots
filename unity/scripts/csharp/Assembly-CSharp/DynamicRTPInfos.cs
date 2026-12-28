using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000134")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x81E27C", Offset = "0x81E27C")]
public class DynamicRTPInfos : ScriptableObject
{
	[Token(Token = "0x2000135")]
	public enum Type
	{
		[Token(Token = "0x400054C")]
		FTUE,
		[Token(Token = "0x400054D")]
		Sink,
		[Token(Token = "0x400054E")]
		Promotion,
		[Token(Token = "0x400054F")]
		Increased,
		[Token(Token = "0x4000550")]
		Decreased,
		[Token(Token = "0x4000551")]
		DefaultSubscriber,
		[Token(Token = "0x4000552")]
		Default,
		[Token(Token = "0x4000553")]
		None
	}

	[Serializable]
	[Token(Token = "0x2000136")]
	private class PayoutOverrideParameters
	{
		[Token(Token = "0x4000554")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private int _coolDown;

		[Token(Token = "0x4000555")]
		[FieldOffset(Offset = "0x14")]
		[SerializeField]
		private float _minTriggerOdds;

		[Token(Token = "0x4000556")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private float _maxTriggerOdds;

		[Token(Token = "0x4000557")]
		[FieldOffset(Offset = "0x1C")]
		[SerializeField]
		private float _triggerOddsIncrease;

		[Token(Token = "0x170000A2")]
		public int CoolDown
		{
			[Token(Token = "0x6000603")]
			[Address(RVA = "0x932E40", Offset = "0x932E40", VA = "0x932E40")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6000602")]
		[Address(RVA = "0x932FA8", Offset = "0x932FA8", VA = "0x932FA8")]
		public PayoutOverrideParameters()
		{
		}

		[Token(Token = "0x6000604")]
		[Address(RVA = "0x932F48", Offset = "0x932F48", VA = "0x932F48")]
		public float GetCurrentOdds(long loseStreak)
		{
			return default;
		}
	}

	[Token(Token = "0x4000544")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private TypedPaytableCondition[] _typedConditions;

	[Token(Token = "0x4000545")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private PayoutOverrideParameters _payoutOverrideParameters;

	[Token(Token = "0x4000546")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private SlotPayoutOverride[] _payoutOverrides;

	[Token(Token = "0x4000547")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private PayoutOverrideParameters _FTUEPayoutOverrideParameters;

	[Token(Token = "0x4000548")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private SlotPayoutOverride[] _FTUEPayoutOverrides;

	[NonSerialized]
	[Token(Token = "0x4000549")]
	[FieldOffset(Offset = "0x40")]
	private TypedPaytableCondition[] _sortedConditions;

	[Token(Token = "0x400054A")]
	[FieldOffset(Offset = "0x48")]
	private System.Random _random;

	[Token(Token = "0x170000A1")]
	public int ConditionsCount
	{
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x932B6C", Offset = "0x932B6C", VA = "0x932B6C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60005FB")]
	[Address(RVA = "0x932B04", Offset = "0x932B04", VA = "0x932B04")]
	public DynamicRTPInfos()
	{
	}

	[Token(Token = "0x60005FD")]
	[Address(RVA = "0x932B94", Offset = "0x932B94", VA = "0x932B94")]
	public TypedPaytableCondition GetPaytableCondition(int i)
	{
		return null;
	}

	[Token(Token = "0x60005FE")]
	[Address(RVA = "0x932BE8", Offset = "0x932BE8", VA = "0x932BE8")]
	public TypedPaytableCondition GetPaytableCondition(Type type)
	{
		return null;
	}

	[Token(Token = "0x60005FF")]
	[Address(RVA = "0x932DDC", Offset = "0x932DDC", VA = "0x932DDC")]
	public SlotPayoutOverride GetPayoutOverride(int coolDown, long loseStreak)
	{
		return null;
	}

	[Token(Token = "0x6000600")]
	[Address(RVA = "0x932F34", Offset = "0x932F34", VA = "0x932F34")]
	public SlotPayoutOverride GetFTUEPayoutOverride(long loseStreak)
	{
		return null;
	}

	[Token(Token = "0x6000601")]
	[Address(RVA = "0x932E48", Offset = "0x932E48", VA = "0x932E48")]
	private SlotPayoutOverride GetSlotPayoutOverride(PayoutOverrideParameters parameters, SlotPayoutOverride[] payoutOverrides, long loseStreak)
	{
		return null;
	}
}
