using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008BD")]
internal class BsonRegex : BsonToken
{
	[Token(Token = "0x17000631")]
	[field: Token(Token = "0x4002C31")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855880", Offset = "0x855880")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855880", Offset = "0x855880")]
	public BsonString Pattern
	{
		[Token(Token = "0x6003514")]
		[Address(RVA = "0xE77AC8", Offset = "0xE77AC8", VA = "0xE77AC8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8558F8", Offset = "0x8558F8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003515")]
		[Address(RVA = "0xE77AB8", Offset = "0xE77AB8", VA = "0xE77AB8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855908", Offset = "0x855908")]
		set
		{
		}
	}

	[Token(Token = "0x17000632")]
	[field: Token(Token = "0x4002C32")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8558BC", Offset = "0x8558BC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8558BC", Offset = "0x8558BC")]
	public BsonString Options
	{
		[Token(Token = "0x6003516")]
		[Address(RVA = "0xE77AD0", Offset = "0xE77AD0", VA = "0xE77AD0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855918", Offset = "0x855918")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003517")]
		[Address(RVA = "0xE77AC0", Offset = "0xE77AC0", VA = "0xE77AC0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855928", Offset = "0x855928")]
		set
		{
		}
	}

	[Token(Token = "0x17000633")]
	public override BsonType Type
	{
		[Token(Token = "0x6003518")]
		[Address(RVA = "0xE77AD8", Offset = "0xE77AD8", VA = "0xE77AD8", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003513")]
	[Address(RVA = "0xE77A00", Offset = "0xE77A00", VA = "0xE77A00")]
	public BsonRegex(string pattern, string options)
	{
	}
}
