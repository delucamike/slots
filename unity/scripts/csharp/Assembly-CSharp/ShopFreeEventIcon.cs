using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000361")]
public class ShopFreeEventIcon : SpecialEventIcon
{
	[Token(Token = "0x40014CB")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private GameObject _shopButton;

	[Token(Token = "0x40014CC")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private GameObject _freeButton;

	[Token(Token = "0x40014CD")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private GameObject _freeTooltip;

	[Token(Token = "0x40014CE")]
	[FieldOffset(Offset = "0x58")]
	private bool _canShowFreeButton;

	[Token(Token = "0x40014CF")]
	[FieldOffset(Offset = "0x59")]
	private bool _isShopOpen;

	[Token(Token = "0x40014D0")]
	[FieldOffset(Offset = "0x5A")]
	private bool _resetShopButton;

	[Token(Token = "0x60015BD")]
	[Address(RVA = "0x9826B8", Offset = "0x9826B8", VA = "0x9826B8")]
	public ShopFreeEventIcon()
	{
	}

	[Token(Token = "0x60015BE")]
	[Address(RVA = "0x9826C0", Offset = "0x9826C0", VA = "0x9826C0")]
	public void Awake()
	{
	}

	[Token(Token = "0x60015BF")]
	[Address(RVA = "0x982A98", Offset = "0x982A98", VA = "0x982A98", Slot = "8")]
	protected override void ShowFeedback(string eventId)
	{
	}

	[Token(Token = "0x60015C0")]
	[Address(RVA = "0x982C84", Offset = "0x982C84", VA = "0x982C84", Slot = "9")]
	protected override void RemoveFeedback()
	{
	}

	[Token(Token = "0x60015C1")]
	[Address(RVA = "0x982DE4", Offset = "0x982DE4", VA = "0x982DE4", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60015C2")]
	[Address(RVA = "0x983120", Offset = "0x983120", VA = "0x983120")]
	private void ShopOpened()
	{
	}

	[Token(Token = "0x60015C3")]
	[Address(RVA = "0x98312C", Offset = "0x98312C", VA = "0x98312C")]
	private void ShopClosed()
	{
	}
}
