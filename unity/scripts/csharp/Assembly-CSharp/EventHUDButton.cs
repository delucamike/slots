using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003D8")]
public class EventHUDButton : MonoBehaviour
{
	[Token(Token = "0x40016D5")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x837BA8", Offset = "0x837BA8")]
	public Image EventIcon;

	[Token(Token = "0x40016D6")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x837BE0", Offset = "0x837BE0")]
	public Text EventTimer;

	[NonSerialized]
	[Token(Token = "0x40016D7")]
	[FieldOffset(Offset = "0x28")]
	public SerializedSpecialEventsData.StackedSpecialEventEffect ActiveEffect;

	[Token(Token = "0x40016D8")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public bool UpdateLabelTime;

	[Token(Token = "0x40016D9")]
	[FieldOffset(Offset = "0x38")]
	public DateTime EndTimeStamp;

	[Token(Token = "0x40016DA")]
	[FieldOffset(Offset = "0x48")]
	private SpecialEventsData.SpecialEventDefinition _eventDefinition;

	[Token(Token = "0x40016DB")]
	private const float _kDelayTimerUpdates = 1f;

	[Token(Token = "0x40016DC")]
	private const string _kTabSuffix = "_tab";

	[Token(Token = "0x40016DD")]
	[FieldOffset(Offset = "0x50")]
	private TimeSpan _cachedDuration;

	[Token(Token = "0x40016DE")]
	[FieldOffset(Offset = "0x58")]
	private PopupData.PopupDefinition _popupDef;

	[Token(Token = "0x40016DF")]
	[FieldOffset(Offset = "0x98")]
	private float _elapsedTime;

	[Token(Token = "0x17000272")]
	public virtual SpecialEventsData.SpecialEventDefinition EventDefinition
	{
		[Token(Token = "0x6001819")]
		[Address(RVA = "0x93E21C", Offset = "0x93E21C", VA = "0x93E21C", Slot = "5")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001818")]
		[Address(RVA = "0x93DFE4", Offset = "0x93DFE4", VA = "0x93DFE4", Slot = "4")]
		set
		{
		}
	}

	[Token(Token = "0x6001817")]
	[Address(RVA = "0x93DFDC", Offset = "0x93DFDC", VA = "0x93DFDC")]
	public EventHUDButton()
	{
	}

	[Token(Token = "0x600181A")]
	[Address(RVA = "0x93E224", Offset = "0x93E224", VA = "0x93E224", Slot = "6")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x600181B")]
	[Address(RVA = "0x93E350", Offset = "0x93E350", VA = "0x93E350", Slot = "7")]
	public virtual void OnClick()
	{
	}

	[Token(Token = "0x600181C")]
	[Address(RVA = "0x93E414", Offset = "0x93E414", VA = "0x93E414")]
	protected void AddPopup(DateTime endTimeStamp)
	{
	}

	[Token(Token = "0x600181D")]
	[Address(RVA = "0x93E538", Offset = "0x93E538", VA = "0x93E538", Slot = "8")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x600181E")]
	[Address(RVA = "0x93E230", Offset = "0x93E230", VA = "0x93E230")]
	public void UpdateTimer(DateTime endTimeStamp, bool _isInitiating = false)
	{
	}
}
