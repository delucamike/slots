using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x20008A1")]
public class WinOutcomeItem : ICompactSerializable
{
	[Token(Token = "0x17000605")]
	[field: Token(Token = "0x4002BDD")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854E78", Offset = "0x854E78")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854E78", Offset = "0x854E78")]
	public bool displayable
	{
		[Token(Token = "0x6003448")]
		[Address(RVA = "0xCCAE5C", Offset = "0xCCAE5C", VA = "0xCCAE5C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855058", Offset = "0x855058")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003449")]
		[Address(RVA = "0xCCAE64", Offset = "0xCCAE64", VA = "0xCCAE64")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855068", Offset = "0x855068")]
		set
		{
		}
	}

	[Token(Token = "0x17000606")]
	[field: Token(Token = "0x4002BDE")]
	[field: FieldOffset(Offset = "0x11")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854EB4", Offset = "0x854EB4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854EB4", Offset = "0x854EB4")]
	public bool displayableSpecified
	{
		[Token(Token = "0x600344A")]
		[Address(RVA = "0xCCAE70", Offset = "0xCCAE70", VA = "0xCCAE70")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855078", Offset = "0x855078")]
		get
		{
			return default;
		}
		[Token(Token = "0x600344B")]
		[Address(RVA = "0xCCAE78", Offset = "0xCCAE78", VA = "0xCCAE78")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855088", Offset = "0x855088")]
		set
		{
		}
	}

	[Token(Token = "0x17000607")]
	[field: Token(Token = "0x4002BDF")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854EF0", Offset = "0x854EF0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854EF0", Offset = "0x854EF0")]
	public string displayReason
	{
		[Token(Token = "0x600344C")]
		[Address(RVA = "0xCCAE84", Offset = "0xCCAE84", VA = "0xCCAE84")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855098", Offset = "0x855098")]
		get
		{
			return null;
		}
		[Token(Token = "0x600344D")]
		[Address(RVA = "0xCCAE8C", Offset = "0xCCAE8C", VA = "0xCCAE8C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8550A8", Offset = "0x8550A8")]
		set
		{
		}
	}

	[Token(Token = "0x17000608")]
	[field: Token(Token = "0x4002BE0")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854F2C", Offset = "0x854F2C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854F2C", Offset = "0x854F2C")]
	public string name
	{
		[Token(Token = "0x600344E")]
		[Address(RVA = "0xCCAE94", Offset = "0xCCAE94", VA = "0xCCAE94")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8550B8", Offset = "0x8550B8")]
		get
		{
			return null;
		}
		[Token(Token = "0x600344F")]
		[Address(RVA = "0xCB567C", Offset = "0xCB567C", VA = "0xCB567C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8550C8", Offset = "0x8550C8")]
		set
		{
		}
	}

	[Token(Token = "0x17000609")]
	[field: Token(Token = "0x4002BE1")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854F68", Offset = "0x854F68")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854F68", Offset = "0x854F68")]
	public Pattern Pattern
	{
		[Token(Token = "0x6003450")]
		[Address(RVA = "0xCB0F70", Offset = "0xCB0F70", VA = "0xCB0F70")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8550D8", Offset = "0x8550D8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003451")]
		[Address(RVA = "0xCB5880", Offset = "0xCB5880", VA = "0xCB5880")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8550E8", Offset = "0x8550E8")]
		set
		{
		}
	}

	[Token(Token = "0x1700060A")]
	[field: Token(Token = "0x4002BE2")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854FA4", Offset = "0x854FA4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854FA4", Offset = "0x854FA4")]
	public Prize Prize
	{
		[Token(Token = "0x6003452")]
		[Address(RVA = "0xCB0F48", Offset = "0xCB0F48", VA = "0xCB0F48")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8550F8", Offset = "0x8550F8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003453")]
		[Address(RVA = "0xCB5760", Offset = "0xCB5760", VA = "0xCB5760")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855108", Offset = "0x855108")]
		set
		{
		}
	}

	[Token(Token = "0x1700060B")]
	[field: Token(Token = "0x4002BE3")]
	[field: FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854FE0", Offset = "0x854FE0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854FE0", Offset = "0x854FE0")]
	public uint winLevelIndex
	{
		[Token(Token = "0x6003454")]
		[Address(RVA = "0xCCAE9C", Offset = "0xCCAE9C", VA = "0xCCAE9C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855118", Offset = "0x855118")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003455")]
		[Address(RVA = "0xCB2158", Offset = "0xCB2158", VA = "0xCB2158")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855128", Offset = "0x855128")]
		set
		{
		}
	}

	[Token(Token = "0x1700060C")]
	[field: Token(Token = "0x4002BE4")]
	[field: FieldOffset(Offset = "0x40")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85501C", Offset = "0x85501C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85501C", Offset = "0x85501C")]
	public IList<Way> MatchedWays
	{
		[Token(Token = "0x6003456")]
		[Address(RVA = "0xCCAEA4", Offset = "0xCCAEA4", VA = "0xCCAEA4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855138", Offset = "0x855138")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003457")]
		[Address(RVA = "0xCB5888", Offset = "0xCB5888", VA = "0xCB5888")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855148", Offset = "0x855148")]
		set
		{
		}
	}

	[Token(Token = "0x6003447")]
	[Address(RVA = "0xCB5650", Offset = "0xCB5650", VA = "0xCB5650")]
	public WinOutcomeItem()
	{
	}

	[Token(Token = "0x6003458")]
	[Address(RVA = "0xCCAEAC", Offset = "0xCCAEAC", VA = "0xCCAEAC", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003459")]
	[Address(RVA = "0xCCB190", Offset = "0xCCB190", VA = "0xCCB190", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x600345A")]
	[Address(RVA = "0xCCB288", Offset = "0xCCB288", VA = "0xCCB288", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
