using System;
using System.Collections;
using Il2CppDummyDll;

[Token(Token = "0x2000668")]
public class DefaultGenerator
{
	[Token(Token = "0x60024DC")]
	[Address(RVA = "0x95C00C", Offset = "0x95C00C", VA = "0x95C00C")]
	public DefaultGenerator()
	{
	}

	[Token(Token = "0x60024DD")]
	[Address(RVA = "0x95C014", Offset = "0x95C014", VA = "0x95C014")]
	public static object GetDefaultValue(Type valueType)
	{
		return null;
	}

	[Token(Token = "0x60024DE")]
	[Address(RVA = "0x95C178", Offset = "0x95C178", VA = "0x95C178")]
	public static IList GetListInstance(Type listType)
	{
		return null;
	}

	[Token(Token = "0x60024DF")]
	[Address(RVA = "0x95C34C", Offset = "0x95C34C", VA = "0x95C34C")]
	public static IDictionary GetDictionaryInstance(Type dictType)
	{
		return null;
	}

	[Token(Token = "0x60024E0")]
	[Address(RVA = "0x95C5A4", Offset = "0x95C5A4", VA = "0x95C5A4")]
	public static object GetObjectInstance(Type objType)
	{
		return null;
	}
}
[Token(Token = "0x2000669")]
public class DefaultGenerator<T>
{
	[Token(Token = "0x60024E1")]
	public DefaultGenerator()
	{
	}

	[Token(Token = "0x60024E2")]
	public static T GetDefault()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}
}
