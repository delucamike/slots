using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000197")]
public class PlayerFeedbackManager : ManagerSingleton<PlayerFeedbackManager>
{
	[Token(Token = "0x2000198")]
	public class PlayerFeedbackDefinition
	{
		[Token(Token = "0x600085F")]
		[Address(RVA = "0x986054", Offset = "0x986054", VA = "0x986054")]
		public PlayerFeedbackDefinition()
		{
		}
	}

	[Token(Token = "0x2000199")]
	public class FeedbackPopupDefinition : PlayerFeedbackDefinition
	{
		[Token(Token = "0x4000771")]
		[FieldOffset(Offset = "0x10")]
		public PopupData.PopupDefinition PopupDefinition;

		[Token(Token = "0x4000772")]
		[FieldOffset(Offset = "0x50")]
		public Action<string> OnClose;

		[Token(Token = "0x6000860")]
		[Address(RVA = "0x98604C", Offset = "0x98604C", VA = "0x98604C")]
		public FeedbackPopupDefinition()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200019A")]
	public class PopupTemplate
	{
		[Token(Token = "0x4000773")]
		[FieldOffset(Offset = "0x10")]
		public PopupData.PopupType Type;

		[Token(Token = "0x4000774")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "MonoScriptToTypeNameAttribute", RVA = "0x820848", Offset = "0x820848")]
		public string PanelTypeScript;

		[Token(Token = "0x4000775")]
		[FieldOffset(Offset = "0x20")]
		public bool IsUnique;

		[Token(Token = "0x4000776")]
		[FieldOffset(Offset = "0x24")]
		public DisplayTiming Timing;

		[Token(Token = "0x6000861")]
		[Address(RVA = "0x9860A0", Offset = "0x9860A0", VA = "0x9860A0")]
		public PopupTemplate()
		{
		}
	}

	[Token(Token = "0x200019B")]
	public enum DisplayTiming
	{
		[Token(Token = "0x4000778")]
		Basic,
		[Token(Token = "0x4000779")]
		Halting,
		[Token(Token = "0x400077A")]
		Breaking
	}

	[Token(Token = "0x200019C")]
	private struct PopupInfo
	{
		[Token(Token = "0x400077B")]
		[FieldOffset(Offset = "0x0")]
		public PopupData.PopupType Type;

		[Token(Token = "0x400077C")]
		[FieldOffset(Offset = "0x8")]
		public PlayerFeedbackDefinition PopulationInfo;

		[Token(Token = "0x400077D")]
		[FieldOffset(Offset = "0x10")]
		public int Priority;
	}

	[Token(Token = "0x2000AE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8208BC", Offset = "0x8208BC")]
	private sealed class _003CCheckStopSpinPopup_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003610")]
		[FieldOffset(Offset = "0x10")]
		internal SlotMachine currentSlotMachine;

