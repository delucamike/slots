using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000ED")]
public class RewardsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000EE")]
	public class IntDictionaryValue : SerializedDictionary.Data<string, int>
	{
		[Serializable]
		[Token(Token = "0x20000EF")]
		public new class Dictionary : Dictionary<IntDictionaryValue>
		{
			[Token(Token = "0x6000557")]
			[Address(RVA = "0xA2D6D8", Offset = "0xA2D6D8", VA = "0xA2D6D8")]
			public Dictionary()
			{
			}

			[Token(Token = "0x6000558")]
			[Address(RVA = "0xA2D728", Offset = "0xA2D728", VA = "0xA2D728", Slot = "0")]
			public override bool Equals(object obj)
			{
				return default;
			}

			[Token(Token = "0x6000559")]
			[Address(RVA = "0xA2D7FC", Offset = "0xA2D7FC", VA = "0xA2D7FC", Slot = "2")]
			public override int GetHashCode()
			{
				return default;
			}
		}

		[Token(Token = "0x6000556")]
		[Address(RVA = "0xA2D688", Offset = "0xA2D688", VA = "0xA2D688")]
		public IntDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000F0")]
	public class RewardsDefinitionDictionaryValue : SerializedDictionary.Data<string, RewardDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000F1")]
		public new class Dictionary : Dictionary<RewardsDefinitionDictionaryValue>
		{
			[Token(Token = "0x600055B")]
			[Address(RVA = "0xA2D630", Offset = "0xA2D630", VA = "0xA2D630")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600055A")]
		[Address(RVA = "0xA2DB24", Offset = "0xA2DB24", VA = "0xA2DB24")]
		public RewardsDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000F2")]
	public class RewardDefinition
	{
		[Token(Token = "0x400049B")]
		[FieldOffset(Offset = "0x10")]
		public bool IsPremium;

		[Token(Token = "0x400049C")]
		[FieldOffset(Offset = "0x18")]
		public long CoinsReward;

		[Token(Token = "0x400049D")]
		[FieldOffset(Offset = "0x20")]
		public long LoyaltyPoints;

		[Token(Token = "0x400049E")]
		[FieldOffset(Offset = "0x28")]
		public string[] Event;

		[Token(Token = "0x400049F")]
		[FieldOffset(Offset = "0x30")]
		public string FreebiePackId;

		[Token(Token = "0x40004A0")]
		[FieldOffset(Offset = "0x38")]
		public string PickerId;

		[Token(Token = "0x40004A1")]
		[FieldOffset(Offset = "0x40")]
		public float RewardsRatio;

		[Token(Token = "0x40004A2")]
		[FieldOffset(Offset = "0x48")]
		public long EllenPoints;

		[Token(Token = "0x600055C")]
		[Address(RVA = "0xA28CC0", Offset = "0xA28CC0", VA = "0xA28CC0")]
		public RewardDefinition()
		{
		}

		[Token(Token = "0x600055D")]
		[Address(RVA = "0xA28BD4", Offset = "0xA28BD4", VA = "0xA28BD4")]
		public RewardDefinition(RewardDefinition reference)
		{
		}

		[Token(Token = "0x600055E")]
		[Address(RVA = "0xA2D804", Offset = "0xA2D804", VA = "0xA2D804", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default;
		}

		[Token(Token = "0x600055F")]
		[Address(RVA = "0xA2DA5C", Offset = "0xA2DA5C", VA = "0xA2DA5C", Slot = "2")]
		public override int GetHashCode()
		{
			return default;
		}
	}

	[Token(Token = "0x400049A")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private RewardsDefinitionDictionaryValue.Dictionary _rewardDefinitions;

	[Token(Token = "0x1700008B")]
	public RewardsDefinitionDictionaryValue.Dictionary RewardDefinitions
	{
		[Token(Token = "0x6000555")]
		[Address(RVA = "0xA2D680", Offset = "0xA2D680", VA = "0xA2D680")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0xA2D5CC", Offset = "0xA2D5CC", VA = "0xA2D5CC")]
	public RewardsData()
	{
	}
}
