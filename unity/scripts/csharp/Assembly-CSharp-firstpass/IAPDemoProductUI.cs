using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

[Token(Token = "0x2000088")]
public class IAPDemoProductUI : MonoBehaviour
{
	[Token(Token = "0x40001FA")]
	[FieldOffset(Offset = "0x18")]
	public Button purchaseButton;

	[Token(Token = "0x40001FB")]
	[FieldOffset(Offset = "0x20")]
	public Button receiptButton;

	[Token(Token = "0x40001FC")]
	[FieldOffset(Offset = "0x28")]
	public Text titleText;

	[Token(Token = "0x40001FD")]
	[FieldOffset(Offset = "0x30")]
	public Text descriptionText;

	[Token(Token = "0x40001FE")]
	[FieldOffset(Offset = "0x38")]
	public Text priceText;

	[Token(Token = "0x40001FF")]
	[FieldOffset(Offset = "0x40")]
	public Text statusText;

	[Token(Token = "0x4000200")]
	[FieldOffset(Offset = "0x48")]
	private string m_ProductID;

	[Token(Token = "0x4000201")]
	[FieldOffset(Offset = "0x50")]
	private Action<string> m_PurchaseCallback;

	[Token(Token = "0x4000202")]
	[FieldOffset(Offset = "0x58")]
	private string m_Receipt;

	[Token(Token = "0x600035B")]
	[Address(RVA = "0xD42998", Offset = "0xD42998", VA = "0xD42998")]
	public IAPDemoProductUI()
	{
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0xD41D8C", Offset = "0xD41D8C", VA = "0xD41D8C")]
	public void SetProduct(Product p, Action<string> purchaseCallback)
	{
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0xD420E8", Offset = "0xD420E8", VA = "0xD420E8")]
	public void SetPendingTime(int secondsRemaining)
	{
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0xD429A0", Offset = "0xD429A0", VA = "0xD429A0")]
	public void PurchaseButtonClick()
	{
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0xD42A50", Offset = "0xD42A50", VA = "0xD42A50")]
	public void ReceiptButtonClick()
	{
	}
}
