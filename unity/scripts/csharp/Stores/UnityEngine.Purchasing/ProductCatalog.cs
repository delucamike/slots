using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x2000068")]
public class ProductCatalog
{
	[Token(Token = "0x400013F")]
	[FieldOffset(Offset = "0x0")]
	private static IProductCatalogImpl instance;

	[Token(Token = "0x4000140")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private List<ProductCatalogItem> products;

	[Token(Token = "0x1700001E")]
	public ICollection<ProductCatalogItem> allProducts
	{
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x199E6C8", Offset = "0x199E6C8", VA = "0x199E6C8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600016C")]
	[Address(RVA = "0x19A8BD0", Offset = "0x19A8BD0", VA = "0x19A8BD0")]
	internal static void Initialize()
	{
	}

	[Token(Token = "0x600016D")]
	[Address(RVA = "0x19A8C80", Offset = "0x19A8C80", VA = "0x19A8C80")]
	public static void Initialize(IProductCatalogImpl productCatalogImpl)
	{
	}

	[Token(Token = "0x600016E")]
	[Address(RVA = "0x19A8CD4", Offset = "0x19A8CD4", VA = "0x19A8CD4")]
	public static ProductCatalog Deserialize(string catalogJSON)
	{
		return null;
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x19A8D28", Offset = "0x19A8D28", VA = "0x19A8D28")]
	public static ProductCatalog FromTextAsset(TextAsset asset)
	{
		return null;
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0x199E608", Offset = "0x199E608", VA = "0x199E608")]
	public static ProductCatalog LoadDefaultCatalog()
	{
		return null;
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0x19A8D5C", Offset = "0x19A8D5C", VA = "0x19A8D5C")]
	public ProductCatalog()
	{
	}
}
