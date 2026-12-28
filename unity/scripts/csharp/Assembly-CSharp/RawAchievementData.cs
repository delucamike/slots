using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000015")]
public class RawAchievementData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000016")]
	public struct AchievementData
	{
		[Token(Token = "0x400006F")]
		[FieldOffset(Offset = "0x0")]
		public int Level;

		[Token(Token = "0x4000070")]
		[FieldOffset(Offset = "0x8")]
		public TrackerManager.TriggerDefinition TriggerDef;

		[Token(Token = "0x4000071")]
		[FieldOffset(Offset = "0x30")]
		public string RewardId;
	}

	[Serializable]
	[Token(Token = "0x2000017")]
	public class AchievementDictionary : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x2000018")]
		public new class Dictionary : Dictionary<AchievementDictionary>
		{
			[Token(Token = "0x600009E")]
			[Address(RVA = "0x9A3450", Offset = "0x9A3450", VA = "0x9A3450")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x4000072")]
		[FieldOffset(Offset = "0x18")]
		public string Icon;

		[Token(Token = "0x4000073")]
		[FieldOffset(Offset = "0x20")]
		public string Title;

		[Token(Token = "0x4000074")]
		[FieldOffset(Offset = "0x28")]
		public string Description;

		[Token(Token = "0x4000075")]
		[FieldOffset(Offset = "0x30")]
		public List<AchievementData> achievementData;

		[Token(Token = "0x600009D")]
		[Address(RVA = "0x9A35A4", Offset = "0x9A35A4", VA = "0x9A35A4")]
		public AchievementDictionary()
		{
		}
	}

	[Token(Token = "0x400006E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[ReadOnly]
	private AchievementDictionary.Dictionary _achievementData;

	[Token(Token = "0x600009B")]
	[Address(RVA = "0x9A33EC", Offset = "0x9A33EC", VA = "0x9A33EC")]
	public RawAchievementData()
	{
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x9A34A0", Offset = "0x9A34A0", VA = "0x9A34A0")]
	public AchievementDictionary.Dictionary GetAchievementsData()
	{
		return null;
	}
}
