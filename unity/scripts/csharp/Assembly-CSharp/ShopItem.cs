using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000386")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x836820", Offset = "0x836820")]
public class ShopItem : MonoBehaviour
{
	[Token(Token = "0x40015B5")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836884", Offset = "0x836884")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x836884", Offset = "0x836884")]
	private Action<string> m_OnPurchase;

	[Token(Token = "0x40015B6")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8368C0", Offset = "0x8368C0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8368C0", Offset = "0x8368C0")]
	private Action m_OnFailBuySubscriberOffer;

	[Token(Token = "0x40015B7")]
	[FieldOffset(Offset = "0x28")]
	protected ShopManager.ShopItemInfo _shopItemInfo;

	[Token(Token = "0x40015B8")]
	[FieldOffset(Offset = "0x30")]
	private ShopDisplayContent _content;

	[Token(Token = "0x1700024F")]
	public string ProductId
	{
		[Token(Token = "0x6001686")]
		[Address(RVA = "0x9836E8", Offset = "0x9836E8", VA = "0x9836E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000A5")]
	public event Action<string> OnPurchase
	{
		[Token(Token = "0x6001682")]
		[Address(RVA = "0x983348", Offset = "0x983348", VA = "0x983348")]
		add
		{
		}
		[Token(Token = "0x6001683")]
		[Address(RVA = "0x983430", Offset = "0x983430", VA = "0x983430")]
		remove
		{
		}
	}

	[Token(Token = "0x140000A6")]
	public event Action OnFailBuySubscriberOffer
	{
		[Token(Token = "0x6001684")]
		[Address(RVA = "0x983518", Offset = "0x983518", VA = "0x983518")]
		add
		{
		}
		[Token(Token = "0x6001685")]
		[Address(RVA = "0x983600", Offset = "0x983600", VA = "0x983600")]
		remove
		{
		}
	}

	[Token(Token = "0x6001681")]
	[Address(RVA = "0x983340", Offset = "0x983340", VA = "0x983340")]
	public ShopItem()
	{
	}

	[Token(Token = "0x6001687")]
	[Address(RVA = "0x983710", Offset = "0x983710", VA = "0x983710", Slot = "4")]
	public virtual void Setup(ShopManager.ShopItemInfo info)
	{
	}

	[Token(Token = "0x6001688")]
	[Address(RVA = "0x9837DC", Offset = "0x9837DC", VA = "0x9837DC")]
	public void SetPriceText(string text)
	{
	}

	[Token(Token = "0x6001689")]
	[Address(RVA = "0x983824", Offset = "0x983824", VA = "0x983824")]
	public void SetLoyaltyText(string text)
	{
	}

	[Token(Token = "0x600168A")]
	[Address(RVA = "0x983854", Offset = "0x983854", VA = "0x983854")]
	public void Purchase()
	{
	}

	[Token(Token = "0x600168B")]
	[Address(RVA = "0x980BA4", Offset = "0x980BA4", VA = "0x980BA4")]
	public void AddTag(string tag, Color tagColor)
	{
	}
}
