using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000803")]
public class GameEvent<T> where T : GameEvent<T>
{
	[Token(Token = "0x4002913")]
	[FieldOffset(Offset = "0x0")]
	internal readonly Params parameters;

	[Token(Token = "0x170004F4")]
	[field: Token(Token = "0x4002914")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D96C", Offset = "0x84D96C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D96C", Offset = "0x84D96C")]
	public string Name
	{
		[Token(Token = "0x6002EF7")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D9A8", Offset = "0x84D9A8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002EF8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D9B8", Offset = "0x84D9B8")]
		private set
		{
		}
	}

	[Token(Token = "0x6002EF6")]
	public GameEvent(string name)
	{
	}

	[Token(Token = "0x6002EF9")]
	public T AddParam(string key, object value)
	{
		return null;
	}

	[Token(Token = "0x6002EFA")]
	public Dictionary<string, object> AsDictionary()
	{
		return null;
	}
}
[Token(Token = "0x2000804")]
public class GameEvent : GameEvent<GameEvent>
{
	[Token(Token = "0x6002EFB")]
	[Address(RVA = "0xC7A210", Offset = "0xC7A210", VA = "0xC7A210")]
	public GameEvent(string name)
	{
	}
}
