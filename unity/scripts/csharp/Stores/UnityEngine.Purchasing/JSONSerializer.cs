using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000008")]
internal class JSONSerializer
{
	[Token(Token = "0x6000015")]
	[Address(RVA = "0x199FABC", Offset = "0x199FABC", VA = "0x199FABC")]
	public static string SerializeProductDef(ProductDefinition product)
	{
		return null;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x19985D8", Offset = "0x19985D8", VA = "0x19985D8")]
	public static string SerializeProductDefs(IEnumerable<ProductDefinition> products)
	{
		return null;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x19A02AC", Offset = "0x19A02AC", VA = "0x19A02AC")]
	public static string SerializeProductDescs(IEnumerable<ProductDescription> products)
	{
		return null;
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x199953C", Offset = "0x199953C", VA = "0x199953C")]
	public static List<ProductDescription> DeserializeProductDescriptions(string json)
	{
		return null;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x19A0A74", Offset = "0x19A0A74", VA = "0x19A0A74")]
	public static PurchaseFailureDescription DeserializeFailureReason(string json)
	{
		return null;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x19A0788", Offset = "0x19A0788", VA = "0x19A0788")]
	private static ProductMetadata DeserializeMetadata(Dictionary<string, object> data)
	{
		return null;
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x199FADC", Offset = "0x199FADC", VA = "0x199FADC")]
	private static Dictionary<string, object> EncodeProductDef(ProductDefinition product)
	{
		return null;
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x19A055C", Offset = "0x19A055C", VA = "0x19A055C")]
	private static Dictionary<string, object> EncodeProductDesc(ProductDescription product)
	{
		return null;
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x19A0E4C", Offset = "0x19A0E4C", VA = "0x19A0E4C")]
	private static Dictionary<string, object> EncodeProductMeta(ProductMetadata product)
	{
		return null;
	}
}
