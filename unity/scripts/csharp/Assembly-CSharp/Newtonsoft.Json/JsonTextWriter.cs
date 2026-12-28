using System;
using System.IO;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json;

[Token(Token = "0x20008E8")]
public class JsonTextWriter : JsonWriter
{
	[Token(Token = "0x4002CDA")]
	[FieldOffset(Offset = "0x30")]
	private readonly TextWriter _writer;

	[Token(Token = "0x4002CDB")]
	[FieldOffset(Offset = "0x38")]
	private Base64Encoder _base64Encoder;

	[Token(Token = "0x4002CDC")]
	[FieldOffset(Offset = "0x40")]
	private char _indentChar;

	[Token(Token = "0x4002CDD")]
	[FieldOffset(Offset = "0x44")]
	private int _indentation;

	[Token(Token = "0x4002CDE")]
	[FieldOffset(Offset = "0x48")]
	private char _quoteChar;

	[Token(Token = "0x4002CDF")]
	[FieldOffset(Offset = "0x4A")]
	private bool _quoteName;

	[Token(Token = "0x17000696")]
	private Base64Encoder Base64Encoder
	{
		[Token(Token = "0x60036E5")]
		[Address(RVA = "0xE907E0", Offset = "0xE907E0", VA = "0xE907E0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000697")]
	public int Indentation
	{
		[Token(Token = "0x60036E6")]
		[Address(RVA = "0xE9085C", Offset = "0xE9085C", VA = "0xE9085C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036E7")]
		[Address(RVA = "0xE90864", Offset = "0xE90864", VA = "0xE90864")]
		set
		{
		}
	}

	[Token(Token = "0x17000698")]
	public char QuoteChar
	{
		[Token(Token = "0x60036E8")]
		[Address(RVA = "0xE908F8", Offset = "0xE908F8", VA = "0xE908F8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036E9")]
		[Address(RVA = "0xE90900", Offset = "0xE90900", VA = "0xE90900")]
		set
		{
		}
	}

	[Token(Token = "0x17000699")]
	public char IndentChar
	{
		[Token(Token = "0x60036EA")]
		[Address(RVA = "0xE909A4", Offset = "0xE909A4", VA = "0xE909A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036EB")]
		[Address(RVA = "0xE909AC", Offset = "0xE909AC", VA = "0xE909AC")]
		set
		{
		}
	}

	[Token(Token = "0x1700069A")]
	public bool QuoteName
	{
		[Token(Token = "0x60036EC")]
		[Address(RVA = "0xE909B4", Offset = "0xE909B4", VA = "0xE909B4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60036ED")]
		[Address(RVA = "0xE909BC", Offset = "0xE909BC", VA = "0xE909BC")]
		set
		{
		}
	}

	[Token(Token = "0x60036E4")]
	[Address(RVA = "0xE87F24", Offset = "0xE87F24", VA = "0xE87F24")]
	public JsonTextWriter(TextWriter textWriter)
	{
	}

	[Token(Token = "0x60036EE")]
	[Address(RVA = "0xE909C8", Offset = "0xE909C8", VA = "0xE909C8", Slot = "5")]
	public override void Flush()
	{
	}

	[Token(Token = "0x60036EF")]
	[Address(RVA = "0xE909F8", Offset = "0xE909F8", VA = "0xE909F8", Slot = "6")]
	public override void Close()
	{
	}

	[Token(Token = "0x60036F0")]
	[Address(RVA = "0xE90A60", Offset = "0xE90A60", VA = "0xE90A60", Slot = "7")]
	public override void WriteStartObject()
	{
	}

	[Token(Token = "0x60036F1")]
	[Address(RVA = "0xE90AE0", Offset = "0xE90AE0", VA = "0xE90AE0", Slot = "9")]
	public override void WriteStartArray()
	{
	}

	[Token(Token = "0x60036F2")]
	[Address(RVA = "0xE90B60", Offset = "0xE90B60", VA = "0xE90B60", Slot = "11")]
	public override void WriteStartConstructor(string name)
	{
	}

	[Token(Token = "0x60036F3")]
	[Address(RVA = "0xE90C68", Offset = "0xE90C68", VA = "0xE90C68", Slot = "15")]
	protected override void WriteEnd(JsonToken token)
	{
	}

	[Token(Token = "0x60036F4")]
	[Address(RVA = "0xE90DD8", Offset = "0xE90DD8", VA = "0xE90DD8", Slot = "13")]
	public override void WritePropertyName(string name)
	{
	}

	[Token(Token = "0x60036F5")]
	[Address(RVA = "0xE90E3C", Offset = "0xE90E3C", VA = "0xE90E3C", Slot = "16")]
	protected override void WriteIndent()
	{
	}

	[Token(Token = "0x60036F6")]
	[Address(RVA = "0xE90EE8", Offset = "0xE90EE8", VA = "0xE90EE8", Slot = "17")]
	protected override void WriteValueDelimiter()
	{
	}

	[Token(Token = "0x60036F7")]
	[Address(RVA = "0xE90F1C", Offset = "0xE90F1C", VA = "0xE90F1C", Slot = "18")]
	protected override void WriteIndentSpace()
	{
	}

	[Token(Token = "0x60036F8")]
	[Address(RVA = "0xE90F50", Offset = "0xE90F50", VA = "0xE90F50")]
	private void WriteValueInternal(string value, JsonToken token)
	{
	}

	[Token(Token = "0x60036F9")]
	[Address(RVA = "0xE90F8C", Offset = "0xE90F8C", VA = "0xE90F8C", Slot = "19")]
	public override void WriteNull()
	{
	}

	[Token(Token = "0x60036FA")]
	[Address(RVA = "0xE91024", Offset = "0xE91024", VA = "0xE91024", Slot = "20")]
	public override void WriteUndefined()
	{
	}

	[Token(Token = "0x60036FB")]
	[Address(RVA = "0xE910BC", Offset = "0xE910BC", VA = "0xE910BC", Slot = "21")]
	public override void WriteRaw(string json)
	{
	}

	[Token(Token = "0x60036FC")]
	[Address(RVA = "0xE910FC", Offset = "0xE910FC", VA = "0xE910FC", Slot = "23")]
	public override void WriteValue(string value)
	{
	}

	[Token(Token = "0x60036FD")]
	[Address(RVA = "0xE911CC", Offset = "0xE911CC", VA = "0xE911CC", Slot = "24")]
	public override void WriteValue(int value)
	{
	}

	[Token(Token = "0x60036FE")]
	[Address(RVA = "0xE91270", Offset = "0xE91270", VA = "0xE91270", Slot = "25")]
	public override void WriteValue(uint value)
	{
	}

	[Token(Token = "0x60036FF")]
	[Address(RVA = "0xE91314", Offset = "0xE91314", VA = "0xE91314", Slot = "26")]
	public override void WriteValue(long value)
	{
	}

	[Token(Token = "0x6003700")]
	[Address(RVA = "0xE913B8", Offset = "0xE913B8", VA = "0xE913B8", Slot = "27")]
	public override void WriteValue(ulong value)
	{
	}

	[Token(Token = "0x6003701")]
	[Address(RVA = "0xE9145C", Offset = "0xE9145C", VA = "0xE9145C", Slot = "28")]
	public override void WriteValue(float value)
	{
	}

	[Token(Token = "0x6003702")]
	[Address(RVA = "0xE91500", Offset = "0xE91500", VA = "0xE91500", Slot = "29")]
	public override void WriteValue(double value)
	{
	}

	[Token(Token = "0x6003703")]
	[Address(RVA = "0xE915A4", Offset = "0xE915A4", VA = "0xE915A4", Slot = "30")]
	public override void WriteValue(bool value)
	{
	}

	[Token(Token = "0x6003704")]
	[Address(RVA = "0xE91648", Offset = "0xE91648", VA = "0xE91648", Slot = "31")]
	public override void WriteValue(short value)
	{
	}

	[Token(Token = "0x6003705")]
	[Address(RVA = "0xE916EC", Offset = "0xE916EC", VA = "0xE916EC", Slot = "32")]
	public override void WriteValue(ushort value)
	{
	}

	[Token(Token = "0x6003706")]
	[Address(RVA = "0xE91790", Offset = "0xE91790", VA = "0xE91790", Slot = "33")]
	public override void WriteValue(char value)
	{
	}

	[Token(Token = "0x6003707")]
	[Address(RVA = "0xE91834", Offset = "0xE91834", VA = "0xE91834", Slot = "34")]
	public override void WriteValue(byte value)
	{
	}

	[Token(Token = "0x6003708")]
	[Address(RVA = "0xE918D8", Offset = "0xE918D8", VA = "0xE918D8", Slot = "35")]
	public override void WriteValue(sbyte value)
	{
	}

	[Token(Token = "0x6003709")]
	[Address(RVA = "0xE9197C", Offset = "0xE9197C", VA = "0xE9197C", Slot = "36")]
	public override void WriteValue(decimal value)
	{
	}

	[Token(Token = "0x600370A")]
	[Address(RVA = "0xE91A28", Offset = "0xE91A28", VA = "0xE91A28", Slot = "37")]
	public override void WriteValue(DateTime value)
	{
	}

	[Token(Token = "0x600370B")]
	[Address(RVA = "0xE91AB4", Offset = "0xE91AB4", VA = "0xE91AB4", Slot = "58")]
	public override void WriteValue(byte[] value)
	{
	}

	[Token(Token = "0x600370C")]
	[Address(RVA = "0xE91B9C", Offset = "0xE91B9C", VA = "0xE91B9C", Slot = "38")]
	public override void WriteValue(DateTimeOffset value)
	{
	}

	[Token(Token = "0x600370D")]
	[Address(RVA = "0xE91C6C", Offset = "0xE91C6C", VA = "0xE91C6C", Slot = "39")]
	public override void WriteValue(Guid value)
	{
	}

	[Token(Token = "0x600370E")]
	[Address(RVA = "0xE91D18", Offset = "0xE91D18", VA = "0xE91D18", Slot = "40")]
	public override void WriteValue(TimeSpan value)
	{
	}

	[Token(Token = "0x600370F")]
	[Address(RVA = "0xE91DBC", Offset = "0xE91DBC", VA = "0xE91DBC", Slot = "59")]
	public override void WriteValue(Uri value)
	{
	}

	[Token(Token = "0x6003710")]
	[Address(RVA = "0xE91E60", Offset = "0xE91E60", VA = "0xE91E60", Slot = "61")]
	public override void WriteComment(string text)
	{
	}

	[Token(Token = "0x6003711")]
	[Address(RVA = "0xE91F38", Offset = "0xE91F38", VA = "0xE91F38", Slot = "62")]
	public override void WriteWhitespace(string ws)
	{
	}
}
