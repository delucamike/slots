using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000121")]
public class XPProgressionData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000122")]
	public struct LevelingDefinition
	{
		[Token(Token = "0x4000523")]
		[FieldOffset(Offset = "0x0")]
		public int Level;

		[Token(Token = "0x4000524")]
		[FieldOffset(Offset = "0x8")]
		public long XPRequired;

		[Token(Token = "0x4000525")]
		[FieldOffset(Offset = "0x10")]
		public long LegacyXPRequired;

		[Token(Token = "0x4000526")]
		[FieldOffset(Offset = "0x18")]
		public long MaxBet;

		[Token(Token = "0x4000527")]
		[FieldOffset(Offset = "0x20")]
		public long DailyBonus;

		[Token(Token = "0x4000528")]
		[FieldOffset(Offset = "0x28")]
		public float IAPMultiplier;

		[Token(Token = "0x4000529")]
		[FieldOffset(Offset = "0x30")]
		public string RewardID;

		[Token(Token = "0x400052A")]
		[FieldOffset(Offset = "0x38")]
		public long PiggyCycleValue;

		[Token(Token = "0x400052B")]
		[FieldOffset(Offset = "0x40")]
		public long PiggyCapValue;

		[Token(Token = "0x400052C")]
		[FieldOffset(Offset = "0x48")]
		public bool ShowMaxBetReward;
	}

	[Token(Token = "0x4000522")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private List<LevelingDefinition> _levelingDefinitions;

	[Token(Token = "0x17000098")]
	public List<LevelingDefinition> LevelingDefinitions
	{
		[Token(Token = "0x60005C1")]
		[Address(RVA = "0x1768890", Offset = "0x1768890", VA = "0x1768890")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000099")]
	public int MaxLevel
	{
		[Token(Token = "0x60005C3")]
		[Address(RVA = "0x17689D4", Offset = "0x17689D4", VA = "0x17689D4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60005C0")]
	[Address(RVA = "0x1768820", Offset = "0x1768820", VA = "0x1768820")]
	public XPProgressionData()
	{
	}

	[Token(Token = "0x60005C2")]
	[Address(RVA = "0x1768898", Offset = "0x1768898", VA = "0x1768898")]
	public int GetLevelFromXp(long xp, bool legacy = false)
	{
		return default;
	}

	[Token(Token = "0x60005C4")]
	[Address(RVA = "0x1768944", Offset = "0x1768944", VA = "0x1768944")]
	public LevelingDefinition GetLevelDefinition(int level)
	{
		return default;
	}
}
