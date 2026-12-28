using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000384")]
public class ShopContent : MonoBehaviour
{
	[Token(Token = "0x4001595")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	protected GameObject _prefabShopItem;

	[Token(Token = "0x4001596")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected GameObject _prefabEllenPointsShopItem;

	[Token(Token = "0x4001597")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected GameObject _prefabSpecialItem;

	[Token(Token = "0x4001598")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	protected Transform _itemsParent;

	[Token(Token = "0x4001599")]
	[FieldOffset(Offset = "0x38")]
	protected List<GameObject> _items;

	[Token(Token = "0x1700024D")]
	public List<GameObject> Items
	{
		[Token(Token = "0x6001671")]
		[Address(RVA = "0x9802AC", Offset = "0x9802AC", VA = "0x9802AC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001670")]
	[Address(RVA = "0x98023C", Offset = "0x98023C", VA = "0x98023C")]
	public ShopContent()
	{
	}

	[Token(Token = "0x6001672")]
	[Address(RVA = "0x9802B4", Offset = "0x9802B4", VA = "0x9802B4", Slot = "4")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x6001673")]
	[Address(RVA = "0x980354", Offset = "0x980354", VA = "0x980354")]
	public void Clear()
	{
	}

	[Token(Token = "0x6001674")]
	[Address(RVA = "0x9804A4", Offset = "0x9804A4", VA = "0x9804A4")]
	public ShopItem CreateAndSetupNewShopItem(ShopManager.ShopItemInfo shopItemInfo, object productInfo)
	{
		return null;
	}

	[Token(Token = "0x6001675")]
	[Address(RVA = "0x9805C0", Offset = "0x9805C0", VA = "0x9805C0")]
	private ConsumableShopItem CreateConsumable(ShopManager.ShopItemInfo shopItemInfo, object productInfo)
	{
		return null;
	}

	[Token(Token = "0x6001676")]
	[Address(RVA = "0x980994", Offset = "0x980994", VA = "0x980994")]
	private SubscriptionShopItem CreateSubscription(ShopManager.ShopItemInfo shopItemInfo)
	{
		return null;
	}

	[Token(Token = "0x6001677")]
	[Address(RVA = "0x980A5C", Offset = "0x980A5C", VA = "0x980A5C")]
	private void SetupNewItem(ShopItem item, ShopManager.ShopItemInfo shopItemInfo)
	{
	}
}
