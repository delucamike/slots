using System.Collections.Generic;
using System.Text.RegularExpressions;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200087A")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x85115C", Offset = "0x85115C")]
public class PatternListPattern
{
	[Token(Token = "0x4002B2D")]
	private const string NameFormat = "{0}";

	[Token(Token = "0x4002B2E")]
	private const string NameClusterSeparator = ":";

	[Token(Token = "0x17000576")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x851258", Offset = "0x851258")]
	[field: Token(Token = "0x4002B2B")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8511A0", Offset = "0x8511A0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8511A0", Offset = "0x8511A0")]
	public List<Cluster> Cluster
	{
		[Token(Token = "0x60032B4")]
		[Address(RVA = "0xCB376C", Offset = "0xCB376C", VA = "0xCB376C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851218", Offset = "0x851218")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032B5")]
		[Address(RVA = "0xCBF568", Offset = "0xCBF568", VA = "0xCBF568")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851228", Offset = "0x851228")]
		set
		{
		}
	}

	[Token(Token = "0x17000577")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x851290", Offset = "0x851290")]
	[field: Token(Token = "0x4002B2C")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8511DC", Offset = "0x8511DC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8511DC", Offset = "0x8511DC")]
	public string name
	{
		[Token(Token = "0x60032B6")]
		[Address(RVA = "0xCB248C", Offset = "0xCB248C", VA = "0xCB248C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851238", Offset = "0x851238")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032B7")]
		[Address(RVA = "0xCBF1F0", Offset = "0xCBF1F0", VA = "0xCBF1F0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851248", Offset = "0x851248")]
		set
		{
		}
	}

	[Token(Token = "0x60032B2")]
	[Address(RVA = "0xCBEFEC", Offset = "0xCBEFEC", VA = "0xCBEFEC")]
	public PatternListPattern()
	{
	}

	[Token(Token = "0x60032B3")]
	[Address(RVA = "0xCBEFF4", Offset = "0xCBEFF4", VA = "0xCBEFF4")]
	public PatternListPattern(string formattedPattern)
	{
	}

	[Token(Token = "0x60032B8")]
	[Address(RVA = "0xCBF1F8", Offset = "0xCBF1F8", VA = "0xCBF1F8")]
	private IEnumerable<Cluster> GetClusters(string formattedClusters, Regex clusterRegex)
	{
		return null;
	}

	[Token(Token = "0x60032B9")]
	[Address(RVA = "0xCBF570", Offset = "0xCBF570", VA = "0xCBF570", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
