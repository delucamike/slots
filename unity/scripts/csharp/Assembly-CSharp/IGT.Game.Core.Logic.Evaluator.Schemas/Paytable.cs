using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Serialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Serializable]
[Token(Token = "0x200087B")]
[AttributeAttribute(Name = "GeneratedCodeAttribute", RVA = "0x8512A0", Offset = "0x8512A0")]
[DebuggerStepThrough]
[AttributeAttribute(Name = "DesignerCategoryAttribute", RVA = "0x8512A0", Offset = "0x8512A0")]
[AttributeAttribute(Name = "XmlTypeAttribute", RVA = "0x8512A0", Offset = "0x8512A0")]
[AttributeAttribute(Name = "XmlRootAttribute", RVA = "0x8512A0", Offset = "0x8512A0")]
public class Paytable
{
	[Token(Token = "0x4002B2F")]
	[FieldOffset(Offset = "0x0")]
	private static XmlSerializer paytableSerializer;

	[Token(Token = "0x4002B30")]
	[FieldOffset(Offset = "0x8")]
	private static PaytableLoaderMetrics metrics;

	[NonSerialized]
	[Token(Token = "0x4002B31")]
	[FieldOffset(Offset = "0x10")]
	private List<PaytableSection> paytableSections;

	[Token(Token = "0x17000578")]
	public static PaytableLoaderMetrics Metrics
	{
		[Token(Token = "0x60032BC")]
		[Address(RVA = "0xCBF880", Offset = "0xCBF880", VA = "0xCBF880")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000579")]
	[XmlIgnore]
	public IList<PaytableSection> PaytableSections
	{
		[Token(Token = "0x60032BD")]
		[Address(RVA = "0xCBF8E8", Offset = "0xCBF8E8", VA = "0xCBF8E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700057A")]
	[field: Token(Token = "0x4002B32")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8513AC", Offset = "0x8513AC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8513AC", Offset = "0x8513AC")]
	public PaytableAbstract Abstract
	{
		[Token(Token = "0x60032BE")]
		[Address(RVA = "0xCBF870", Offset = "0xCBF870", VA = "0xCBF870")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85149C", Offset = "0x85149C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032BF")]
		[Address(RVA = "0xCBF834", Offset = "0xCBF834", VA = "0xCBF834")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8514AC", Offset = "0x8514AC")]
		set
		{
		}
	}

	[Token(Token = "0x1700057B")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x85152C", Offset = "0x85152C")]
	[field: Token(Token = "0x4002B33")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8513E8", Offset = "0x8513E8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8513E8", Offset = "0x8513E8")]
	public List<PickPaytableSection> PickPaytableSection
	{
		[Token(Token = "0x60032C0")]
		[Address(RVA = "0xCBF99C", Offset = "0xCBF99C", VA = "0xCBF99C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8514BC", Offset = "0x8514BC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032C1")]
		[Address(RVA = "0xCBF9A4", Offset = "0xCBF9A4", VA = "0xCBF9A4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8514CC", Offset = "0x8514CC")]
		set
		{
		}
	}

	[Token(Token = "0x1700057C")]
	[field: Token(Token = "0x4002B34")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851424", Offset = "0x851424")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851424", Offset = "0x851424")]
	public ProgressiveLevels ProgressiveLevels
	{
		[Token(Token = "0x60032C2")]
		[Address(RVA = "0xCBF9AC", Offset = "0xCBF9AC", VA = "0xCBF9AC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8514DC", Offset = "0x8514DC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032C3")]
		[Address(RVA = "0xCBF9B4", Offset = "0xCBF9B4", VA = "0xCBF9B4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8514EC", Offset = "0x8514EC")]
		set
		{
		}
	}

	[Token(Token = "0x1700057D")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x851564", Offset = "0x851564")]
	[field: Token(Token = "0x4002B35")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x851460", Offset = "0x851460")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851460", Offset = "0x851460")]
	public List<SlotPaytableSection> SlotPaytableSection
	{
		[Token(Token = "0x60032C4")]
		[Address(RVA = "0xCBF994", Offset = "0xCBF994", VA = "0xCBF994")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8514FC", Offset = "0x8514FC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032C5")]
		[Address(RVA = "0xCBF9BC", Offset = "0xCBF9BC", VA = "0xCBF9BC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85150C", Offset = "0x85150C")]
		set
		{
		}
	}

	[Token(Token = "0x60032BA")]
	[Address(RVA = "0xCBF7C0", Offset = "0xCBF7C0", VA = "0xCBF7C0")]
	public Paytable()
	{
	}

	[Token(Token = "0x60032BB")]
	[Address(RVA = "0xCBF83C", Offset = "0xCBF83C", VA = "0xCBF83C")]
	public Paytable(string gameId)
	{
	}

	[Token(Token = "0x60032C6")]
	[Address(RVA = "0xCBF9C4", Offset = "0xCBF9C4", VA = "0xCBF9C4")]
	public PaytableSection GetPaytableSection(string sectionName)
	{
		return null;
	}

	[Token(Token = "0x60032C7")]
	public TSection GetPaytableSection<TSection>(string sectionName) where TSection : PaytableSection
	{
		return null;
	}

	[Token(Token = "0x60032C8")]
	[Address(RVA = "0xCBFAB8", Offset = "0xCBFAB8", VA = "0xCBFAB8")]
	public PaytableSection GetPaytableSection(uint featureIndex)
	{
		return null;
	}

	[Token(Token = "0x60032C9")]
	public TSection GetPaytableSection<TSection>(uint featureIndex) where TSection : PaytableSection
	{
		return null;
	}

	[Token(Token = "0x60032CA")]
	[Address(RVA = "0xCBFD50", Offset = "0xCBFD50", VA = "0xCBFD50")]
	public uint GetFeatureIndex(string paytableSection)
	{
		return default;
	}

	[Token(Token = "0x60032CB")]
	[Address(RVA = "0xCBFE28", Offset = "0xCBFE28", VA = "0xCBFE28")]
	public static Paytable Load(string paytableFile)
	{
		return null;
	}

	[Token(Token = "0x60032CC")]
	[Address(RVA = "0xCC0324", Offset = "0xCC0324", VA = "0xCC0324")]
	public static Paytable LoadFromString(string paytableContents)
	{
		return null;
	}
}
