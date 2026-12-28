using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200037A")]
public abstract class SpecialEventIcon : MonoBehaviour
{
	[Token(Token = "0x4001527")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	protected GameObject _icon;

	[Token(Token = "0x4001528")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private SpecialEventsData.DisplayLocation _displayLocation;

	[Token(Token = "0x4001529")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	protected bool _shouldActivateIconUponEventReception;

	[Token(Token = "0x400152A")]
	[FieldOffset(Offset = "0x28")]
	protected SpecialEventsData _specialEventsDB;

	[Token(Token = "0x400152B")]
	[FieldOffset(Offset = "0x30")]
	protected EventTimerUpdate _timerUpdate;

	[Token(Token = "0x400152C")]
	[FieldOffset(Offset = "0x38")]
	protected List<string> _activeEventsIDs;

	[Token(Token = "0x6001615")]
	[Address(RVA = "0xA89860", Offset = "0xA89860", VA = "0xA89860")]
	protected SpecialEventIcon()
	{
	}

	[Token(Token = "0x6001616")]
	[Address(RVA = "0xA898D8", Offset = "0xA898D8", VA = "0xA898D8", Slot = "4")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x6001617")]
	[Address(RVA = "0xA89D3C", Offset = "0xA89D3C", VA = "0xA89D3C", Slot = "5")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6001618")]
	[Address(RVA = "0xA8A298", Offset = "0xA8A298", VA = "0xA8A298")]
	private void OnNewEventReceived(SpecialEventsData.SpecialEventDefinition eventDef)
	{
	}

	[Token(Token = "0x6001619")]
	[Address(RVA = "0xA8A2A4", Offset = "0xA8A2A4", VA = "0xA8A2A4")]
	private void OnEventRemoved(SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x600161A")]
	[Address(RVA = "0xA8A2B0", Offset = "0xA8A2B0", VA = "0xA8A2B0", Slot = "6")]
	protected virtual void CheckActiveEvents()
	{
	}

	[Token(Token = "0x600161B")]
	[Address(RVA = "0xA8A70C", Offset = "0xA8A70C", VA = "0xA8A70C", Slot = "7")]
	protected virtual bool CheckEventLocation(SpecialEvent specialEvent)
	{
		return default;
	}

	[Token(Token = "0x600161C")]
	protected abstract void ShowFeedback(string eventId);

	[Token(Token = "0x600161D")]
	[Address(RVA = "0xA8A934", Offset = "0xA8A934", VA = "0xA8A934", Slot = "9")]
	protected virtual void RemoveFeedback()
	{
	}

	[Token(Token = "0x600161E")]
	[Address(RVA = "0xA8A938", Offset = "0xA8A938", VA = "0xA8A938")]
	protected void OnEventExpire(SpecialEvent specialEvent)
	{
	}
}
