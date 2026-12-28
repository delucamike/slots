using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004AF")]
public class EventPopupTimer : MonoBehaviour
{
	[Token(Token = "0x4001CCA")]
	[FieldOffset(Offset = "0x18")]
	public Text TimeLeftDisplay;

	[Token(Token = "0x4001CCB")]
	private const float _kDelayTimerUpdate = 1f;

	[Token(Token = "0x4001CCC")]
	[FieldOffset(Offset = "0x20")]
	private float _elapsedTime;

	[Token(Token = "0x4001CCD")]
	[FieldOffset(Offset = "0x28")]
	private TimeSpan _timespan;

	[Token(Token = "0x4001CCE")]
	[FieldOffset(Offset = "0x30")]
	private IPopupDefinitionProvider _popupDefProvider;

	[Token(Token = "0x4001CCF")]
	[FieldOffset(Offset = "0x38")]
	private ISpecialEventDefinitionProvider _eventDefProvider;

	[Token(Token = "0x4001CD0")]
	[FieldOffset(Offset = "0x40")]
	private DateTime _endTime;

	[Token(Token = "0x6001D5E")]
	[Address(RVA = "0x9F5620", Offset = "0x9F5620", VA = "0x9F5620")]
	public EventPopupTimer()
	{
	}

	[Token(Token = "0x6001D5F")]
	[Address(RVA = "0x9F5628", Offset = "0x9F5628", VA = "0x9F5628")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D60")]
	[Address(RVA = "0x9F5808", Offset = "0x9F5808", VA = "0x9F5808")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001D61")]
	[Address(RVA = "0x9F5898", Offset = "0x9F5898", VA = "0x9F5898")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D62")]
	[Address(RVA = "0x9F5A4C", Offset = "0x9F5A4C", VA = "0x9F5A4C")]
	private void OnPopupDefinitionProvided(PopupData.PopupDefinition def)
	{
	}

	[Token(Token = "0x6001D63")]
	[Address(RVA = "0x9F5A90", Offset = "0x9F5A90", VA = "0x9F5A90")]
	private void OnEventDefinitionProvided(SpecialEvent.SpecialEventPopupDefinition def)
	{
	}

	[Token(Token = "0x6001D64")]
	[Address(RVA = "0x9F5B30", Offset = "0x9F5B30", VA = "0x9F5B30")]
	private void Update()
	{
	}
}
