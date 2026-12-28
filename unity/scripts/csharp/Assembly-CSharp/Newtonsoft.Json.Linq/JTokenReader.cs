using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008FF")]
public class JTokenReader : JsonReader, IJsonLineInfo
{
	[Token(Token = "0x4002D38")]
	[FieldOffset(Offset = "0x48")]
	private readonly JToken _root;

	[Token(Token = "0x4002D39")]
	[FieldOffset(Offset = "0x50")]
	private JToken _parent;

	[Token(Token = "0x4002D3A")]
	[FieldOffset(Offset = "0x58")]
	private JToken _current;

	[Token(Token = "0x170006E4")]
	private int Newtonsoft_002EJson_002EIJsonLineInfo_002ELineNumber
	{
		[Token(Token = "0x60038FE")]
		[Address(RVA = "0xDF4F18", Offset = "0xDF4F18", VA = "0xDF4F18", Slot = "19")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006E5")]
	private int Newtonsoft_002EJson_002EIJsonLineInfo_002ELinePosition
	{
		[Token(Token = "0x60038FF")]
		[Address(RVA = "0xDF4FF0", Offset = "0xDF4FF0", VA = "0xDF4FF0", Slot = "20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006E6")]
	private bool IsEndElement
	{
		[Token(Token = "0x60038F7")]
		[Address(RVA = "0xDF4CC4", Offset = "0xDF4CC4", VA = "0xDF4CC4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60038F0")]
	[Address(RVA = "0xDF2558", Offset = "0xDF2558", VA = "0xDF2558")]
	public JTokenReader(JToken token)
	{
	}

	[Token(Token = "0x60038F1")]
	[Address(RVA = "0xDF3334", Offset = "0xDF3334", VA = "0xDF3334", Slot = "12")]
	public override byte[] ReadAsBytes()
	{
		return null;
	}

	[Token(Token = "0x60038F2")]
	[Address(RVA = "0xDF3664", Offset = "0xDF3664", VA = "0xDF3664", Slot = "13")]
	public override decimal? ReadAsDecimal()
	{
		return null;
	}

	[Token(Token = "0x60038F3")]
	[Address(RVA = "0xDF3990", Offset = "0xDF3990", VA = "0xDF3990", Slot = "14")]
	public override DateTimeOffset? ReadAsDateTimeOffset()
	{
		return null;
	}

	[Token(Token = "0x60038F4")]
	[Address(RVA = "0xDF3CD4", Offset = "0xDF3CD4", VA = "0xDF3CD4", Slot = "11")]
	public override bool Read()
	{
		return default;
	}

	[Token(Token = "0x60038F5")]
	[Address(RVA = "0xDF3E10", Offset = "0xDF3E10", VA = "0xDF3E10")]
	private bool ReadOver(JToken t)
	{
		return default;
	}

	[Token(Token = "0x60038F6")]
	[Address(RVA = "0xDF4C04", Offset = "0xDF4C04", VA = "0xDF4C04")]
	private bool ReadToEnd()
	{
		return default;
	}

	[Token(Token = "0x60038F8")]
	[Address(RVA = "0xDF4CD4", Offset = "0xDF4CD4", VA = "0xDF4CD4")]
	private JsonToken? GetEndToken(JContainer c)
	{
		return null;
	}

	[Token(Token = "0x60038F9")]
	[Address(RVA = "0xDF3D98", Offset = "0xDF3D98", VA = "0xDF3D98")]
	private bool ReadInto(JContainer c)
	{
		return default;
	}

	[Token(Token = "0x60038FA")]
	[Address(RVA = "0xDF4C0C", Offset = "0xDF4C0C", VA = "0xDF4C0C")]
	private bool SetEnd(JContainer c)
	{
		return default;
	}

	[Token(Token = "0x60038FB")]
	[Address(RVA = "0xDF3EC4", Offset = "0xDF3EC4", VA = "0xDF3EC4")]
	private void SetToken(JToken token)
	{
	}

	[Token(Token = "0x60038FC")]
	[Address(RVA = "0xDF4E28", Offset = "0xDF4E28", VA = "0xDF4E28")]
	private string SafeToString(object value)
	{
		return null;
	}

	[Token(Token = "0x60038FD")]
	[Address(RVA = "0xDF4E44", Offset = "0xDF4E44", VA = "0xDF4E44", Slot = "18")]
	private bool Newtonsoft_002EJson_002EIJsonLineInfo_002EHasLineInfo()
	{
		return default;
	}
}
