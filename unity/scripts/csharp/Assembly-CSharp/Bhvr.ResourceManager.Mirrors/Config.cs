using Il2CppDummyDll;

namespace Bhvr.ResourceManager.Mirrors;

[Token(Token = "0x200074D")]
public class Config
{
	[Token(Token = "0x4002695")]
	[FieldOffset(Offset = "0x18")]
	public string C;

	[Token(Token = "0x170003E9")]
	[field: Token(Token = "0x4002694")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x847C70", Offset = "0x847C70")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847C70", Offset = "0x847C70")]
	public string Key
	{
		[Token(Token = "0x6002929")]
		[Address(RVA = "0x1929EFC", Offset = "0x1929EFC", VA = "0x1929EFC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x847CAC", Offset = "0x847CAC")]
		get
		{
			return null;
		}
		[Token(Token = "0x600292A")]
		[Address(RVA = "0x1929EF4", Offset = "0x1929EF4", VA = "0x1929EF4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x847CBC", Offset = "0x847CBC")]
		private set
		{
		}
	}

	[Token(Token = "0x6002928")]
	[Address(RVA = "0x1929E68", Offset = "0x1929E68", VA = "0x1929E68")]
	public Config(string key)
	{
	}
}
