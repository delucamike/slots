using System.Security.Cryptography;
using Il2CppDummyDll;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x200000B")]
internal class RSAKey
{
	[Token(Token = "0x17000016")]
	[field: Token(Token = "0x400001A")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AA8C", Offset = "0x80AA8C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AA8C", Offset = "0x80AA8C")]
	private RSACryptoServiceProvider rsa
	{
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x17B999C", Offset = "0x17B999C", VA = "0x17B999C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AAC8", Offset = "0x80AAC8")]
		set
		{
		}
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x17B99A4", Offset = "0x17B99A4", VA = "0x17B99A4")]
	public RSAKey(Asn1Node n)
	{
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x17B99DC", Offset = "0x17B99DC", VA = "0x17B99DC")]
	private RSACryptoServiceProvider ParseNode(Asn1Node n)
	{
		return null;
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x17B9D78", Offset = "0x17B9D78", VA = "0x17B9D78")]
	private string ToXML(string modulus, string exponent)
	{
		return null;
	}
}