		[Token(Token = "0x4003611")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003Chalted_003E__1;

		[Token(Token = "0x4003612")]
		[FieldOffset(Offset = "0x20")]
		internal List<PopupInfo>.Enumerator _0024locvar0;

		[Token(Token = "0x4003613")]
		[FieldOffset(Offset = "0x48")]
		internal PlayerFeedbackManager _0024this;

		[Token(Token = "0x4003614")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003615")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003616")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000975")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B13")]
			[Address(RVA = "0x985F4C", Offset = "0x985F4C", VA = "0x985F4C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000976")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B14")]
			[Address(RVA = "0x985F54", Offset = "0x985F54", VA = "0x985F54", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B11")]
		[Address(RVA = "0x985944", Offset = "0x985944", VA = "0x985944")]
		[DebuggerHidden]
		public _003CCheckStopSpinPopup_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B12")]
		[Address(RVA = "0x98594C", Offset = "0x98594C", VA = "0x98594C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B15")]
		[Address(RVA = "0x985F5C", Offset = "0x985F5C", VA = "0x985F5C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B16")]
		[Address(RVA = "0x985F70", Offset = "0x985F70", VA = "0x985F70", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AEA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82092C", Offset = "0x82092C")]
	private sealed class _003CCheckRetrieveProductBeforeCreate_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003618")]
		[FieldOffset(Offset = "0x10")]
		internal float _003Ctime_003E__0;

		[Token(Token = "0x4003619")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CactiveScene_003E__0;

		[Token(Token = "0x400361A")]
		[FieldOffset(Offset = "0x20")]
		internal Type panelType;

		[Token(Token = "0x400361B")]
		[FieldOffset(Offset = "0x28")]
		internal PopupInfo queuedPopup;

		[Token(Token = "0x400361C")]
		[FieldOffset(Offset = "0x40")]
		internal IPlayerFeedbackPanel _003Cpanel_003E__0;

		[Token(Token = "0x400361D")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x400361E")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400361F")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000977")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B1B")]
			[Address(RVA = "0x9858BC", Offset = "0x9858BC", VA = "0x9858BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000978")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B1C")]
			[Address(RVA = "0x9858C4", Offset = "0x9858C4", VA = "0x9858C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B19")]
		[Address(RVA = "0x985544", Offset = "0x985544", VA = "0x985544")]
		[DebuggerHidden]
		public _003CCheckRetrieveProductBeforeCreate_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004B1A")]
		[Address(RVA = "0x98554C", Offset = "0x98554C", VA = "0x98554C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B1D")]
		[Address(RVA = "0x9858CC", Offset = "0x9858CC", VA = "0x9858CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B1E")]
		[Address(RVA = "0x9858E0", Offset = "0x9858E0", VA = "0x9858E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400076B")]
	private const float _timeWaitProductRetrieved = 15f;

	[Token(Token = "0x400076C")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<PopupTemplate> _popupsPerType;

	[Token(Token = "0x400076D")]
	[FieldOffset(Offset = "0x20")]
	private List<PopupInfo> _tempQueue;

	[Token(Token = "0x400076E")]
	[FieldOffset(Offset = "0x28")]
	private List<PopupInfo> _queuedPopups;

	[Token(Token = "0x400076F")]
	[FieldOffset(Offset = "0x30")]
	private HashSet<PopupData.PopupType> _uniquePopupsQueued;

	[Token(Token = "0x4000770")]
	[FieldOffset(Offset = "0x38")]
	private string _currentDailyRewardId;

	[Token(Token = "0x170000D6")]
	public bool HasActivePopup
	{
		[Token(Token = "0x6000850")]
		[Address(RVA = "0x187AEEC", Offset = "0x187AEEC", VA = "0x187AEEC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600084F")]
	[Address(RVA = "0x187ADDC", Offset = "0x187ADDC", VA = "0x187ADDC")]
	public PlayerFeedbackManager()
	{
	}

	[Token(Token = "0x6000851")]
	[Address(RVA = "0x187AF54", Offset = "0x187AF54", VA = "0x187AF54", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000852")]
	[Address(RVA = "0x187B094", Offset = "0x187B094", VA = "0x187B094", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000853")]
	[Address(RVA = "0x185F35C", Offset = "0x185F35C", VA = "0x185F35C")]
	public bool AddPopup(PopupData.PopupType popupType, PlayerFeedbackDefinition popUpDef, bool tryShowing = false, int priority = 0)
	{
		return default;
	}

	[Token(Token = "0x6000854")]
	[Address(RVA = "0x187B214", Offset = "0x187B214", VA = "0x187B214")]
	private bool AddPopup(PopupTemplate popupTemplate, PlayerFeedbackDefinition popUpDef, bool tryShowing = false, int priority = 0)
	{
		return default;
	}

	[Token(Token = "0x6000855")]
	[Address(RVA = "0x187ACC8", Offset = "0x187ACC8", VA = "0x187ACC8")]
	[DebuggerHidden]
	public IEnumerator CheckStopSpinPopup(SlotMachine currentSlotMachine)
	{
		return null;
	}

	[Token(Token = "0x6000856")]
	[Address(RVA = "0x187BD28", Offset = "0x187BD28", VA = "0x187BD28")]
	public void ShowFullQueueAfterTransition()
	{
	}

	[Token(Token = "0x6000857")]
	[Address(RVA = "0x187C174", Offset = "0x187C174", VA = "0x187C174")]
	public void ClosedPopup()
	{
	}

	[Token(Token = "0x6000858")]
	[Address(RVA = "0x187BD4C", Offset = "0x187BD4C", VA = "0x187BD4C")]
	private void ShowFullQueue()
	{
	}

	[Token(Token = "0x6000859")]
	[Address(RVA = "0x187B70C", Offset = "0x187B70C", VA = "0x187B70C")]
	private void ShowItem(PopupInfo queuedPopup)
	{
	}

	[Token(Token = "0x600085A")]
	[Address(RVA = "0x187C268", Offset = "0x187C268", VA = "0x187C268")]
	[DebuggerHidden]
	private IEnumerator CheckRetrieveProductBeforeCreate(Type panelType, PopupInfo queuedPopup)
	{
		return null;
	}

	[Token(Token = "0x600085B")]
	[Address(RVA = "0x187C330", Offset = "0x187C330", VA = "0x187C330")]
	private void UpdateDailyRewardId(int tierDiff)
	{
	}

	[Token(Token = "0x600085C")]
	[Address(RVA = "0x187BF0C", Offset = "0x187BF0C", VA = "0x187BF0C")]
	private void CheckForDailyGift()
	{
	}

	[Token(Token = "0x600085D")]
	[Address(RVA = "0x187B42C", Offset = "0x187B42C", VA = "0x187B42C")]
	private bool IsPopupInfoReady(PopupInfo toCheck)
	{
		return default;
	}

	[Token(Token = "0x600085E")]
	[Address(RVA = "0x187B594", Offset = "0x187B594", VA = "0x187B594")]
	private void DownloadPopupInfo(PopupInfo toCheck)
	{
	}
}
