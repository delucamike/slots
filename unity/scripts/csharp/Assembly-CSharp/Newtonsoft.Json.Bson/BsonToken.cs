using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008B8")]
internal abstract class BsonToken
{
	[Token(Token = "0x17000628")]
	public abstract BsonType Type
	{
		[Token(Token = "0x60034FC")]
		get;
	}

	[Token(Token = "0x17000629")]
	[field: Token(Token = "0x4002C29")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855710", Offset = "0x855710")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855710", Offset = "0x855710")]
	public BsonToken Parent
	{
		[Token(Token = "0x60034FD")]
		[Address(RVA = "0xE77B40", Offset = "0xE77B40", VA = "0xE77B40")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855788", Offset = "0x855788")]
		get
		{
			return null;
		}
		[Token(Token = "0x60034FE")]
		[Address(RVA = "0xE74B5C", Offset = "0xE74B5C", VA = "0xE74B5C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855798", Offset = "0x855798")]
		set
		{
		}
	}

	[Token(Token = "0x1700062A")]
	[field: Token(Token = "0x4002C2A")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85574C", Offset = "0x85574C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85574C", Offset = "0x85574C")]
	public int CalculatedSize
	{
		[Token(Token = "0x60034FF")]
		[Address(RVA = "0xE77B48", Offset = "0xE77B48", VA = "0xE77B48")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8557A8", Offset = "0x8557A8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003500")]
		[Address(RVA = "0xE77B50", Offset = "0xE77B50", VA = "0xE77B50")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8557B8", Offset = "0x8557B8")]
		set
		{
		}
	}

	[Token(Token = "0x60034FB")]
	[Address(RVA = "0xE74A04", Offset = "0xE74A04", VA = "0xE74A04")]
	protected BsonToken()
	{
	}
}
