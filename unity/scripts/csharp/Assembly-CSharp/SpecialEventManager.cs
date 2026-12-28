using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x200037B")]
public class SpecialEventManager : ManagerSingleton<SpecialEventManager>, IDeltaDNAListener
{
	[Token(Token = "0x200037C")]
	public enum EventEffectActions
	{
		[Token(Token = "0x4001558")]
		Add,
		[Token(Token = "0x4001559")]
		Enable,
		[Token(Token = "0x400155A")]
		MultiplyDuration,
		[Token(Token = "0x400155B")]
		MultiplyOdds,
		[Token(Token = "0x400155C")]
		MultiplyValue,
		[Token(Token = "0x400155D")]
		Promotion,
		[Token(Token = "0x400155E")]
		Sink,
		[Token(Token = "0x400155F")]
		Show,
		[Token(Token = "0x4001560")]
		OutOfOrder
	}

	[Token(Token = "0x2000CC3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835FD8", Offset = "0x835FD8")]
	private sealed class _003CStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FC3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SpecialEventManager _0024this;

		[Token(Token = "0x4003FC4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003FC5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FC6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x4003FC7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000BF3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053F7")]
			[Address(RVA = "0xA90488", Offset = "0xA90488", VA = "0xA90488", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BF4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053F8")]
			[Address(RVA = "0xA90490", Offset = "0xA90490", VA = "0xA90490", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053F5")]
		[Address(RVA = "0xA8ADA4", Offset = "0xA8ADA4", VA = "0xA8ADA4")]
		[DebuggerHidden]
		public _003CStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60053F6")]
		[Address(RVA = "0xA9011C", Offset = "0xA9011C", VA = "0xA9011C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053F9")]
		[Address(RVA = "0xA90498", Offset = "0xA90498", VA = "0xA90498", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053FA")]
		[Address(RVA = "0xA904AC", Offset = "0xA904AC", VA = "0xA904AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60053FB")]
		[Address(RVA = "0xA90510", Offset = "0xA90510", VA = "0xA90510")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000CC6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836058", Offset = "0x836058")]
	private sealed class _003CWaitThenApplyReward_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FCC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SpecialEvent specialEvent;

		[Token(Token = "0x4003FCD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003FCE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FCF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000BF5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005404")]
			[Address(RVA = "0xA90844", Offset = "0xA90844", VA = "0xA90844", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BF6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005405")]
			[Address(RVA = "0xA9084C", Offset = "0xA9084C", VA = "0xA9084C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005402")]
		[Address(RVA = "0xA8DB88", Offset = "0xA8DB88", VA = "0xA8DB88")]
		[DebuggerHidden]
		public _003CWaitThenApplyReward_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005403")]
		[Address(RVA = "0xA907B8", Offset = "0xA907B8", VA = "0xA907B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005406")]
		[Address(RVA = "0xA90854", Offset = "0xA90854", VA = "0xA90854", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005407")]
		[Address(RVA = "0xA90868", Offset = "0xA90868", VA = "0xA90868", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400152D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835ECC", Offset = "0x835ECC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835ECC", Offset = "0x835ECC")]
	private Action<SpecialEventsData.SpecialEventDefinition> m_OnUpdateNotifications;

	[Token(Token = "0x400152E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public Action OnPopupClosed;

	[Token(Token = "0x400152F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835F08", Offset = "0x835F08")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835F08", Offset = "0x835F08")]
	private Action<SpecialEvent> m_OnRemoveActiveEvent;

	[Token(Token = "0x4001530")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835F44", Offset = "0x835F44")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835F44", Offset = "0x835F44")]
	private Action<string> m_OnKillEvent;

	[Token(Token = "0x4001531")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public DynamicEventIconAssetList DynamicIcons;

	[Token(Token = "0x4001532")]
	private const string _kDDNAParameters = "parameters";

	[Token(Token = "0x4001533")]
	private const string _kEventIDParameter = "specialEventID";

	[Token(Token = "0x4001534")]
	private const string _kDurationParameter = "specialEventDuration";

	[Token(Token = "0x4001535")]
	private const string _kStartTimeParameter = "startTime";

	[Token(Token = "0x4001536")]
	private const string _kEndTimeParameter = "endTime";

	[Token(Token = "0x4001537")]
	private const string _kIsUTCParameter = "isUTC";

	[Token(Token = "0x4001538")]
	private const string _kDisableDateParameter = "eventInactiveDate";

	[Token(Token = "0x4001539")]
	private const string _kSlotIdParameter = "slotID";

	[Token(Token = "0x400153A")]
	private const string _kOverrideShopItem = "productID";

	[Token(Token = "0x400153B")]
	private const string _kDiscountedPrice = "discountedPrice";

	[Token(Token = "0x400153C")]
	private const string _kDiscountedLocalizedPrice = "discountedLocalizedPrice";

	[Token(Token = "0x400153D")]
	private const string _kDiscountedPercent = "discountedPercent";

	[Token(Token = "0x400153E")]
	private const string _kKillEventParameter = "killSpecialEvent";

	[Token(Token = "0x400153F")]
	private const string _kDDNAHeading = "heading";

	[Token(Token = "0x4001540")]
	private const string _kDDNAMessage = "message";

	[Token(Token = "0x4001541")]
	private const string _kMessagePanelType = "panelType";

	[Token(Token = "0x4001542")]
	private const string _kButtonBehaviorParameter = "buttonBehaviors";

	[Token(Token = "0x4001543")]
	private const string _kButtonColorParameter = "buttonColors";

	[Token(Token = "0x4001544")]
	private const string _kButtonTextParameter = "buttonTexts";

	[Token(Token = "0x4001545")]
	private const string _rewardNameParameter = "rewardName";

	[Token(Token = "0x4001546")]
	private const string _kIconParameter = "iconName";

	[Token(Token = "0x4001547")]
	private const string _kCoinsParameter = "creditAmount";

	[Token(Token = "0x4001548")]
	private const string _kEllenPointsParameter = "ellenPointAmount";

	[Token(Token = "0x4001549")]
	private const char _kButtonParameterDelimiter = ';';

	[Token(Token = "0x400154A")]
	private const string _kMessageRewardId = "rewardName";

	[Token(Token = "0x400154B")]
	private const string _kFacebookBtnBehaviour = "facebook";

	[Token(Token = "0x400154C")]
	private const string _kAll = "All";

	[Token(Token = "0x400154D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private SpecialEventsData _cachedEventsDBRef;

	[Token(Token = "0x400154E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private SpecialEventsEffectsData.SpecialEffectsDictionaryValue.Dictionary _cachedEffectsData;

	[Token(Token = "0x400154F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private PopupData _cachedPopupData;

	[Token(Token = "0x4001550")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private DateTime _nextPotentialEventsRefresh;

	[Token(Token = "0x4001551")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private int _lastEventsRefreshMinutes;

	[Token(Token = "0x4001552")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
	private int _currentTimeSection;

	[Token(Token = "0x4001553")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private List<string> _completedEvents;

	[Token(Token = "0x4001554")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	private bool _specialEventTrigger;

	[Token(Token = "0x4001555")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	private Dictionary<string, SpecialEventEffectBase> _eventEffects;

	[Token(Token = "0x4001556")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	private DateTime UNIX_YEAR_0;

	[Token(Token = "0x1700024A")]
	public Dictionary<string, SpecialEventEffectBase> EventEffects
	{
		[Token(Token = "0x6001626")]
		[Address(RVA = "0xA88B64", Offset = "0xA88B64", VA = "0xA88B64")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700024B")]
	public bool SpecialEventTrigger
	{
		[Token(Token = "0x6001627")]
		[Address(RVA = "0xA8AD30", Offset = "0xA8AD30", VA = "0xA8AD30")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000A0")]
	public event Action<SpecialEventsData.SpecialEventDefinition> OnUpdateNotifications
	{
		[Token(Token = "0x6001620")]
		[Address(RVA = "0xA89B6C", Offset = "0xA89B6C", VA = "0xA89B6C")]
		add
		{
		}
		[Token(Token = "0x6001621")]
		[Address(RVA = "0xA8A0C8", Offset = "0xA8A0C8", VA = "0xA8A0C8")]
		remove
		{
		}
	}

	[Token(Token = "0x140000A1")]
	public event Action<SpecialEvent> OnRemoveActiveEvent
	{
		[Token(Token = "0x6001622")]
		[Address(RVA = "0xA89C54", Offset = "0xA89C54", VA = "0xA89C54")]
		add
		{
		}
		[Token(Token = "0x6001623")]
		[Address(RVA = "0xA8A1B0", Offset = "0xA8A1B0", VA = "0xA8A1B0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000A2")]
	public event Action<string> OnKillEvent
	{
		[Token(Token = "0x6001624")]
		[Address(RVA = "0xA8AB60", Offset = "0xA8AB60", VA = "0xA8AB60")]
		add
		{
		}
		[Token(Token = "0x6001625")]
		[Address(RVA = "0xA8AC48", Offset = "0xA8AC48", VA = "0xA8AC48")]
		remove
		{
		}
	}

	[Token(Token = "0x600161F")]
	[Address(RVA = "0xA8AA98", Offset = "0xA8AA98", VA = "0xA8AA98")]
	public SpecialEventManager()
	{
	}

	[Token(Token = "0x6001628")]
	[Address(RVA = "0xA8AD38", Offset = "0xA8AD38", VA = "0xA8AD38")]
	[DebuggerHidden]
	protected new IEnumerator Start()
	{
		return null;
	}

	[Token(Token = "0x6001629")]
	[Address(RVA = "0xA8ADAC", Offset = "0xA8ADAC", VA = "0xA8ADAC", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600162A")]
	[Address(RVA = "0xA8AE7C", Offset = "0xA8AE7C", VA = "0xA8AE7C")]
	public void ClearActiveEffects()
	{
	}

	[Token(Token = "0x600162B")]
	[Address(RVA = "0xA8AF9C", Offset = "0xA8AF9C", VA = "0xA8AF9C")]
	public void UpdateEvents()
	{
	}

	[Token(Token = "0x600162C")]
	[Address(RVA = "0xA88E18", Offset = "0xA88E18", VA = "0xA88E18")]
	public void CheckMaxUsesOnEvent(SpecialEventsData.SpecialEventDefinition specialEventDefinition)
	{
	}

	[Token(Token = "0x600162D")]
	[Address(RVA = "0xA8BC64", Offset = "0xA8BC64", VA = "0xA8BC64")]
	public void CheckMaxUsesOnEvent(SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x600162E")]
	[Address(RVA = "0xA8B4DC", Offset = "0xA8B4DC", VA = "0xA8B4DC")]
	private void CheckForNewDatedEvents()
	{
	}

	[Token(Token = "0x600162F")]
	[Address(RVA = "0xA8CBD0", Offset = "0xA8CBD0", VA = "0xA8CBD0")]
	public bool AddLocalEvent(string eventId)
	{
		return default;
	}

	[Token(Token = "0x6001630")]
	[Address(RVA = "0xA8BBB8", Offset = "0xA8BBB8", VA = "0xA8BBB8")]
	public void RemoveEvent(string eventId)
	{
	}

	[Token(Token = "0x6001631")]
	[Address(RVA = "0xA8CCC8", Offset = "0xA8CCC8", VA = "0xA8CCC8")]
	public void RemoveEvent(SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x6001632")]
	[Address(RVA = "0xA8CF34", Offset = "0xA8CF34", VA = "0xA8CF34")]
	public void RemoveEventButton(SpecialEventsData.SpecialEventDefinition eventDef)
	{
	}

	[Token(Token = "0x6001633")]
	[Address(RVA = "0xA8C274", Offset = "0xA8C274", VA = "0xA8C274")]
	private void AddEvent(SpecialEventsData.SpecialEventDefinition eventDef)
	{
	}

	[Token(Token = "0x6001634")]
	[Address(RVA = "0xA8D5E4", Offset = "0xA8D5E4", VA = "0xA8D5E4")]
	private void TryShowPopup(SpecialEvent specialEvent, SpecialEventsData.SpecialEventDefinition addedEventDef, DateTime endTime)
	{
	}

	[Token(Token = "0x6001635")]
	[Address(RVA = "0xA8DB1C", Offset = "0xA8DB1C", VA = "0xA8DB1C")]
	[DebuggerHidden]
	private IEnumerator WaitThenApplyReward(SpecialEvent specialEvent)
	{
		return null;
	}

	[Token(Token = "0x6001636")]
	[Address(RVA = "0xA8D118", Offset = "0xA8D118", VA = "0xA8D118")]
	private SpecialEvent CreateSpecialEvent(SpecialEventsData.SpecialEventDefinition eventDef)
	{
		return null;
	}

	[Token(Token = "0x6001637")]
	[Address(RVA = "0xA8D2D8", Offset = "0xA8D2D8", VA = "0xA8D2D8")]
	private SpecialEvent UpdateSpecialEvent(SpecialEventsData.SpecialEventDefinition eventDef)
	{
		return null;
	}

	[Token(Token = "0x6001638")]
	[Address(RVA = "0xA8DB90", Offset = "0xA8DB90", VA = "0xA8DB90")]
	private void OnClosePopup(SpecialEvent.SpecialEventPopupDefinition eventPopup, SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x6001639")]
	[Address(RVA = "0xA8DBCC", Offset = "0xA8DBCC", VA = "0xA8DBCC")]
	public bool AddExternalEvent(string eventId, [Optional][DefaultParameterValue(-1)] int duration, [Optional][DefaultParameterValue(-1)] int startTime, [Optional][DefaultParameterValue(-1)] int endTime, [Optional][DefaultParameterValue(false)] bool isUtc, [Optional] Dictionary<string, string> customData)
	{
		return default;
	}

	[Token(Token = "0x600163A")]
	[Address(RVA = "0xA87F5C", Offset = "0xA87F5C", VA = "0xA87F5C")]
	public void ActivateEffect(SpecialEvent specialEvent, string effectId, bool showPopup, TimeSpan timeToAdd, SpecialEventsData.SpecialEventDefinition eventData)
	{
	}

	[Token(Token = "0x600163B")]
	[Address(RVA = "0xA8DDE8", Offset = "0xA8DDE8", VA = "0xA8DDE8")]
	public void DeactivateEffect(string effectId)
	{
	}

	[Token(Token = "0x600163C")]
	[Address(RVA = "0xA8DEA8", Offset = "0xA8DEA8", VA = "0xA8DEA8")]
	public SpecialEventsEffectsData.SpecialEffectsData GetEffectData(string effectId)
	{
		return default;
	}

	[Token(Token = "0x600163D")]
	[Address(RVA = "0xA88A94", Offset = "0xA88A94", VA = "0xA88A94")]
	public bool TryGetEffectData(string effectId, out SpecialEventsEffectsData.SpecialEffectsData effectData)
	{
		return default;
	}

	[Token(Token = "0x600163E")]
	[Address(RVA = "0xA8DF38", Offset = "0xA8DF38", VA = "0xA8DF38")]
	public List<string> GetActiveEventIdsFromEffectId(string effectID)
	{
		return null;
	}

	[Token(Token = "0x600163F")]
	[Address(RVA = "0xA8E2D8", Offset = "0xA8E2D8", VA = "0xA8E2D8")]
	public SpecialEvent.SpecialEventPopupDefinition GetActivePopupDefFromId(string eventId)
	{
		return null;
	}

	[Token(Token = "0x6001640")]
	[Address(RVA = "0xA8CAD4", Offset = "0xA8CAD4", VA = "0xA8CAD4")]
	private void CheckDeltaDNASpecialEvents()
	{
	}

	[Token(Token = "0x6001641")]
	[Address(RVA = "0xA8E7E4", Offset = "0xA8E7E4", VA = "0xA8E7E4")]
	private void CreateEventEffects()
	{
	}

	[Token(Token = "0x6001642")]
	[Address(RVA = "0xA8ED28", Offset = "0xA8ED28", VA = "0xA8ED28", Slot = "8")]
	public void OnEngagementRequestSucceeded(Engagement response)
	{
	}

	[Token(Token = "0x6001643")]
	[Address(RVA = "0xA8ED64", Offset = "0xA8ED64", VA = "0xA8ED64")]
	private void CheckSpecialEvent(Engagement response)
	{
	}

	[Token(Token = "0x6001644")]
	[Address(RVA = "0xA8FDC4", Offset = "0xA8FDC4", VA = "0xA8FDC4")]
	private int TicksToUnixMinutes(long ticks)
	{
		return default;
	}

	[Token(Token = "0x6001645")]
	[Address(RVA = "0xA8F36C", Offset = "0xA8F36C", VA = "0xA8F36C")]
	private void CheckEventKiller(Engagement response)
	{
	}

	[Token(Token = "0x6001646")]
	[Address(RVA = "0xA8F4F4", Offset = "0xA8F4F4", VA = "0xA8F4F4")]
	private void CheckSimpleMessage(Engagement response)
	{
	}

	[Token(Token = "0x6001647")]
	[Address(RVA = "0xA8FE20", Offset = "0xA8FE20", VA = "0xA8FE20")]
	private void ApplyMessageReward(RewardsData.RewardDefinition messageReward)
	{
	}

	[Token(Token = "0x6001648")]
	[Address(RVA = "0xA8FF10", Offset = "0xA8FF10", VA = "0xA8FF10", Slot = "9")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}

	[Token(Token = "0x6001649")]
	[Address(RVA = "0xA8FF14", Offset = "0xA8FF14", VA = "0xA8FF14")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835FA0", Offset = "0x835FA0")]
	[DebuggerHidden]
	private void _003CStart_003E__BaseCallProxy0()
	{
	}
}
