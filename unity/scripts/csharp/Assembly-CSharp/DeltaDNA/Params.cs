using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000827")]
public class Params
{
	[Token(Token = "0x40029D2")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<string, object> _params;

	[Token(Token = "0x600302A")]
	[Address(RVA = "0xC83284", Offset = "0xC83284", VA = "0xC83284")]
	public Params()
	{
	}

	[Token(Token = "0x600302B")]
	[Address(RVA = "0xC831D4", Offset = "0xC831D4", VA = "0xC831D4")]
	public Params(Params p)
	{
	}

	[Token(Token = "0x600302C")]
	[Address(RVA = "0xC9636C", Offset = "0xC9636C", VA = "0xC9636C")]
	public Params AddParam(string key, object value)
	{
		return null;
	}

	[Token(Token = "0x600302D")]
	[Address(RVA = "0xC965CC", Offset = "0xC965CC", VA = "0xC965CC")]
	public object GetParam(string key)
	{
		return null;
	}

	[Token(Token = "0x600302E")]
	[Address(RVA = "0xC87AE4", Offset = "0xC87AE4", VA = "0xC87AE4")]
	public Dictionary<string, object> AsDictionary()
	{
		return null;
	}
}
