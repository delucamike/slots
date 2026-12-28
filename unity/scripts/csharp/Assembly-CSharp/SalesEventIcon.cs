using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000360")]
public class SalesEventIcon : SpecialEventIcon
{
	[Token(Token = "0x40014C6")]
	private const string _kIAPTarget = "IAP";

	[Token(Token = "0x40014C7")]
	[FieldOffset(Offset = "0x40")]
	private SpecialEvent _activeSale;

	[Token(Token = "0x40014C8")]
	[FieldOffset(Offset = "0x48")]
	private SpecialEventsData.SpecialEventDefinition _eventDef;

	[Token(Token = "0x40014C9")]
	[FieldOffset(Offset = "0x50")]
	private SpecialEventsEffectsData _effectsDatabase;

	[Token(Token = "0x40014CA")]
	[FieldOffset(Offset = "0x58")]
	private PopupData _popupData;

	[Token(Token = "0x60015B7")]
	[Address(RVA = "0xA34D88", Offset = "0xA34D88", VA = "0xA34D88")]
	public SalesEventIcon()
	{
	}

	[Token(Token = "0x60015B8")]
	[Address(RVA = "0xA34D90", Offset = "0xA34D90", VA = "0xA34D90")]
	private void Awake()
	{
	}

	[Token(Token = "0x60015B9")]
	[Address(RVA = "0xA34E60", Offset = "0xA34E60", VA = "0xA34E60")]
	public void OnClick()
	{
	}

	[Token(Token = "0x60015BA")]
	[Address(RVA = "0xA34FC8", Offset = "0xA34FC8", VA = "0xA34FC8", Slot = "6")]
	protected override void CheckActiveEvents()
	{
	}

	[Token(Token = "0x60015BB")]
	[Address(RVA = "0xA35A24", Offset = "0xA35A24", VA = "0xA35A24", Slot = "8")]
	protected override void ShowFeedback(string eventId)
	{
	}

	[Token(Token = "0x60015BC")]
	[Address(RVA = "0xA35434", Offset = "0xA35434", VA = "0xA35434")]
	private List<string> GetActiveSalesEvents()
	{
		return null;
	}
}
