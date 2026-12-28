using System;
using System.Collections;
using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x2000005")]
public class JsonReader
{
	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x10")]
	protected readonly JsonReaderSettings Settings;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x18")]
	protected readonly string Source;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x20")]
	protected readonly int SourceLength;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x24")]
	protected int index;

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x17A565C", Offset = "0x17A565C", VA = "0x17A565C")]
	public JsonReader(string input)
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x17A573C", Offset = "0x17A573C", VA = "0x17A573C")]
	public JsonReader(string input, JsonReaderSettings settings)
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x17A57D0", Offset = "0x17A57D0", VA = "0x17A57D0")]
	public object Deserialize(int start, Type type)
	{
		return null;
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x17A57E8", Offset = "0x17A57E8", VA = "0x17A57E8", Slot = "4")]
	protected virtual object Read(Type expectedType, bool typeIsHint)
	{
		return null;
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x17A6F14", Offset = "0x17A6F14", VA = "0x17A6F14", Slot = "5")]
	protected virtual object ReadObject(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x17A5B28", Offset = "0x17A5B28", VA = "0x17A5B28")]
	protected IEnumerable ReadArray(Type arrayType)
	{
		return null;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x17A7E14", Offset = "0x17A7E14", VA = "0x17A7E14")]
	protected string ReadUnquotedKey()
	{
		return null;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x17A5ECC", Offset = "0x17A5ECC", VA = "0x17A5ECC")]
	protected object ReadString(Type expectedType)
	{
		return null;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x17A6460", Offset = "0x17A6460", VA = "0x17A6460")]
	protected object ReadNumber(Type expectedType)
	{
		return null;
	}

	[Token(Token = "0x600000F")]
	public static T Deserialize<T>(string value)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x17A81F8", Offset = "0x17A81F8", VA = "0x17A81F8")]
	public static object Deserialize(string value, int start, Type type)
	{
		return null;
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x17A5B20", Offset = "0x17A5B20", VA = "0x17A5B20")]
	protected JsonToken Tokenize()
	{
		return default;
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x17A768C", Offset = "0x17A768C", VA = "0x17A768C")]
	protected JsonToken Tokenize(bool allowUnquotedString)
	{
		return default;
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x17A8284", Offset = "0x17A8284", VA = "0x17A8284")]
	protected bool MatchLiteral(string literal)
	{
		return default;
	}
}
