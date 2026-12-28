using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000BD")]
public class IAPData : DesignDataHandler
{
	[Token(Token = "0x20000BE")]
	public enum ProductType
	{
		[Token(Token = "0x40003F9")]
		Consumable,
		[Token(Token = "0x40003FA")]
		NonConsumable,
		[Token(Token = "0x40003FB")]
		AutoRenewableSubscription,
		[Token(Token = "0x40003FC")]
		NonRenewingSubscription
	}

	[Serializable]
	[Token(Token = "0x20000BF")]
	public class ProductInfo
	{
		[Token(Token = "0x40003FD")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[NonSerialized]
		[Token(Token = "0x40003FE")]
		[FieldOffset(Offset = "0x18")]
		public string AliasId;

		[Token(Token = "0x40003FF")]
		[FieldOffset(Offset = "0x20")]
		public string Icon;

		[Token(Token = "0x4000400")]
		[FieldOffset(Offset = "0x28")]
		public string Name;

		[Token(Token = "0x4000401")]
		[FieldOffset(Offset = "0x30")]
		public string Description;

		[Token(Token = "0x4000402")]
		[FieldOffset(Offset = "0x38")]
		public ProductType Type;

		[Token(Token = "0x4000403")]
		[FieldOffset(Offset = "0x3C")]
		public bool InShop;

		[Token(Token = "0x4000404")]
		[FieldOffset(Offset = "0x40")]
		public string Tag;

		[Token(Token = "0x4000405")]
		[FieldOffset(Offset = "0x48")]
		public string TagColor;

		[Token(Token = "0x4000406")]
		[FieldOffset(Offset = "0x50")]
		public bool IsLevelDependent;

		[Token(Token = "0x4000407")]
		[FieldOffset(Offset = "0x58")]
		public double BaseCreditsModifier;

		[Token(Token = "0x4000408")]
		[FieldOffset(Offset = "0x60")]
		public string RewardId;

		[Token(Token = "0x4000409")]
		[FieldOffset(Offset = "0x68")]
		public string ShopId;

		[Token(Token = "0x400040A")]
		[FieldOffset(Offset = "0x70")]
		public int Order;

		[Token(Token = "0x400040B")]
		[FieldOffset(Offset = "0x74")]
		public bool IsSubscriberOnly;

		[Token(Token = "0x400040C")]
		[FieldOffset(Offset = "0x78")]
		public float Price;

		[NonSerialized]
		[Token(Token = "0x400040D")]
		[FieldOffset(Offset = "0x80")]
		public string LocalizedPrice;

		[NonSerialized]
		[Token(Token = "0x400040E")]
		[FieldOffset(Offset = "0x88")]
		public bool Available;

		[NonSerialized]
		[Token(Token = "0x400040F")]
		[FieldOffset(Offset = "0x90")]
		public string CurrencyCode;

		[Token(Token = "0x600050A")]
		[Address(RVA = "0x9C746C", Offset = "0x9C746C", VA = "0x9C746C")]
		public ProductInfo()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000C0")]
	public class IAPDataDictionaryValue : SerializedDictionary.Data<string, ProductInfo>
	{
		[Serializable]
		[Token(Token = "0x20000C1")]
		public new class Dictionary : Dictionary<IAPDataDictionaryValue>
		{
			[Token(Token = "0x600050C")]
			[Address(RVA = "0x9C6E50", Offset = "0x9C6E50", VA = "0x9C6E50")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600050B")]
		[Address(RVA = "0x9C741C", Offset = "0x9C741C", VA = "0x9C741C")]
		public IAPDataDictionaryValue()
		{
		}
	}

	[Token(Token = "0x40003F4")]
	public const string kEllenPointsCurrency = "EllenPoints";

	[Token(Token = "0x40003F5")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private IAPDataDictionaryValue.Dictionary _productsCheckData;

	[Token(Token = "0x40003F6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[HideInInspector]
	private List<ProductInfo> _productsData;

	[NonSerialized]
	[Token(Token = "0x40003F7")]
	[FieldOffset(Offset = "0x28")]
	private List<ProductInfo> _sortedProducts;

	[Token(Token = "0x6000507")]
	[Address(RVA = "0x9C6DA4", Offset = "0x9C6DA4", VA = "0x9C6DA4")]
	public IAPData()
	{
	}

	[Token(Token = "0x6000508")]
	[Address(RVA = "0x9C6EA0", Offset = "0x9C6EA0", VA = "0x9C6EA0")]
	public List<ProductInfo> GetSortedProductsInShop()
	{
		return null;
	}

	[Token(Token = "0x6000509")]
	[Address(RVA = "0x9C72DC", Offset = "0x9C72DC", VA = "0x9C72DC")]
	public ProductInfo GetSubscriptionProduct()
	{
		return null;
	}
}
