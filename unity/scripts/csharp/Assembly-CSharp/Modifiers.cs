using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x20001ED")]
public class Modifiers
{
	[Token(Token = "0x20001EE")]
	public enum Multiplier
	{
		[Token(Token = "0x4000A6A")]
		BonusGameChance,
		[Token(Token = "0x4000A6B")]
		BonusGameCoins,
		[Token(Token = "0x4000A6C")]
		BonusWheelChance,
		[Token(Token = "0x4000A6D")]
		BonusWheelCoins,
		[Token(Token = "0x4000A6E")]
		CharmFragmentGain,
		[Token(Token = "0x4000A6F")]
		FreeSpinsChance,
		[Token(Token = "0x4000A70")]
		FreeSpinsCoins,
		[Token(Token = "0x4000A71")]
		IAPCoins,
		[Token(Token = "0x4000A72")]
		JackpotsChance,
		[Token(Token = "0x4000A73")]
		JackpotsCoins,
		[Token(Token = "0x4000A74")]
		LoyaltyGain,
		[Token(Token = "0x4000A75")]
		Payout,
		[Token(Token = "0x4000A76")]
		ReturnBonusDuration,
		[Token(Token = "0x4000A77")]
		ReturnBonusCoins,
		[Token(Token = "0x4000A78")]
		WhatsInTheBoxChance,
		[Token(Token = "0x4000A79")]
		WhatsInTheBoxCoins,
		[Token(Token = "0x4000A7A")]
		XPGain,
		[Token(Token = "0x4000A7B")]
		BigWin
	}

	[Token(Token = "0x4000A65")]
	[FieldOffset(Offset = "0x10")]
	public float[] Multipliers;

	[Token(Token = "0x4000A66")]
	[FieldOffset(Offset = "0x18")]
	private int _loyaltyLevel;

	[Token(Token = "0x4000A67")]
	[FieldOffset(Offset = "0x1C")]
	private int _wildBurstExtra;

	[Token(Token = "0x4000A68")]
	[FieldOffset(Offset = "0x20")]
	private int _wildReelsExtra;

	[Token(Token = "0x170000FF")]
	public int LoyaltyLevel
	{
		[Token(Token = "0x6000AE6")]
		[Address(RVA = "0xACFEFC", Offset = "0xACFEFC", VA = "0xACFEFC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AE7")]
		[Address(RVA = "0xACFF10", Offset = "0xACFF10", VA = "0xACFF10")]
		set
		{
		}
	}

	[Token(Token = "0x17000100")]
	public int WildBurstExtra
	{
		[Token(Token = "0x6000AE8")]
		[Address(RVA = "0xACFF18", Offset = "0xACFF18", VA = "0xACFF18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AE9")]
		[Address(RVA = "0xACFF2C", Offset = "0xACFF2C", VA = "0xACFF2C")]
		set
		{
		}
	}

	[Token(Token = "0x17000101")]
	public int WildReelsExtra
	{
		[Token(Token = "0x6000AEA")]
		[Address(RVA = "0xACFF34", Offset = "0xACFF34", VA = "0xACFF34")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000AEB")]
		[Address(RVA = "0xACFF48", Offset = "0xACFF48", VA = "0xACFF48")]
		set
		{
		}
	}

	[Token(Token = "0x6000AE5")]
	[Address(RVA = "0xACFE04", Offset = "0xACFE04", VA = "0xACFE04")]
	public Modifiers()
	{
	}

	[Token(Token = "0x6000AEC")]
	[Address(RVA = "0xACFF50", Offset = "0xACFF50", VA = "0xACFF50")]
	public float GetMultiplier(Multiplier modifier)
	{
		return default;
	}
}
