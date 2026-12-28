using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000888")]
public class PickAdapter : IPick
{
	[Token(Token = "0x4002B77")]
	[FieldOffset(Offset = "0x10")]
	private readonly Pick pick;

	[Token(Token = "0x170005A3")]
	public Pick PickObject
	{
		[Token(Token = "0x6003345")]
		[Address(RVA = "0xCC78C4", Offset = "0xCC78C4", VA = "0xCC78C4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170005A4")]
	public string Name
	{
		[Token(Token = "0x6003346")]
		[Address(RVA = "0xCC78CC", Offset = "0xCC78CC", VA = "0xCC78CC", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170005A5")]
	[field: Token(Token = "0x4002B78")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8520C8", Offset = "0x8520C8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8520C8", Offset = "0x8520C8")]
	public uint Weight
	{
		[Token(Token = "0x6003347")]
		[Address(RVA = "0xCC78F4", Offset = "0xCC78F4", VA = "0xCC78F4", Slot = "5")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852104", Offset = "0x852104")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003348")]
		[Address(RVA = "0xCC78BC", Offset = "0xCC78BC", VA = "0xCC78BC", Slot = "6")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852114", Offset = "0x852114")]
		set
		{
		}
	}

	[Token(Token = "0x6003344")]
	[Address(RVA = "0xCC7808", Offset = "0xCC7808", VA = "0xCC7808")]
	public PickAdapter(Pick pick)
	{
	}
}
