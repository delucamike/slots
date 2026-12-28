using System.Collections.Generic;
using Il2CppDummyDll;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000005")]
internal class PKCS7
{
	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x10")]
	private Asn1Node root;

	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x30")]
	private bool validStructure;

	[Token(Token = "0x17000010")]
	[field: Token(Token = "0x4000013")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A884", Offset = "0x80A884")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A884", Offset = "0x80A884")]
	public Asn1Node data
	{
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x17B7A90", Offset = "0x17B7A90", VA = "0x17B7A90")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A938", Offset = "0x80A938")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x17B9190", Offset = "0x17B9190", VA = "0x17B9190")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A948", Offset = "0x80A948")]
		private set
		{
		}
	}

	[Token(Token = "0x17000011")]
	[field: Token(Token = "0x4000014")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A8C0", Offset = "0x80A8C0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A8C0", Offset = "0x80A8C0")]
	public List<SignerInfo> sinfos
	{
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x17B9198", Offset = "0x17B9198", VA = "0x17B9198")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A958", Offset = "0x80A958")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x17B91A0", Offset = "0x17B91A0", VA = "0x17B91A0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A968", Offset = "0x80A968")]
		private set
		{
		}
	}

	[Token(Token = "0x17000012")]
	[field: Token(Token = "0x4000015")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A8FC", Offset = "0x80A8FC")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A8FC", Offset = "0x80A8FC")]
	public List<X509Cert> certChain
	{
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x17B91A8", Offset = "0x17B91A8", VA = "0x17B91A8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A978", Offset = "0x80A978")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x17B91B0", Offset = "0x17B91B0", VA = "0x17B91B0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A988", Offset = "0x80A988")]
		private set
		{
		}
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x17B7A60", Offset = "0x17B7A60", VA = "0x17B7A60")]
	public PKCS7(Asn1Node node)
	{
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x17B91B8", Offset = "0x17B91B8", VA = "0x17B91B8")]
	private void CheckStructure()
	{
	}
}
