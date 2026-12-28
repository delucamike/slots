using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000D0")]
public class MilestoneEventGroupsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000D1")]
	public class MilestoneGroupDictionaryValue : SerializedDictionary.Data<string, MilestoneGroupDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000D2")]
		public new class Dictionary : Dictionary<MilestoneGroupDictionaryValue>
		{
			[Token(Token = "0x6000528")]
			[Address(RVA = "0x18A7DEC", Offset = "0x18A7DEC", VA = "0x18A7DEC")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6000527")]
		[Address(RVA = "0x18A8144", Offset = "0x18A8144", VA = "0x18A8144")]
		public MilestoneGroupDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000D3")]
	public struct MilestoneGroupDefinition
	{
		[Token(Token = "0x4000433")]
		[FieldOffset(Offset = "0x0")]
		public string Title;

		[Token(Token = "0x4000434")]
		[FieldOffset(Offset = "0x8")]
		public string[] CyclesId;

		[Token(Token = "0x4000435")]
		[FieldOffset(Offset = "0x10")]
		public int GroupRewardCycleIndex;

		[Token(Token = "0x4000436")]
		[FieldOffset(Offset = "0x18")]
		public string RewardId;

		[Token(Token = "0x4000437")]
		[FieldOffset(Offset = "0x20")]
		public int Cooldown;

		[Token(Token = "0x4000438")]
		[FieldOffset(Offset = "0x28")]
		public string GroupRewardIcon;

		[Token(Token = "0x6000529")]
		[Address(RVA = "0x18A813C", Offset = "0x18A813C", VA = "0x18A813C")]
		public long GetTotalWeeklyReward()
		{
			return default;
		}
	}

	[Token(Token = "0x4000432")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private MilestoneGroupDictionaryValue.Dictionary _milestoneGroupDefinitons;

	[Token(Token = "0x17000087")]
	public MilestoneGroupDictionaryValue.Dictionary MilestoneGroups
	{
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x18A7E3C", Offset = "0x18A7E3C", VA = "0x18A7E3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000524")]
	[Address(RVA = "0x18A7D88", Offset = "0x18A7D88", VA = "0x18A7D88")]
	public MilestoneEventGroupsData()
	{
	}

	[Token(Token = "0x6000526")]
	[Address(RVA = "0x18A7E44", Offset = "0x18A7E44", VA = "0x18A7E44")]
	public bool TryGetGroup(string groupId, out MilestoneGroupDefinition group)
	{
		return default;
	}
}
