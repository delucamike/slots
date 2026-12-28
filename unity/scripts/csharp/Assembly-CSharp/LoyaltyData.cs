using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000C4")]
public class LoyaltyData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000C5")]
	public struct LoyaltyInfo
	{
		[Token(Token = "0x4000417")]
		[FieldOffset(Offset = "0x0")]
		public string Icon;

		[Token(Token = "0x4000418")]
		[FieldOffset(Offset = "0x8")]
		public string Title;

		[Token(Token = "0x4000419")]
		[FieldOffset(Offset = "0x10")]
		public string Description;

		[Token(Token = "0x400041A")]
		[FieldOffset(Offset = "0x18")]
		public int Tier;

		[Token(Token = "0x400041B")]
		[FieldOffset(Offset = "0x20")]
		public long TotalPoints;

		[Token(Token = "0x400041C")]
		[FieldOffset(Offset = "0x28")]
		public float GiftCoinsModifier;

		[Token(Token = "0x400041D")]
		[FieldOffset(Offset = "0x2C")]
		public bool ExclusiveSlots;

		[Token(Token = "0x400041E")]
		[FieldOffset(Offset = "0x2D")]
		public bool EarlyAccess;

		[Token(Token = "0x400041F")]
		[FieldOffset(Offset = "0x2E")]
		public bool AccountManager;

		[Token(Token = "0x4000420")]
		[FieldOffset(Offset = "0x30")]
		public string RewardId;

		[Token(Token = "0x4000421")]
		[FieldOffset(Offset = "0x38")]
		public string DailyRewardId;

		[Token(Token = "0x4000422")]
		[FieldOffset(Offset = "0x40")]
		public long ReturnBonus;

		[Token(Token = "0x4000423")]
		[FieldOffset(Offset = "0x48")]
		public long LegacyPoints;
	}

	[Token(Token = "0x4000416")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[ReadOnly]
	private List<LoyaltyInfo> _loyaltyDatas;

	[Token(Token = "0x17000084")]
	public int MaxLoyaltyData
	{
		[Token(Token = "0x6000511")]
		[Address(RVA = "0x1938A48", Offset = "0x1938A48", VA = "0x1938A48")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000085")]
	public List<LoyaltyInfo> LoyaltyDatas
	{
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x1938B50", Offset = "0x1938B50", VA = "0x1938B50")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000510")]
	[Address(RVA = "0x19389D8", Offset = "0x19389D8", VA = "0x19389D8")]
	public LoyaltyData()
	{
	}

	[Token(Token = "0x6000512")]
	[Address(RVA = "0x1938AA4", Offset = "0x1938AA4", VA = "0x1938AA4")]
	public int GetLevelFromPoints(long points, bool legacy = false)
	{
		return default;
	}

	[Token(Token = "0x6000513")]
	[Address(RVA = "0x1938924", Offset = "0x1938924", VA = "0x1938924")]
	public LoyaltyInfo GetLoyaltyData(int level)
	{
		return default;
	}
}
