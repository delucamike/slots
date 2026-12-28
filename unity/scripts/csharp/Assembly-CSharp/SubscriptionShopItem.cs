using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000387")]
public class SubscriptionShopItem : ShopItem
{
	[Token(Token = "0x40015B9")]
	[FieldOffset(Offset = "0x38")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x8368FC", Offset = "0x8368FC")]
	[SerializeField]
	[ReadOnly]
	private string _loyaltyValueLocalizationKey;

	[Token(Token = "0x40015BA")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[ReadOnly]
	private string _priceLocalizationKey;

	[Token(Token = "0x600168C")]
	[Address(RVA = "0xA425A8", Offset = "0xA425A8", VA = "0xA425A8")]
	public SubscriptionShopItem()
	{
	}

	[Token(Token = "0x600168D")]
	[Address(RVA = "0xA42610", Offset = "0xA42610", VA = "0xA42610", Slot = "4")]
	public override void Setup(ShopManager.ShopItemInfo info)
	{
	}

	[Token(Token = "0x600168E")]
	[Address(RVA = "0xA428C8", Offset = "0xA428C8", VA = "0xA428C8")]
	public void OpenSubscriptionPanel()
	{
	}
}
