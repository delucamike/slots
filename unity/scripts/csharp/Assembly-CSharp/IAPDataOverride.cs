using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000C2")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x81D69C", Offset = "0x81D69C")]
public class IAPDataOverride : BaseDatabase
{
	[Serializable]
	[Token(Token = "0x20000C3")]
	public class ProductOverride
	{
		[Token(Token = "0x4000412")]
		[FieldOffset(Offset = "0x10")]
		public string OverrideId;

		[Token(Token = "0x4000413")]
		[FieldOffset(Offset = "0x18")]
		public MirrorsCache.RuntimeTargetPlatform Platform;

		[Token(Token = "0x4000414")]
		[FieldOffset(Offset = "0x1C")]
		public bool LiveServer;

		[Token(Token = "0x4000415")]
		[FieldOffset(Offset = "0x20")]
		public IAPData.ProductInfo Product;

		[Token(Token = "0x600050F")]
		[Address(RVA = "0x9C75C8", Offset = "0x9C75C8", VA = "0x9C75C8")]
		public ProductOverride()
		{
		}
	}

	[Token(Token = "0x4000410")]
	private const string _kLive = "Live";

	[Token(Token = "0x4000411")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<ProductOverride> _productOverrides;

	[Token(Token = "0x600050D")]
	[Address(RVA = "0x9C74C4", Offset = "0x9C74C4", VA = "0x9C74C4")]
	public IAPDataOverride()
	{
	}

	[Token(Token = "0x600050E")]
	[Address(RVA = "0x9C7084", Offset = "0x9C7084", VA = "0x9C7084")]
	public IAPData.ProductInfo GetProductInfo(string id)
	{
		return null;
	}
}
