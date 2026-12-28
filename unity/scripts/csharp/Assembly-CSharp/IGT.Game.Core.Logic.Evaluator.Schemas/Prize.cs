using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200088D")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x8527AC", Offset = "0x8527AC")]
public class Prize : ICompactSerializable
{
	[Token(Token = "0x170005B1")]
	[field: Token(Token = "0x4002B88")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8527F0", Offset = "0x8527F0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8527F0", Offset = "0x8527F0")]
	public List<string> ProgressivePrizeStrings
	{
		[Token(Token = "0x600337C")]
		[Address(RVA = "0xCC8750", Offset = "0xCC8750", VA = "0xCC8750")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852A48", Offset = "0x852A48")]
		get
		{
			return null;
		}
		[Token(Token = "0x600337D")]
		[Address(RVA = "0xCC8738", Offset = "0xCC8738", VA = "0xCC8738")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852A58", Offset = "0x852A58")]
		set
		{
		}
	}

	[Token(Token = "0x170005B2")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x852B88", Offset = "0x852B88")]
	[field: Token(Token = "0x4002B89")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85282C", Offset = "0x85282C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85282C", Offset = "0x85282C")]
	public long averageBonusPay
	{
		[Token(Token = "0x600337E")]
		[Address(RVA = "0xCB2BA0", Offset = "0xCB2BA0", VA = "0xCB2BA0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852A68", Offset = "0x852A68")]
		get
		{
			return default;
		}
		[Token(Token = "0x600337F")]
		[Address(RVA = "0xCB2028", Offset = "0xCB2028", VA = "0xCB2028")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852A78", Offset = "0x852A78")]
		set
		{
		}
	}

	[Token(Token = "0x170005B3")]
	[XmlIgnore]
	[field: Token(Token = "0x4002B8A")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852868", Offset = "0x852868")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852868", Offset = "0x852868")]
	public bool averageBonusPaySpecified
	{
		[Token(Token = "0x6003380")]
		[Address(RVA = "0xCB2B98", Offset = "0xCB2B98", VA = "0xCB2B98")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852A88", Offset = "0x852A88")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003381")]
		[Address(RVA = "0xCB2030", Offset = "0xCB2030", VA = "0xCB2030")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852A98", Offset = "0x852A98")]
		set
		{
		}
	}

	[Token(Token = "0x170005B4")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x852BA8", Offset = "0x852BA8")]
	[field: Token(Token = "0x4002B8B")]
	[field: FieldOffset(Offset = "0x24")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8528A4", Offset = "0x8528A4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8528A4", Offset = "0x8528A4")]
	public uint multiplier
	{
		[Token(Token = "0x6003382")]
		[Address(RVA = "0xCB1C78", Offset = "0xCB1C78", VA = "0xCB1C78")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852AA8", Offset = "0x852AA8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003383")]
		[Address(RVA = "0xCB5758", Offset = "0xCB5758", VA = "0xCB5758")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852AB8", Offset = "0x852AB8")]
		set
		{
		}
	}

	[Token(Token = "0x170005B5")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x852BB8", Offset = "0x852BB8")]
	[field: Token(Token = "0x4002B8C")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8528E0", Offset = "0x8528E0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8528E0", Offset = "0x8528E0")]
	public string prizeName
	{
		[Token(Token = "0x6003384")]
		[Address(RVA = "0xCB0F50", Offset = "0xCB0F50", VA = "0xCB0F50")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852AC8", Offset = "0x852AC8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003385")]
		[Address(RVA = "0xCB5750", Offset = "0xCB5750", VA = "0xCB5750")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852AD8", Offset = "0x852AD8")]
		set
		{
		}
	}

	[Token(Token = "0x170005B6")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x852BC8", Offset = "0x852BC8")]
	[field: Token(Token = "0x4002B8D")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85291C", Offset = "0x85291C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85291C", Offset = "0x85291C")]
	public string prizeScaleName
	{
		[Token(Token = "0x6003386")]
		[Address(RVA = "0xCC8758", Offset = "0xCC8758", VA = "0xCC8758")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852AE8", Offset = "0x852AE8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003387")]
		[Address(RVA = "0xCB5748", Offset = "0xCB5748", VA = "0xCB5748")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852AF8", Offset = "0x852AF8")]
		set
		{
		}
	}

	[Token(Token = "0x170005B7")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x852BD8", Offset = "0x852BD8")]
	[field: Token(Token = "0x4002B8E")]
	[field: FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852958", Offset = "0x852958")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852958", Offset = "0x852958")]
	public List<string> ProgressiveLevels
	{
		[Token(Token = "0x6003388")]
		[Address(RVA = "0xCB2140", Offset = "0xCB2140", VA = "0xCB2140")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B08", Offset = "0x852B08")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003389")]
		[Address(RVA = "0xCC8740", Offset = "0xCC8740", VA = "0xCC8740")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B18", Offset = "0x852B18")]
		set
		{
		}
	}

	[Token(Token = "0x170005B8")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x852C10", Offset = "0x852C10")]
	[field: Token(Token = "0x4002B8F")]
	[field: FieldOffset(Offset = "0x40")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852994", Offset = "0x852994")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852994", Offset = "0x852994")]
	public List<Trigger> Trigger
	{
		[Token(Token = "0x600338A")]
		[Address(RVA = "0xCB203C", Offset = "0xCB203C", VA = "0xCB203C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B28", Offset = "0x852B28")]
		get
		{
			return null;
		}
		[Token(Token = "0x600338B")]
		[Address(RVA = "0xCC8748", Offset = "0xCC8748", VA = "0xCC8748")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B38", Offset = "0x852B38")]
		set
		{
		}
	}

	[Token(Token = "0x170005B9")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x852C48", Offset = "0x852C48")]
	[field: Token(Token = "0x4002B90")]
	[field: FieldOffset(Offset = "0x48")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8529D0", Offset = "0x8529D0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8529D0", Offset = "0x8529D0")]
	public long winAmount
	{
		[Token(Token = "0x600338C")]
		[Address(RVA = "0xCB2B90", Offset = "0xCB2B90", VA = "0xCB2B90")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B48", Offset = "0x852B48")]
		get
		{
			return default;
		}
		[Token(Token = "0x600338D")]
		[Address(RVA = "0xCB2010", Offset = "0xCB2010", VA = "0xCB2010")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B58", Offset = "0x852B58")]
		set
		{
		}
	}

	[Token(Token = "0x170005BA")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x852C58", Offset = "0x852C58")]
	[field: Token(Token = "0x4002B91")]
	[field: FieldOffset(Offset = "0x50")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852A0C", Offset = "0x852A0C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852A0C", Offset = "0x852A0C")]
	public bool nearHitProgressive
	{
		[Token(Token = "0x600338E")]
		[Address(RVA = "0xCC8760", Offset = "0xCC8760", VA = "0xCC8760")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B68", Offset = "0x852B68")]
		get
		{
			return default;
		}
		[Token(Token = "0x600338F")]
		[Address(RVA = "0xCB2160", Offset = "0xCB2160", VA = "0xCB2160")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852B78", Offset = "0x852B78")]
		set
		{
		}
	}

	[Token(Token = "0x600337B")]
	[Address(RVA = "0xCB5684", Offset = "0xCB5684", VA = "0xCB5684")]
	public Prize()
	{
	}

	[Token(Token = "0x6003390")]
	[Address(RVA = "0xCC8768", Offset = "0xCC8768", VA = "0xCC8768", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003391")]
	[Address(RVA = "0xCC8CC4", Offset = "0xCC8CC4", VA = "0xCC8CC4", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003392")]
	[Address(RVA = "0xCC8E08", Offset = "0xCC8E08", VA = "0xCC8E08", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
