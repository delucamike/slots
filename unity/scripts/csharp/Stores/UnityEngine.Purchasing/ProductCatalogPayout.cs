using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x2000064")]
public class ProductCatalogPayout
{
	[Token(Token = "0x2000065")]
	public enum ProductCatalogPayoutType
	{
		[Token(Token = "0x4000131")]
		Other,
		[Token(Token = "0x4000132")]
		Currency,
		[Token(Token = "0x4000133")]
		Item,
		[Token(Token = "0x4000134")]
		Resource
	}

	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private string t;

	[Token(Token = "0x400012E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string st;

	[Token(Token = "0x400012F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string d;

	[Token(Token = "0x6000165")]
	[Address(RVA = "0x19A90E4", Offset = "0x19A90E4", VA = "0x19A90E4")]
	public ProductCatalogPayout()
	{
	}
}
