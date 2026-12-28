using System;
using Il2CppDummyDll;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000003")]
internal class X509Cert
{
	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x58")]
	private Asn1Node TbsCertificate;

	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0x68")]
	public byte[] rawTBSCertificate;

	[Token(Token = "0x17000008")]
	[field: Token(Token = "0x4000008")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A604", Offset = "0x80A604")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A604", Offset = "0x80A604")]
	private string SerialNumber
	{
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x17B9FA4", Offset = "0x17B9FA4", VA = "0x17B9FA4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A7E4", Offset = "0x80A7E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000009")]
	[field: Token(Token = "0x4000009")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A640", Offset = "0x80A640")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A640", Offset = "0x80A640")]
	private DateTime ValidAfter
	{
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x17B9FAC", Offset = "0x17B9FAC", VA = "0x17B9FAC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A7F4", Offset = "0x80A7F4")]
		set
		{
		}
	}

	[Token(Token = "0x1700000A")]
	[field: Token(Token = "0x400000A")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A67C", Offset = "0x80A67C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A67C", Offset = "0x80A67C")]
	private DateTime ValidBefore
	{
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x17B9FB4", Offset = "0x17B9FB4", VA = "0x17B9FB4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A804", Offset = "0x80A804")]
		set
		{
		}
	}

	[Token(Token = "0x1700000B")]
	[field: Token(Token = "0x400000B")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A6B8", Offset = "0x80A6B8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A6B8", Offset = "0x80A6B8")]
	private RSAKey PubKey
	{
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x17B9FBC", Offset = "0x17B9FBC", VA = "0x17B9FBC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A814", Offset = "0x80A814")]
		set
		{
		}
	}

	[Token(Token = "0x1700000C")]
	[field: Token(Token = "0x400000C")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A6F4", Offset = "0x80A6F4")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A6F4", Offset = "0x80A6F4")]
	private bool SelfSigned
	{
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x17B9FC4", Offset = "0x17B9FC4", VA = "0x17B9FC4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A824", Offset = "0x80A824")]
		set
		{
		}
	}

	[Token(Token = "0x1700000D")]
	[field: Token(Token = "0x400000D")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A730", Offset = "0x80A730")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A730", Offset = "0x80A730")]
	public DistinguishedName Subject
	{
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x17B9FD0", Offset = "0x17B9FD0", VA = "0x17B9FD0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A834", Offset = "0x80A834")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x17B9FD8", Offset = "0x17B9FD8", VA = "0x17B9FD8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A844", Offset = "0x80A844")]
		private set
		{
		}
	}

	[Token(Token = "0x1700000E")]
	[field: Token(Token = "0x400000E")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A76C", Offset = "0x80A76C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A76C", Offset = "0x80A76C")]
	public DistinguishedName Issuer
	{
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x17B9FE0", Offset = "0x17B9FE0", VA = "0x17B9FE0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A854", Offset = "0x80A854")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x17B9FE8", Offset = "0x17B9FE8", VA = "0x17B9FE8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A864", Offset = "0x80A864")]
		private set
		{
		}
	}

	[Token(Token = "0x1700000F")]
	[field: Token(Token = "0x4000010")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80A7A8", Offset = "0x80A7A8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A7A8", Offset = "0x80A7A8")]
	private Asn1Node Signature
	{
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x17B9FF0", Offset = "0x17B9FF0", VA = "0x17B9FF0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80A874", Offset = "0x80A874")]
		set
		{
		}
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x17B971C", Offset = "0x17B971C", VA = "0x17B971C")]
	public X509Cert(Asn1Node n)
	{
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x17B9FF8", Offset = "0x17B9FF8", VA = "0x17B9FF8")]
	private void ParseNode(Asn1Node root)
	{
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x17BA378", Offset = "0x17BA378", VA = "0x17BA378")]
	private DateTime ParseTime(Asn1Node n)
	{
		return default;
	}
}
