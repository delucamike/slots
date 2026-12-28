using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Purchasing;

namespace Bhvr;

[Token(Token = "0x20005E7")]
public class GameSpecificInAppPurchaseDelegate
{
	[Token(Token = "0x4002204")]
	[FieldOffset(Offset = "0x10")]
	public Action<string> OnPurchaseDelivered;

	[Token(Token = "0x4002205")]
	[FieldOffset(Offset = "0x18")]
	public Action<string> OnPurchaseCancelled;

	[Token(Token = "0x4002206")]
	[FieldOffset(Offset = "0x20")]
	public Action<string> OnPurchaseFailedToDeliver;

	[Token(Token = "0x4002207")]
	[FieldOffset(Offset = "0x28")]
	private bool _productRetrieved;

	[Token(Token = "0x4002208")]
	[FieldOffset(Offset = "0x30")]
	private string _adId;

	[Token(Token = "0x4002209")]
	private const string _kIAPAnalyticsSuffix = "_IAP";

	[Token(Token = "0x400220A")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<string, object> _customValidationPerAnalyticsData;

	[Token(Token = "0x17000301")]
	public bool ProductRetrieved
	{
		[Token(Token = "0x600220D")]
		[Address(RVA = "0x1920B64", Offset = "0x1920B64", VA = "0x1920B64")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600220C")]
	[Address(RVA = "0x1920AF4", Offset = "0x1920AF4", VA = "0x1920AF4")]
	public GameSpecificInAppPurchaseDelegate()
	{
	}

	[Token(Token = "0x600220E")]
	[Address(RVA = "0x1920B6C", Offset = "0x1920B6C", VA = "0x1920B6C")]
	private void AddProductsToConfigurationBuilder(ref ConfigurationBuilder configurationBuilder)
	{
	}

	[Token(Token = "0x600220F")]
	[Address(RVA = "0x1921240", Offset = "0x1921240", VA = "0x1921240")]
	private void ShouldValidatePurchase(Product product, ref bool validatePurchase)
	{
	}

	[Token(Token = "0x6002210")]
	[Address(RVA = "0x19212B4", Offset = "0x19212B4", VA = "0x19212B4")]
	private void FillAnalyticsCustomData(Product product, Dictionary<string, object> customPerAnalyticsData)
	{
	}

	[Token(Token = "0x6002211")]
	[Address(RVA = "0x1921D58", Offset = "0x1921D58", VA = "0x1921D58")]
	private void AddNewProducts(ref HashSet<ProductDefinition> productsToRefresh)
	{
	}

	[Token(Token = "0x6002212")]
	[Address(RVA = "0x192291C", Offset = "0x192291C", VA = "0x192291C")]
	private void OnProductsRetrieved(ProductCollection products)
	{
	}

	[Token(Token = "0x6002213")]
	[Address(RVA = "0x1923484", Offset = "0x1923484", VA = "0x1923484")]
	private void DeliverPurchasedProduct(Product product, ref bool success)
	{
	}

	[Token(Token = "0x6002214")]
	[Address(RVA = "0x1923BF0", Offset = "0x1923BF0", VA = "0x1923BF0")]
	private void PurchaseCancelled(Product product)
	{
	}

	[Token(Token = "0x6002215")]
	[Address(RVA = "0x1923CAC", Offset = "0x1923CAC", VA = "0x1923CAC")]
	public void DeliverProductPurchasedWithEllenPoints(string productId, EllenPointsPacksData.EllenPointsPackDefinition packDefinition, ref bool success)
	{
	}

	[Token(Token = "0x6002216")]
	[Address(RVA = "0x1921214", Offset = "0x1921214", VA = "0x1921214")]
	private ProductType ConvertType(IAPData.ProductType type)
	{
		return default;
	}

	[Token(Token = "0x6002217")]
	[Address(RVA = "0x1923F58", Offset = "0x1923F58", VA = "0x1923F58")]
	public void ShouldValidatePurchaseWrapper(Product product, ref bool validatePurchase)
	{
	}

	[Token(Token = "0x6002218")]
	[Address(RVA = "0x1923F5C", Offset = "0x1923F5C", VA = "0x1923F5C")]
	public void FillAnalyticsCustomDataWrapper(Product product, Dictionary<string, object> customPerAnalyticsData)
	{
	}

	[Token(Token = "0x6002219")]
	[Address(RVA = "0x1923F60", Offset = "0x1923F60", VA = "0x1923F60")]
	public void AddProductsToConfigurationBuilderWrapper(ref ConfigurationBuilder configurationBuilder)
	{
	}

	[Token(Token = "0x600221A")]
	[Address(RVA = "0x1923F64", Offset = "0x1923F64", VA = "0x1923F64")]
	public void AddNewProductsWrapper(ref HashSet<ProductDefinition> productsToRefresh)
	{
	}

	[Token(Token = "0x600221B")]
	[Address(RVA = "0x1923F68", Offset = "0x1923F68", VA = "0x1923F68")]
	public void OnProductsRetrievedWrapper(ProductCollection products)
	{
	}

	[Token(Token = "0x600221C")]
	[Address(RVA = "0x1923F6C", Offset = "0x1923F6C", VA = "0x1923F6C")]
	public void DeliverPurchasedProductWrapper(Product product, ref bool success)
	{
	}

	[Token(Token = "0x600221D")]
	[Address(RVA = "0x1923F70", Offset = "0x1923F70", VA = "0x1923F70")]
	public void PurchaseCancelledWrapper(Product product)
	{
	}

	[Token(Token = "0x600221E")]
	[Address(RVA = "0x1923F74", Offset = "0x1923F74", VA = "0x1923F74")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84502C", Offset = "0x84502C")]
	private void _003CAddProductsToConfigurationBuilder_003Em__0(string adId, bool trackingEnabled, string error)
	{
	}
}
