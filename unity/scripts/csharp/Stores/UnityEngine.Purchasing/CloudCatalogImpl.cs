using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000058")]
public class CloudCatalogImpl
{
	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x10")]
	private IAsyncWebUtil m_AsyncUtil;

	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x18")]
	private string m_CacheFileName;

	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x20")]
	private ILogger m_Logger;

	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x28")]
	private string m_CatalogURL;

	[Token(Token = "0x40000F5")]
	[FieldOffset(Offset = "0x30")]
	private string m_StoreName;

	[Token(Token = "0x40000F6")]
	private const int kMaxRetryDelayInSeconds = 300;

	[Token(Token = "0x40000F7")]
	private const string kCatalogURL = "https://catalog.iap.cloud.unity3d.com";

	[Token(Token = "0x6000134")]
	[Address(RVA = "0x199ADA0", Offset = "0x199ADA0", VA = "0x199ADA0")]
	public static CloudCatalogImpl CreateInstance(string storeName)
	{
		return null;
	}

	[Token(Token = "0x6000135")]
	[Address(RVA = "0x199B184", Offset = "0x199B184", VA = "0x199B184")]
	internal CloudCatalogImpl(IAsyncWebUtil util, string cacheFile, ILogger logger, string catalogURL, string storeName)
	{
	}

	[Token(Token = "0x6000136")]
	[Address(RVA = "0x199B1D8", Offset = "0x199B1D8", VA = "0x199B1D8")]
	public void FetchProducts(Action<HashSet<ProductDefinition>> callback)
	{
	}

	[Token(Token = "0x6000137")]
	[Address(RVA = "0x199B1E0", Offset = "0x199B1E0", VA = "0x199B1E0")]
	internal void FetchProducts(Action<HashSet<ProductDefinition>> callback, int delayInSeconds)
	{
	}

	[Token(Token = "0x6000138")]
	[Address(RVA = "0x199B3FC", Offset = "0x199B3FC", VA = "0x199B3FC")]
	internal static HashSet<ProductDefinition> ParseProductsFromJSON(string json, string storeName)
	{
		return null;
	}

	[Token(Token = "0x6000139")]
	[Address(RVA = "0x199BB00", Offset = "0x199BB00", VA = "0x199BB00")]
	internal static string CamelCaseToSnakeCase(string s)
	{
		return null;
	}

	[Token(Token = "0x600013A")]
	[Address(RVA = "0x199BCB0", Offset = "0x199BCB0", VA = "0x199BCB0")]
	private void TryPersistCatalog(string response)
	{
	}

	[Token(Token = "0x600013B")]
	[Address(RVA = "0x199BE18", Offset = "0x199BE18", VA = "0x199BE18")]
	private HashSet<ProductDefinition> TryLoadCachedCatalog()
	{
		return null;
	}
}
