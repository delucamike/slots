using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000CC")]
public class MilestoneEventData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000CD")]
	public class MilestoneEventDictionaryValue : SerializedDictionary.Data<string, MilestoneEventDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000CE")]
		public new class Dictionary : Dictionary<MilestoneEventDictionaryValue>
		{
			[Token(Token = "0x6000522")]
			[Address(RVA = "0x18A7A74", Offset = "0x18A7A74", VA = "0x18A7A74")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6000521")]
		[Address(RVA = "0x18A7D38", Offset = "0x18A7D38", VA = "0x18A7D38")]
		public MilestoneEventDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000CF")]
	public struct MilestoneEventDefinition
	{
		[Token(Token = "0x4000431")]
		[FieldOffset(Offset = "0x0")]
		public string[] StepsId;

		[Token(Token = "0x6000523")]
		[Address(RVA = "0x18A7CB0", Offset = "0x18A7CB0", VA = "0x18A7CB0")]
		public bool IsLastGroup(string groupId)
		{
			return default;
		}
	}

	[Token(Token = "0x4000430")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private MilestoneEventDictionaryValue.Dictionary _milestoneGroupDefinitions;

	[Token(Token = "0x600051F")]
	[Address(RVA = "0x18A7A10", Offset = "0x18A7A10", VA = "0x18A7A10")]
	public MilestoneEventData()
	{
	}

	[Token(Token = "0x6000520")]
	[Address(RVA = "0x18A7AC4", Offset = "0x18A7AC4", VA = "0x18A7AC4")]
	public bool TryGetMilestone(string milestoneId, out MilestoneEventDefinition steps)
	{
		return default;
	}
}
