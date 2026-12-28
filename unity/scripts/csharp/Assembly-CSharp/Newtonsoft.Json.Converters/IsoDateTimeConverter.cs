using System;
using System.Globalization;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008C5")]
public class IsoDateTimeConverter : DateTimeConverterBase
{
	[Token(Token = "0x4002C51")]
	private const string DefaultDateTimeFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";

	[Token(Token = "0x4002C52")]
	[FieldOffset(Offset = "0x10")]
	private DateTimeStyles _dateTimeStyles;

	[Token(Token = "0x4002C53")]
	[FieldOffset(Offset = "0x18")]
	private string _dateTimeFormat;

	[Token(Token = "0x4002C54")]
	[FieldOffset(Offset = "0x20")]
	private CultureInfo _culture;

	[Token(Token = "0x17000638")]
	public DateTimeStyles DateTimeStyles
	{
		[Token(Token = "0x6003554")]
		[Address(RVA = "0xE79E1C", Offset = "0xE79E1C", VA = "0xE79E1C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003555")]
		[Address(RVA = "0xE79E24", Offset = "0xE79E24", VA = "0xE79E24")]
		set
		{
		}
	}

	[Token(Token = "0x17000639")]
	public string DateTimeFormat
	{
		[Token(Token = "0x6003556")]
		[Address(RVA = "0xE79E2C", Offset = "0xE79E2C", VA = "0xE79E2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003557")]
		[Address(RVA = "0xE79EA0", Offset = "0xE79EA0", VA = "0xE79EA0")]
		set
		{
		}
	}

	[Token(Token = "0x1700063A")]
	public CultureInfo Culture
	{
		[Token(Token = "0x6003558")]
		[Address(RVA = "0xE79ECC", Offset = "0xE79ECC", VA = "0xE79ECC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003559")]
		[Address(RVA = "0xE79F48", Offset = "0xE79F48", VA = "0xE79F48")]
		set
		{
		}
	}

	[Token(Token = "0x6003553")]
	[Address(RVA = "0xE79E0C", Offset = "0xE79E0C", VA = "0xE79E0C")]
	public IsoDateTimeConverter()
	{
	}

	[Token(Token = "0x600355A")]
	[Address(RVA = "0xE79F50", Offset = "0xE79F50", VA = "0xE79F50", Slot = "4")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x600355B")]
	[Address(RVA = "0xE7A1F8", Offset = "0xE7A1F8", VA = "0xE7A1F8", Slot = "5")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}
}
