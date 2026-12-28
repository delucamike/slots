using Il2CppDummyDll;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000006")]
internal class SignerInfo
{
	[Token(Token = "0x17000013")]
	[field: Token(Token = "0x4000017")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A998", Offset = "0x80A998")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A998", Offset = "0x80A998")]
	public int Version
	{
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x17B9F7C", Offset = "0x17B9F7C", VA = "0x17B9F7C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AA4C", Offset = "0x80AA4C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x17B9F84", Offset = "0x17B9F84", VA = "0x17B9F84")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AA5C", Offset = "0x80AA5C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000014")]
	[field: Token(Token = "0x4000018")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A9D4", Offset = "0x80A9D4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A9D4", Offset = "0x80A9D4")]
	private string IssuerSerialNumber
	{
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x17B9F8C", Offset = "0x17B9F8C", VA = "0x17B9F8C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AA6C", Offset = "0x80AA6C")]
		set
		{
		}
	}

	[Token(Token = "0x17000015")]
	[field: Token(Token = "0x4000019")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AA10", Offset = "0x80AA10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AA10", Offset = "0x80AA10")]
	private byte[] EncryptedDigest
	{
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x17B9F94", Offset = "0x17B9F94", VA = "0x17B9F94")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AA7C", Offset = "0x80AA7C")]
		set
		{
		}
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x17B974C", Offset = "0x17B974C", VA = "0x17B974C")]
	public SignerInfo(Asn1Node n)
	{
	}
}
