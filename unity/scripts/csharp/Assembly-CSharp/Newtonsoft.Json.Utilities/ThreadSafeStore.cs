using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000968")]
internal class ThreadSafeStore<TKey, TValue>
{
	[Token(Token = "0x4002EA8")]
	[FieldOffset(Offset = "0x0")]
	private readonly object _lock;

	[Token(Token = "0x4002EA9")]
	[FieldOffset(Offset = "0x0")]
	private Dictionary<TKey, TValue> _store;

	[Token(Token = "0x4002EAA")]
	[FieldOffset(Offset = "0x0")]
	private readonly Func<TKey, TValue> _creator;

	[Token(Token = "0x6003D37")]
	public ThreadSafeStore(Func<TKey, TValue> creator)
	{
	}

	[Token(Token = "0x6003D38")]
	public TValue Get(TKey key)
	{
		//IL_0002: Expected VT, but got Obj
		return (TValue)null;
	}

	[Token(Token = "0x6003D39")]
	private TValue AddValue(TKey key)
	{
		//IL_0002: Expected VT, but got Obj
		return (TValue)null;
	}
}
