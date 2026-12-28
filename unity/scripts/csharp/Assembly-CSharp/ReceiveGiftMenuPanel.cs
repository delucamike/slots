using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000457")]
public class ReceiveGiftMenuPanel : BasePanel<ReceiveGiftMenuPanel>
{
	[Token(Token = "0x4001A1F")]
	[FieldOffset(Offset = "0xA8")]
	public Text PopupTitle;

	[Token(Token = "0x4001A20")]
	[FieldOffset(Offset = "0xB0")]
	public Text AcceptBtnText;

	[Token(Token = "0x4001A21")]
	[FieldOffset(Offset = "0xB8")]
	public Transform GiftListParent;

	[Token(Token = "0x4001A22")]
	[FieldOffset(Offset = "0xC0")]
	public GameObject GiftItemPrefab;

	[Token(Token = "0x4001A23")]
	[FieldOffset(Offset = "0xC8")]
	public Text NoGiftsNoticeText;

	[Token(Token = "0x4001A24")]
	[FieldOffset(Offset = "0xD0")]
	private List<ReceiveGiftFacebookItem> _receivedGiftsList;

	[Token(Token = "0x17000282")]
	public List<ReceiveGiftFacebookItem> ReceivedGifts
	{
		[Token(Token = "0x6001B0C")]
		[Address(RVA = "0x9A4038", Offset = "0x9A4038", VA = "0x9A4038")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001B0B")]
	[Address(RVA = "0x9A4040", Offset = "0x9A4040", VA = "0x9A4040")]
	public ReceiveGiftMenuPanel()
	{
	}

	[Token(Token = "0x6001B0D")]
	[Address(RVA = "0x9A40B8", Offset = "0x9A40B8", VA = "0x9A40B8", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001B0E")]
	[Address(RVA = "0x9A42F8", Offset = "0x9A42F8", VA = "0x9A42F8", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001B0F")]
	[Address(RVA = "0x9A4320", Offset = "0x9A4320", VA = "0x9A4320")]
	private void ResetGiftList()
	{
	}

	[Token(Token = "0x6001B10")]
	[Address(RVA = "0x9A443C", Offset = "0x9A443C", VA = "0x9A443C", Slot = "15")]
	public override void OnCloseClicked()
	{
	}

	[Token(Token = "0x6001B11")]
	[Address(RVA = "0x9A41F8", Offset = "0x9A41F8", VA = "0x9A41F8")]
	private void CheckIfGiftsReceived()
	{
	}

	[Token(Token = "0x6001B12")]
	[Address(RVA = "0x9A44D8", Offset = "0x9A44D8", VA = "0x9A44D8")]
	private void FillGiftList()
	{
	}

	[Token(Token = "0x6001B13")]
	[Address(RVA = "0x9A4C24", Offset = "0x9A4C24", VA = "0x9A4C24")]
	public void OnAcceptAndSendClicked()
	{
	}

	[Token(Token = "0x6001B14")]
	[Address(RVA = "0x99937C", Offset = "0x99937C", VA = "0x99937C")]
	public void UpdateGiftsAvailable()
	{
	}
}
