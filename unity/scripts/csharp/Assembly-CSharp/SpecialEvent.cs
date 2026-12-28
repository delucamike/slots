using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000362")]
public class SpecialEvent
{
	[Token(Token = "0x2000363")]
	public class SpecialEventPopupDefinition : PlayerFeedbackManager.FeedbackPopupDefinition
	{
		[Token(Token = "0x40014E1")]
		[FieldOffset(Offset = "0x58")]
		public Action OnOkButtonCallback;

		[Token(Token = "0x40014E2")]
		[FieldOffset(Offset = "0x60")]
		public Action OnDismissCallback;

		[Token(Token = "0x40014E3")]
		[FieldOffset(Offset = "0x68")]
		public DateTime EndTimeStamp;

		[Token(Token = "0x40014E4")]
		[FieldOffset(Offset = "0x78")]
		public SpecialEventsData.SpecialEventDefinition EventDefinition;

		[Token(Token = "0x60015E2")]
		[Address(RVA = "0xA88C48", Offset = "0xA88C48", VA = "0xA88C48")]
		public SpecialEventPopupDefinition(SpecialEventsData.SpecialEventDefinition eventDef, PopupData.PopupDefinition popupDef, DateTime endTimeStamp)
		{
		}

		[Token(Token = "0x60015E3")]
		[Address(RVA = "0xA88D7C", Offset = "0xA88D7C", VA = "0xA88D7C")]
		private void OnEventPopupOkClicked(SpecialEventsData.SpecialEventDefinition eventDef)
		{
		}

		[Token(Token = "0x60015E4")]
		[Address(RVA = "0xA88FC8", Offset = "0xA88FC8", VA = "0xA88FC8")]
		private void ClosePopup()
		{
		}
	}

	[Token(Token = "0x40014D1")]
	public const string kDynamicUIPrefix = "DynamicHUD";

