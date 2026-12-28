using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000C8")]
public class MilestoneEventCycleData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000C9")]
	public class MilestoneCycleDictionaryValue : SerializedDictionary.Data<string, MilestoneCycleDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000CA")]
		public new class Dictionary : Dictionary<MilestoneCycleDictionaryValue>
		{
			[Token(Token = "0x600051E")]
			[Address(RVA = "0x18A6508", Offset = "0x18A6508", VA = "0x18A6508")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600051D")]
		[Address(RVA = "0x18A665C", Offset = "0x18A665C", VA = "0x18A665C")]
		public MilestoneCycleDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000CB")]
	public struct MilestoneCycleDefinition
	{
		[Token(Token = "0x400042A")]
		[FieldOffset(Offset = "0x0")]
		public string Title;

		[Token(Token = "0x400042B")]
		[FieldOffset(Offset = "0x8")]
		public string Tooltip;

		[Token(Token = "0x400042C")]
		[FieldOffset(Offset = "0x10")]
		public int Duration;

		[Token(Token = "0x400042D")]
		[FieldOffset(Offset = "0x14")]
		public int Cooldown;

		[Token(Token = "0x400042E")]
		[FieldOffset(Offset = "0x18")]
		public string[] ChallengeIds;

		[Token(Token = "0x400042F")]
		[FieldOffset(Offset = "0x20")]
		public float[] RewardFractions;
	}

	[Token(Token = "0x4000429")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private MilestoneCycleDictionaryValue.Dictionary _cyclesDefinitions;

	[Token(Token = "0x600051B")]
	[Address(RVA = "0x18A64A4", Offset = "0x18A64A4", VA = "0x18A64A4")]
	public MilestoneEventCycleData()
	{
	}

	[Token(Token = "0x600051C")]
	[Address(RVA = "0x18A6558", Offset = "0x18A6558", VA = "0x18A6558")]
	public bool TryGetCycle(string cycleId, out MilestoneCycleDefinition cycle)
	{
		return default;
	}
}
