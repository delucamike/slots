using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000887")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x851F04", Offset = "0x851F04")]
[Attribute(Name = "XmlRootAttribute", RVA = "0x851F04", Offset = "0x851F04")]
public class Pick : ICompactSerializable
{
	[Token(Token = "0x170005A0")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8520A8", Offset = "0x8520A8")]
	[field: Token(Token = "0x4002B74")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851F94", Offset = "0x851F94")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851F94", Offset = "0x851F94")]
	public string name
	{
		[Token(Token = "0x600333B")]
		[Address(RVA = "0xCC7650", Offset = "0xCC7650", VA = "0xCC7650")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852048", Offset = "0x852048")]
		get
		{
			return null;
		}
		[Token(Token = "0x600333C")]
		[Address(RVA = "0xCC7658", Offset = "0xCC7658", VA = "0xCC7658")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852058", Offset = "0x852058")]
		set
		{
		}
	}

	[Token(Token = "0x170005A1")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8520B8", Offset = "0x8520B8")]
	[field: Token(Token = "0x4002B75")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851FD0", Offset = "0x851FD0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851FD0", Offset = "0x851FD0")]
	public uint weight
	{
		[Token(Token = "0x600333D")]
		[Address(RVA = "0xCC7660", Offset = "0xCC7660", VA = "0xCC7660")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852068", Offset = "0x852068")]
		get
		{
			return default;
		}
		[Token(Token = "0x600333E")]
		[Address(RVA = "0xCC7668", Offset = "0xCC7668", VA = "0xCC7668")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852078", Offset = "0x852078")]
		set
		{
		}
	}

	[Token(Token = "0x170005A2")]
	[field: Token(Token = "0x4002B76")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85200C", Offset = "0x85200C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85200C", Offset = "0x85200C")]
	public PickWin Win
	{
		[Token(Token = "0x600333F")]
		[Address(RVA = "0xCC7670", Offset = "0xCC7670", VA = "0xCC7670")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852088", Offset = "0x852088")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003340")]
		[Address(RVA = "0xCC7678", Offset = "0xCC7678", VA = "0xCC7678")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852098", Offset = "0x852098")]
		set
		{
		}
	}

	[Token(Token = "0x6003339")]
	[Address(RVA = "0xCC7538", Offset = "0xCC7538", VA = "0xCC7538")]
	public Pick()
	{
	}

	[Token(Token = "0x600333A")]
	[Address(RVA = "0xCC7540", Offset = "0xCC7540", VA = "0xCC7540")]
	public Pick(Pick other)
	{
	}

	[Token(Token = "0x6003341")]
	[Address(RVA = "0xCC7570", Offset = "0xCC7570", VA = "0xCC7570")]
	private void CopyMembers(Pick other)
	{
	}

	[Token(Token = "0x6003342")]
	[Address(RVA = "0xCC76B0", Offset = "0xCC76B0", VA = "0xCC76B0", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003343")]
	[Address(RVA = "0xCC7758", Offset = "0xCC7758", VA = "0xCC7758", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
