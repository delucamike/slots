using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x2000151")]
public class FriendIconComponent : ProgressIconContent
{
	[Token(Token = "0x40005E1")]
	private const string _kDefaultFriendName = "DefaultFriendName";

	[Token(Token = "0x40005E2")]
	private const string _kGiftCooldownTitle = "Popup_FB_Gifting_Cooldown_title";

	[Token(Token = "0x40005E3")]
	private const string _kGiftCooldownDesc = "Popup_FB_Gifting_Cooldown_desc";

	[Token(Token = "0x40005E4")]
	[FieldOffset(Offset = "0x70")]
	private PlayerIconComponent _playerIcon;

	[Token(Token = "0x40005E5")]
	[FieldOffset(Offset = "0x78")]
	private FriendIconNotification _scrollBox;

	[Token(Token = "0x40005E6")]
	[FieldOffset(Offset = "0x80")]
	private List<FriendStackItem> _friendsStacked;

	[Token(Token = "0x40005E7")]
	[FieldOffset(Offset = "0x88")]
	public Button SendGift;

	[Token(Token = "0x40005E8")]
	[FieldOffset(Offset = "0x90")]
	public Button GiftSent;

	[Token(Token = "0x600068F")]
	[Address(RVA = "0x18E60C0", Offset = "0x18E60C0", VA = "0x18E60C0")]
	public FriendIconComponent()
	{
	}

	[Token(Token = "0x6000690")]
	[Address(RVA = "0x18E6130", Offset = "0x18E6130", VA = "0x18E6130")]
	public bool ContainsStackedFriend(string socialID)
	{
		return default;
	}

	[Token(Token = "0x6000691")]
	[Address(RVA = "0x18E6240", Offset = "0x18E6240", VA = "0x18E6240")]
	public void SetFriends(List<string> iconNodes, bool isDouble, bool showPlayer)
	{
	}

	[Token(Token = "0x6000692")]
	[Address(RVA = "0x18E6FE4", Offset = "0x18E6FE4", VA = "0x18E6FE4")]
	private void SetIconDisplayInfo(SerializedLocalData.FriendDisplayInfo friend)
	{
	}

	[Token(Token = "0x6000693")]
	[Address(RVA = "0x18E7550", Offset = "0x18E7550", VA = "0x18E7550")]
	public void OnSendGiftClicked()
	{
	}

	[Token(Token = "0x6000694")]
	[Address(RVA = "0x18E7AEC", Offset = "0x18E7AEC", VA = "0x18E7AEC")]
	public void UpdateGiftButton(bool giftSent)
	{
	}

	[Token(Token = "0x6000695")]
	[Address(RVA = "0x18E7330", Offset = "0x18E7330", VA = "0x18E7330")]
	public void UpdateGiftButton(SerializedLocalData.FriendDisplayInfo friend)
	{
	}

	[Token(Token = "0x6000696")]
	[Address(RVA = "0x18E7C14", Offset = "0x18E7C14", VA = "0x18E7C14")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EC14", Offset = "0x81EC14")]
	private void _003CSetFriends_003Em__0()
	{
	}
}
