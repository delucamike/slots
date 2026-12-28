using System;
using System.Collections.Generic;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000E6")]
public class PopupData : DesignDataHandler
{
	[Token(Token = "0x20000E7")]
	public enum PopupType
	{
		[Token(Token = "0x400045D")]
		None,
		[Token(Token = "0x400045E")]
		Event,
		[Token(Token = "0x400045F")]
		IAP_Unique,
		[Token(Token = "0x4000460")]
		IAP_Multiple,
		[Token(Token = "0x4000461")]
		OutOfCoins_Collect,
		[Token(Token = "0x4000462")]
		OutOfCoins_Cooldown,
		[Token(Token = "0x4000463")]
		LevelUp,
		[Token(Token = "0x4000464")]
		SlotUnlock,
		[Token(Token = "0x4000465")]
		LoyaltyLevelUp,
		[Token(Token = "0x4000466")]
		CollectionsUnlock,
		[Token(Token = "0x4000467")]
		Sweepstakes,
		[Token(Token = "0x4000468")]
		NotificationPanel,
		[Token(Token = "0x4000469")]
		MilestoneEvent,
		[Token(Token = "0x400046A")]
		MilestoneEventFull,
		[Token(Token = "0x400046B")]
		MilestoneEventCycleReward,
		[Token(Token = "0x400046C")]
		Toaster,
		[Token(Token = "0x400046D")]
		DailyChallenges,
		[Token(Token = "0x400046E")]
		SlotUnlockLoyaltyWorld,
		[Token(Token = "0x400046F")]
		FBLike,
		[Token(Token = "0x4000470")]
		FBConnect,
		[Token(Token = "0x4000471")]
		Subscription,
		[Token(Token = "0x4000472")]
		TournamentEvent,
		[Token(Token = "0x4000473")]
		ChallengeEvent_HotMega,
		[Token(Token = "0x4000474")]
		ChallengeEvent_SneakPeek,
		[Token(Token = "0x4000475")]
		ChallengeEvent_PartyXP,
		[Token(Token = "0x4000476")]
		Helpshift,
		[Token(Token = "0x4000477")]
		Info,
		[Token(Token = "0x4000478")]
		IAP_Unique_Default_1,
		[Token(Token = "0x4000479")]
		IAP_Unique_Default_2,
		[Token(Token = "0x400047A")]
		IAP_Unique_Default_3,
		[Token(Token = "0x400047B")]
		IAP_Multiple_2Packs_1,
		[Token(Token = "0x400047C")]
		IAP_Multiple_3Packs_1,
		[Token(Token = "0x400047D")]
		IAP_SlotAccess_1,
		[Token(Token = "0x400047E")]
		IAP_Unique_TGIF_1,
		[Token(Token = "0x400047F")]
		IAP_Bundle_1,
		[Token(Token = "0x4000480")]
		TournamentWin,
		[Token(Token = "0x4000481")]
		InfoLarge,
		[Token(Token = "0x4000482")]
		IAP_LimitedQuantity_1,
		[Token(Token = "0x4000483")]
		WatchAndWin,
		[Token(Token = "0x4000484")]
		IAP_LoyaltyTier_1,
		[Token(Token = "0x4000485")]
		MinigameEvent_GRWT,
		[Token(Token = "0x4000486")]
		ChallengeEvent_BreakTheBank,
		[Token(Token = "0x4000487")]
		FullScreenImage,
		[Token(Token = "0x4000488")]
		SweepstakeContest,
		[Token(Token = "0x4000489")]
		ReturnBonus
	}

	[Serializable]
	[Token(Token = "0x20000E8")]
	public class PopupDefinitionDictionaryValue : SerializedDictionary.Data<string, PopupDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000E9")]
		public new class Dictionary : Dictionary<PopupDefinitionDictionaryValue>
		{
			[Token(Token = "0x600054E")]
			[Address(RVA = "0x98B5AC", Offset = "0x98B5AC", VA = "0x98B5AC")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600054D")]
		[Address(RVA = "0x98BE28", Offset = "0x98BE28", VA = "0x98BE28")]
		public PopupDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000EA")]
	public struct PopupDefinition
	{
		[Token(Token = "0x400048A")]
		[FieldOffset(Offset = "0x0")]
		public PopupType Type;

		[Token(Token = "0x400048B")]
		[FieldOffset(Offset = "0x8")]
		public string Title;

		[Token(Token = "0x400048C")]
		[FieldOffset(Offset = "0x10")]
		public string Description;

		[Token(Token = "0x400048D")]
		[FieldOffset(Offset = "0x18")]
		public string Icon;

		[Token(Token = "0x400048E")]
		[FieldOffset(Offset = "0x20")]
		public string[] ButtonTexts;

		[Token(Token = "0x400048F")]
		[FieldOffset(Offset = "0x28")]
		public string[] ButtonColors;

		[Token(Token = "0x4000490")]
		[FieldOffset(Offset = "0x30")]
		public string[] ButtonBehaviors;

		[Token(Token = "0x4000491")]
		[FieldOffset(Offset = "0x38")]
		public bool HasTimer;

		[Token(Token = "0x4000492")]
		[FieldOffset(Offset = "0x39")]
		public bool HasButtonClose;

		[Token(Token = "0x600054F")]
		[Address(RVA = "0x98B8F4", Offset = "0x98B8F4", VA = "0x98B8F4", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default;
		}

		[Token(Token = "0x6000550")]
		[Address(RVA = "0x98BA8C", Offset = "0x98BA8C", VA = "0x98BA8C", Slot = "2")]
		public override int GetHashCode()
		{
			return default;
		}

		[Token(Token = "0x6000551")]
		[Address(RVA = "0x98BDDC", Offset = "0x98BDDC", VA = "0x98BDDC")]
		public List<SoftReference> GetAllSoftReferences()
		{
			return null;
		}
	}

	[Token(Token = "0x400045B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private PopupDefinitionDictionaryValue.Dictionary _popupDefinitions;

	[Token(Token = "0x1700008A")]
	public PopupDefinitionDictionaryValue.Dictionary PopupDefinitions
	{
		[Token(Token = "0x600054B")]
		[Address(RVA = "0x98B5FC", Offset = "0x98B5FC", VA = "0x98B5FC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600054A")]
	[Address(RVA = "0x98B548", Offset = "0x98B548", VA = "0x98B548")]
	public PopupData()
	{
	}

	[Token(Token = "0x600054C")]
	[Address(RVA = "0x98B604", Offset = "0x98B604", VA = "0x98B604")]
	public bool GetPopupDefinition(string popupID, out PopupDefinition popupDefinition)
	{
		return default;
	}
}
