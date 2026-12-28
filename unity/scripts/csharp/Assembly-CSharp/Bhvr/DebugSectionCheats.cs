using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005A7")]
public class DebugSectionCheats : DebugSection
{
	[Token(Token = "0x20005A8")]
	public class FetchSlotsToChangeScene : InfoFetcher
	{
		[Token(Token = "0x60020E8")]
		[Address(RVA = "0x1920610", Offset = "0x1920610", VA = "0x1920610")]
		public FetchSlotsToChangeScene()
		{
		}

		[Token(Token = "0x60020E9")]
		[Address(RVA = "0x1920618", Offset = "0x1920618", VA = "0x1920618", Slot = "4")]
		public List<string> FetchInfo()
		{
			return null;
		}
	}

	[Token(Token = "0x20005A9")]
	public class FetchSlotsForFeebieSpins : InfoFetcher
	{
		[Token(Token = "0x60020EA")]
		[Address(RVA = "0x19204C8", Offset = "0x19204C8", VA = "0x19204C8")]
		public FetchSlotsForFeebieSpins()
		{
		}

		[Token(Token = "0x60020EB")]
		[Address(RVA = "0x19204D0", Offset = "0x19204D0", VA = "0x19204D0", Slot = "4")]
		public List<string> FetchInfo()
		{
			return null;
		}
	}

	[Token(Token = "0x20005AA")]
	public class FetchEvents : InfoFetcher
	{
		[Token(Token = "0x60020EC")]
		[Address(RVA = "0x192036C", Offset = "0x192036C", VA = "0x192036C")]
		public FetchEvents()
		{
		}

		[Token(Token = "0x60020ED")]
		[Address(RVA = "0x1920374", Offset = "0x1920374", VA = "0x1920374", Slot = "4")]
		public List<string> FetchInfo()
		{
			return null;
		}
	}

	[Token(Token = "0x20005AB")]
	public class FetchSlotsToRemoveFeebieSpins : InfoFetcher
	{
		[Token(Token = "0x60020EE")]
		[Address(RVA = "0x1920758", Offset = "0x1920758", VA = "0x1920758")]
		public FetchSlotsToRemoveFeebieSpins()
		{
		}

		[Token(Token = "0x60020EF")]
		[Address(RVA = "0x1920760", Offset = "0x1920760", VA = "0x1920760", Slot = "4")]
		public List<string> FetchInfo()
		{
			return null;
		}
	}

	[Token(Token = "0x2000DBD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x843E00", Offset = "0x843E00")]
	private sealed class _003CStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044CE")]
		[FieldOffset(Offset = "0x10")]
		internal Dictionary<string, SlotDatabase.SlotData>.Enumerator _0024locvar0;

		[Token(Token = "0x40044CF")]
		[FieldOffset(Offset = "0x30")]
		internal DebugSectionCheats _0024this;

