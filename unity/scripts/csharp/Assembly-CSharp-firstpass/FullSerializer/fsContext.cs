using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000025")]
public sealed class fsContext
{
	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x10")]
	private readonly Dictionary<Type, object> _contextObjects;

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0xD212B0", Offset = "0xD212B0", VA = "0xD212B0")]
	public fsContext()
	{
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0xD21320", Offset = "0xD21320", VA = "0xD21320")]
	public void Reset()
	{
	}

	[Token(Token = "0x60000AF")]
	public void Set<T>(T obj)
	{
	}

	[Token(Token = "0x60000B0")]
	public bool Has<T>()
	{
		return default;
	}

	[Token(Token = "0x60000B1")]
	public T Get<T>()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}
}
