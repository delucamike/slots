using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200035F")]
public class PartyXPEventIcon : SpecialEventIcon
{
	[Token(Token = "0x40014C4")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private UIXPController _xpBar;

	[Token(Token = "0x40014C5")]
	private const string _kXPTarget = "XP";

	[Token(Token = "0x60015B3")]
	[Address(RVA = "0x186AAAC", Offset = "0x186AAAC", VA = "0x186AAAC")]
	public PartyXPEventIcon()
	{
	}

	[Token(Token = "0x60015B4")]
	[Address(RVA = "0x186AAB4", Offset = "0x186AAB4", VA = "0x186AAB4", Slot = "8")]
	protected override void ShowFeedback(string eventId)
	{
	}

	[Token(Token = "0x60015B5")]
	[Address(RVA = "0x186AEF4", Offset = "0x186AEF4", VA = "0x186AEF4", Slot = "9")]
	protected override void RemoveFeedback()
	{
	}

	[Token(Token = "0x60015B6")]
	[Address(RVA = "0x186AC1C", Offset = "0x186AC1C", VA = "0x186AC1C")]
	private SerializedSpecialEventsData.StackedSpecialEventEffect GetPartyXPEffect(SpecialEvent specialEvent)
	{
		return null;
	}
}