		[Token(Token = "0x40044D0")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40044D1")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40044D2")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x40044D3")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40044D4")]
		[FieldOffset(Offset = "0x8")]
		private static Func<bool> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x17000D5B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058E2")]
			[Address(RVA = "0x1920230", Offset = "0x1920230", VA = "0x1920230", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D5C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058E3")]
			[Address(RVA = "0x1920238", Offset = "0x1920238", VA = "0x1920238", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058E0")]
		[Address(RVA = "0x191F958", Offset = "0x191F958", VA = "0x191F958")]
		[DebuggerHidden]
		public _003CStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058E1")]
		[Address(RVA = "0x191FD34", Offset = "0x191FD34", VA = "0x191FD34", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058E4")]
		[Address(RVA = "0x1920240", Offset = "0x1920240", VA = "0x1920240", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058E5")]
		[Address(RVA = "0x1920254", Offset = "0x1920254", VA = "0x1920254", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60058E6")]
		[Address(RVA = "0x19202B8", Offset = "0x19202B8", VA = "0x19202B8")]
		private static bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x60058E7")]
		[Address(RVA = "0x1920334", Offset = "0x1920334", VA = "0x1920334")]
		private static bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x40020FB")]
	[FieldOffset(Offset = "0x20")]
	[DebugAction]
	public Action GaffTool;

	[Token(Token = "0x40020FC")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "DebugDropdownAttribute", RVA = "0x843938", Offset = "0x843938")]
	public string GoToSlot;

	[Token(Token = "0x40020FD")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "DebugDropdownAttribute", RVA = "0x84399C", Offset = "0x84399C")]
	public string Skin;

	[Token(Token = "0x40020FE")]
	[FieldOffset(Offset = "0x38")]
	[DebugBool]
	public bool ForceSkinUpdateOnAllObjects;

	[Token(Token = "0x40020FF")]
	[FieldOffset(Offset = "0x40")]
	[DebugString]
	public string CurrentSkin;

	[Token(Token = "0x4002100")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "DebugDropdownAttribute", RVA = "0x843A20", Offset = "0x843A20")]
	public string SpecialEvent;

	[Token(Token = "0x4002101")]
	[FieldOffset(Offset = "0x50")]
	[DebugAction]
	public Action ExpireEvents;

	[Token(Token = "0x4002102")]
	[FieldOffset(Offset = "0x0")]
	[DebugBool]
	public static bool IgnoreEvents;

	[Token(Token = "0x4002103")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843AA4", Offset = "0x843AA4")]
	public long Level;

	[Token(Token = "0x4002104")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843ABC", Offset = "0x843ABC")]
	public long XpToAdd;

	[Token(Token = "0x4002105")]
	[FieldOffset(Offset = "0x68")]
	[DebugAction]
	public Action AddXp;

	[Token(Token = "0x4002106")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843AE4", Offset = "0x843AE4")]
	public long Credits;

	[Token(Token = "0x4002107")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843B04", Offset = "0x843B04")]
	public long EllenPoints;

	[Token(Token = "0x4002108")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x843B24", Offset = "0x843B24")]
	public int LoyaltyTier;

	[Token(Token = "0x4002109")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843B3C", Offset = "0x843B3C")]
	public long AddLoyaltyPoins;

	[Token(Token = "0x400210A")]
	[FieldOffset(Offset = "0x90")]
	[DebugBool]
	public bool GetRewards;

	[Token(Token = "0x400210B")]
	[FieldOffset(Offset = "0x98")]
	[DebugAction]
	public Action ResetReturnBonusToCollect;

	[Token(Token = "0x400210C")]
	[FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843B7C", Offset = "0x843B7C")]
	public long SetDailyLoginDay;

	[Token(Token = "0x400210D")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843B94", Offset = "0x843B94")]
	public long AddMinutesToReturnBonus;

	[Token(Token = "0x400210E")]
	[FieldOffset(Offset = "0xB0")]
	[DebugAction]
	public Action ResetTutorial;

	[Token(Token = "0x400210F")]
	[FieldOffset(Offset = "0xB8")]
	[DebugAction]
	public Action SkipTutorial;

	[Token(Token = "0x4002110")]
	[FieldOffset(Offset = "0xC0")]
	[DebugBool]
	public bool Lock30fps;

	[Token(Token = "0x4002111")]
	[FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843BDC", Offset = "0x843BDC")]
	public long ForceCDNVersion;

	[Token(Token = "0x4002112")]
	[FieldOffset(Offset = "0xD0")]
	[DebugBool]
	public bool DynamicPaytable;

	[Token(Token = "0x4002113")]
	[FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843C08", Offset = "0x843C08")]
	public long ForcePayoutOverrideScenario;

	[Token(Token = "0x4002114")]
	[FieldOffset(Offset = "0xE0")]
	[AttributeAttribute(Name = "DebugLongAttribute", RVA = "0x843C20", Offset = "0x843C20")]
	public long ForceFTUEPayoutOverrideScenario;

	[Token(Token = "0x4002115")]
	[FieldOffset(Offset = "0xE8")]
	[DebugAction]
	public Action DANGERWipeSaveDANGER;

	[Token(Token = "0x4002116")]
	[FieldOffset(Offset = "0xF0")]
	[DebugAction]
	public Action RestoreInApp;

	[Token(Token = "0x4002117")]
	[FieldOffset(Offset = "0xF8")]
	[DebugAction]
	public Action RateAppNow;

	[Token(Token = "0x4002118")]
	[FieldOffset(Offset = "0x100")]
	[DebugAction]
	public Action ResetDailyChallenges;

	[Token(Token = "0x4002119")]
	[FieldOffset(Offset = "0x108")]
	[DebugAction]
	public Action UnlockCurrentPuzzlePiece;

	[Token(Token = "0x400211A")]
	[FieldOffset(Offset = "0x110")]
	[DebugAction]
	public Action CompleteCurrentPuzzleTier;

	[Token(Token = "0x400211B")]
	[FieldOffset(Offset = "0x118")]
	[DebugAction]
	public Action NativeRatePopup;

	[Token(Token = "0x400211C")]
	[FieldOffset(Offset = "0x120")]
	[DebugAction]
	public Action PrintEmailInConsole;

	[Token(Token = "0x400211D")]
	[FieldOffset(Offset = "0x128")]
	[DebugAction]
	public Action ForceCheckUpdate;

	[Token(Token = "0x400211E")]
	[FieldOffset(Offset = "0x130")]
	[DebugAction]
	public Action ForceSoftReboot;

	[Token(Token = "0x400211F")]
	[FieldOffset(Offset = "0x138")]
	[AttributeAttribute(Name = "DebugDropdownAttribute", RVA = "0x843CD8", Offset = "0x843CD8")]
	public string GiveFreebieSpinsForSlot;

	[Token(Token = "0x4002120")]
	[FieldOffset(Offset = "0x140")]
	[AttributeAttribute(Name = "DebugDropdownAttribute", RVA = "0x843D3C", Offset = "0x843D3C")]
	public string RemoveFreeSpinTicketsForSlot;

	[Token(Token = "0x4002121")]
	[FieldOffset(Offset = "0x148")]
	[DebugAction]
	public Action LogKeychains;

	[Token(Token = "0x4002122")]
	[FieldOffset(Offset = "0x150")]
	[DebugAction]
	public Action ForcedUpdatePopup;

	[Token(Token = "0x4002123")]
	[FieldOffset(Offset = "0x158")]
	[DebugBool]
	public bool IsMultitouchEnabled;

	[Token(Token = "0x4002124")]
	[FieldOffset(Offset = "0x160")]
	[DebugAction]
	public Action CorruptKeychain;

	[Token(Token = "0x4002125")]
	[FieldOffset(Offset = "0x168")]
	public GameObject SlotCheatsPanel;

	[Token(Token = "0x4002126")]
	[FieldOffset(Offset = "0x170")]
	public GameObject DynamicPaytablePanel;

	[Token(Token = "0x4002127")]
	[FieldOffset(Offset = "0x178")]
	private Dictionary<string, List<SlotDatabase.UnlockCondition>> _originalSlotUnlockValues;

	[Token(Token = "0x4002128")]
	[FieldOffset(Offset = "0x180")]
	private SlotDatabase _slotDatabase;

	[Token(Token = "0x60020E1")]
	[Address(RVA = "0x191F788", Offset = "0x191F788", VA = "0x191F788")]
	public DebugSectionCheats()
	{
	}

	[Token(Token = "0x60020E2")]
	[Address(RVA = "0x191F850", Offset = "0x191F850", VA = "0x191F850")]
	private void Awake()
	{
	}

	[Token(Token = "0x60020E3")]
	[Address(RVA = "0x191F8EC", Offset = "0x191F8EC", VA = "0x191F8EC")]
	[DebuggerHidden]
	private IEnumerator Start()
	{
		return null;
	}

	[Token(Token = "0x60020E4")]
	[Address(RVA = "0x191F960", Offset = "0x191F960", VA = "0x191F960")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60020E5")]
	[Address(RVA = "0x191FA68", Offset = "0x191FA68", VA = "0x191FA68")]
	[GameObjectUtils.IgnoreWebGLWarning]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x60020E6")]
	[Address(RVA = "0x191FC2C", Offset = "0x191FC2C", VA = "0x191FC2C", Slot = "5")]
	public override void OnValueChanged(FieldInfo fieldInfo)
	{
	}

	[Token(Token = "0x60020E7")]
	[Address(RVA = "0x191FC30", Offset = "0x191FC30", VA = "0x191FC30")]
	private void UpdateCurrentSkin()
	{
	}
}