	[Token(Token = "0x40014D2")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x835ACC", Offset = "0x835ACC")]
	[SerializeField]
	private int _usesCount;

	[Token(Token = "0x40014D3")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x835B18", Offset = "0x835B18")]
	[SerializeField]
	private string _popupInfo;

	[Token(Token = "0x40014D4")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x835B64", Offset = "0x835B64")]
	[SerializeField]
	private DateTime _startTimeStamp;

	[Token(Token = "0x40014D5")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x835BB0", Offset = "0x835BB0")]
	[SerializeField]
	private DateTime _endTimeStamp;

	[Token(Token = "0x40014D6")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x835BFC", Offset = "0x835BFC")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x835BFC", Offset = "0x835BFC")]
	[SerializeField]
	private DateTime _disableDate;

	[Token(Token = "0x40014D7")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x835C58", Offset = "0x835C58")]
	[SerializeField]
	private bool _isExclusive;

	[Token(Token = "0x40014D8")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x835CA4", Offset = "0x835CA4")]
	[SerializeField]
	private Dictionary<string, string> _customData;

	[Token(Token = "0x40014D9")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private string _eventId;

	[Token(Token = "0x40014DA")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private long _appliedTicks;

	[Token(Token = "0x40014DB")]
	[FieldOffset(Offset = "0x70")]
	private List<TrackerProgression> _liveTrackers;

	[Token(Token = "0x40014DD")]
	[FieldOffset(Offset = "0x88")]
	private string _rewardId;

	[Token(Token = "0x40014DE")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835D4C", Offset = "0x835D4C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835D4C", Offset = "0x835D4C")]
	private Action<SpecialEvent> m_OnEventExpired;

	[Token(Token = "0x40014DF")]
	[FieldOffset(Offset = "0x98")]
	public List<SerializedSpecialEventsData.StackedSpecialEventEffect> StackedEffects;

	[Token(Token = "0x40014E0")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835D88", Offset = "0x835D88")]
	private static Action<SpecialEvent> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x17000242")]
	public int UsesCount
	{
		[Token(Token = "0x60015C5")]
		[Address(RVA = "0xA86F80", Offset = "0xA86F80", VA = "0xA86F80")]
		get
		{
			return default;
		}
		[Token(Token = "0x60015C6")]
		[Address(RVA = "0xA86F88", Offset = "0xA86F88", VA = "0xA86F88")]
		set
		{
		}
	}

	[Token(Token = "0x17000243")]
	public string PopupInfo
	{
		[Token(Token = "0x60015C7")]
		[Address(RVA = "0xA8701C", Offset = "0xA8701C", VA = "0xA8701C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000244")]
	public DateTime StartTimeStamp
	{
		[Token(Token = "0x60015C8")]
		[Address(RVA = "0xA87024", Offset = "0xA87024", VA = "0xA87024")]
		get
		{
			return default;
		}
		[Token(Token = "0x60015C9")]
		[Address(RVA = "0xA87030", Offset = "0xA87030", VA = "0xA87030")]
		set
		{
		}
	}

	[Token(Token = "0x17000245")]
	public DateTime EndTimeStamp
	{
		[Token(Token = "0x60015CA")]
		[Address(RVA = "0xA8710C", Offset = "0xA8710C", VA = "0xA8710C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60015CB")]
		[Address(RVA = "0xA87118", Offset = "0xA87118", VA = "0xA87118")]
		set
		{
		}
	}

	[Token(Token = "0x17000246")]
	public bool IsExclusive
	{
		[Token(Token = "0x60015CC")]
		[Address(RVA = "0xA871F4", Offset = "0xA871F4", VA = "0xA871F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60015CD")]
		[Address(RVA = "0xA871FC", Offset = "0xA871FC", VA = "0xA871FC")]
		set
		{
		}
	}

	[Token(Token = "0x17000247")]
	public Dictionary<string, string> CustomData
	{
		[Token(Token = "0x60015CE")]
		[Address(RVA = "0xA8729C", Offset = "0xA8729C", VA = "0xA8729C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60015CF")]
		[Address(RVA = "0xA86B40", Offset = "0xA86B40", VA = "0xA86B40")]
		private set
		{
		}
	}

	[Token(Token = "0x17000248")]
	public string EventID
	{
		[Token(Token = "0x60015D0")]
		[Address(RVA = "0xA872A4", Offset = "0xA872A4", VA = "0xA872A4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000249")]
	[field: Token(Token = "0x40014DC")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835D10", Offset = "0x835D10")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835D10", Offset = "0x835D10")]
	public DateTime CooldownTriggerTimeStamp
	{
		[Token(Token = "0x60015D1")]
		[Address(RVA = "0xA872AC", Offset = "0xA872AC", VA = "0xA872AC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835D98", Offset = "0x835D98")]
		get
		{
			return default;
		}
		[Token(Token = "0x60015D2")]
		[Address(RVA = "0xA872B8", Offset = "0xA872B8", VA = "0xA872B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835DA8", Offset = "0x835DA8")]
		private set
		{
		}
	}

	[Token(Token = "0x1400009C")]
	public event Action<SpecialEvent> OnEventExpired
	{
		[Token(Token = "0x60015D3")]
		[Address(RVA = "0xA872C0", Offset = "0xA872C0", VA = "0xA872C0")]
		add
		{
		}
		[Token(Token = "0x60015D4")]
		[Address(RVA = "0xA873A8", Offset = "0xA873A8", VA = "0xA873A8")]
		remove
		{
		}
	}

	[Token(Token = "0x60015C4")]
	[Address(RVA = "0xA869CC", Offset = "0xA869CC", VA = "0xA869CC")]
	public SpecialEvent(SpecialEventsData.SpecialEventDefinition eventData)
	{
	}

	[Token(Token = "0x60015D5")]
	[Address(RVA = "0xA86BF4", Offset = "0xA86BF4", VA = "0xA86BF4")]
	public void UpdateTime(SpecialEventsData.SpecialEventDefinition eventData)
	{
	}

	[Token(Token = "0x60015D6")]
	[Address(RVA = "0xA874A8", Offset = "0xA874A8", VA = "0xA874A8")]
	public void Initialize()
	{
	}

	[Token(Token = "0x60015D7")]
	[Address(RVA = "0xA87858", Offset = "0xA87858", VA = "0xA87858")]
	public void ExtendDuration(int extensionSeconds)
	{
	}

	[Token(Token = "0x60015D8")]
	[Address(RVA = "0xA87888", Offset = "0xA87888", VA = "0xA87888")]
	public bool HasLiveTrackers()
	{
		return default;
	}

	[Token(Token = "0x60015D9")]
	[Address(RVA = "0xA86C48", Offset = "0xA86C48", VA = "0xA86C48")]
	private void SetupEvent(SpecialEventsData.SpecialEventDefinition eventData)
	{
	}

	[Token(Token = "0x60015DA")]
	[Address(RVA = "0xA878F8", Offset = "0xA878F8", VA = "0xA878F8")]
	public void OnTriggerCompleted(TrackerProgression completedTrigger)
	{
	}

	[Token(Token = "0x60015DB")]
	[Address(RVA = "0xA87B1C", Offset = "0xA87B1C", VA = "0xA87B1C")]
	public void TriggerEvent(SpecialEventsData.SpecialEventDefinition eventData, bool grantReward, bool applyReward)
	{
	}

	[Token(Token = "0x60015DC")]
	[Address(RVA = "0xA87DD8", Offset = "0xA87DD8", VA = "0xA87DD8")]
	public void ApplyReward()
	{
	}

	[Token(Token = "0x60015DD")]
	[Address(RVA = "0xA8751C", Offset = "0xA8751C", VA = "0xA8751C")]
	private void ResetTrackers()
	{
	}

	[Token(Token = "0x60015DE")]
	[Address(RVA = "0xA87C30", Offset = "0xA87C30", VA = "0xA87C30")]
	private void ActivateEffects(SpecialEventsData.SpecialEventDefinition eventData, List<string> effectsIds)
	{
	}

	[Token(Token = "0x60015DF")]
	[Address(RVA = "0xA88718", Offset = "0xA88718", VA = "0xA88718")]
	public bool UpdateTime(DateTime currentTime)
	{
		return default;
	}

	[Token(Token = "0x60015E0")]
	[Address(RVA = "0xA88B6C", Offset = "0xA88B6C", VA = "0xA88B6C")]
	public void Expire()
	{
	}

	[Token(Token = "0x60015E1")]
	[Address(RVA = "0xA88C44", Offset = "0xA88C44", VA = "0xA88C44")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835DB8", Offset = "0x835DB8")]
	private static void _003COnEventExpired_003Em__0(SpecialEvent _)
	{
	}
}
