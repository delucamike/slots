using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000465")]
public class SpecialEventPopup_HotPanel : EventChallengePopup<SpecialEventPopup_HotPanel>
{
	[Token(Token = "0x4001ABC")]
	[FieldOffset(Offset = "0x1A0")]
	public GameObject BoxDisplay;

	[Token(Token = "0x4001ABD")]
	[FieldOffset(Offset = "0x1A8")]
	public GameObject WheelDisplay;

	[Token(Token = "0x4001ABE")]
	[FieldOffset(Offset = "0x1B0")]
	public GameObject JackpotDisplay;

	[Token(Token = "0x6001BA4")]
	[Address(RVA = "0xA90920", Offset = "0xA90920", VA = "0xA90920")]
	public SpecialEventPopup_HotPanel()
	{
	}

	[Token(Token = "0x6001BA5")]
	[Address(RVA = "0xA90970", Offset = "0xA90970", VA = "0xA90970", Slot = "21")]
	protected override void OnPopulate()
	{
	}
}
