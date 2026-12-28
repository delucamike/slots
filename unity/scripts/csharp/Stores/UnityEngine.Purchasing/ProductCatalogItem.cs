using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x2000066")]
public class ProductCatalogItem
{
	[Token(Token = "0x4000135")]
	[FieldOffset(Offset = "0x10")]
	public string id;

	[Token(Token = "0x4000136")]
	[FieldOffset(Offset = "0x18")]
	public ProductType type;

	[Token(Token = "0x4000137")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<StoreID> storeIDs;

	[Token(Token = "0x4000138")]
	[FieldOffset(Offset = "0x28")]
	public LocalizedProductDescription defaultDescription;

	[Token(Token = "0x4000139")]
	[FieldOffset(Offset = "0x30")]
	public int applePriceTier;

	[Token(Token = "0x400013A")]
	[FieldOffset(Offset = "0x34")]
	public int xiaomiPriceTier;

	[Token(Token = "0x400013B")]
	[FieldOffset(Offset = "0x38")]
	public Price googlePrice;

	[Token(Token = "0x400013C")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private List<LocalizedProductDescription> descriptions;

	[Token(Token = "0x400013D")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private List<ProductCatalogPayout> payouts;

	[Token(Token = "0x1700001D")]
	public ICollection<StoreID> allStoreIDs
	{
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x19A8EC8", Offset = "0x19A8EC8", VA = "0x19A8EC8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000167")]
	[Address(RVA = "0x19A8ED0", Offset = "0x19A8ED0", VA = "0x19A8ED0")]
	public LocalizedProductDescription GetDescription(TranslationLocale locale)
	{
		return null;
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0x19A8FA4", Offset = "0x19A8FA4", VA = "0x19A8FA4")]
	public ProductCatalogItem()
	{
	}
}
