using System;
using System.Globalization;
using System.IO;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json;

[Token(Token = "0x20008E6")]
public class JsonTextReader : JsonReader, IJsonLineInfo
{
	[Token(Token = "0x20008E7")]
	private enum ReadType
	{
		[Token(Token = "0x4002CD6")]
		Read,
		[Token(Token = "0x4002CD7")]
		ReadAsBytes,
		[Token(Token = "0x4002CD8")]
		ReadAsDecimal,
		[Token(Token = "0x4002CD9")]
		ReadAsDateTimeOffset
	}

	[Token(Token = "0x4002CCB")]
	[FieldOffset(Offset = "0x48")]
	private readonly TextReader _reader;

	[Token(Token = "0x4002CCC")]
	[FieldOffset(Offset = "0x50")]
	private readonly StringBuffer _buffer;

	[Token(Token = "0x4002CCD")]
	[FieldOffset(Offset = "0x58")]
	private char? _lastChar;

	[Token(Token = "0x4002CCE")]
	[FieldOffset(Offset = "0x5C")]
	private int _currentLinePosition;

	[Token(Token = "0x4002CCF")]
	[FieldOffset(Offset = "0x60")]
	private int _currentLineNumber;

	[Token(Token = "0x4002CD0")]
	[FieldOffset(Offset = "0x64")]
	private bool _end;

	[Token(Token = "0x4002CD1")]
	[FieldOffset(Offset = "0x68")]
	private ReadType _readType;

	[Token(Token = "0x4002CD2")]
	[FieldOffset(Offset = "0x70")]
	private CultureInfo _culture;

	[Token(Token = "0x4002CD3")]
	private const int LineFeedValue = 10;

	[Token(Token = "0x4002CD4")]
	private const int CarriageReturnValue = 13;

	[Token(Token = "0x17000693")]
	public CultureInfo Culture
	{
		[Token(Token = "0x60036BD")]
		[Address(RVA = "0xE8B4A8", Offset = "0xE8B4A8", VA = "0xE8B4A8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60036BE")]
		[Address(RVA = "0xE8B524", Offset = "0xE8B524", VA = "0xE8B524")]
		set
		{
		}
	}

	[Token(Token = "0x17000694")]
	public int LineNumber
	{
		[Token(Token = "0x60036E2")]
		[Address(RVA = "0xE907C0", Offset = "0xE907C0", VA = "0xE907C0", Slot = "19")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000695")]
	public int LinePosition
	{
		[Token(Token = "0x60036E3")]
		[Address(RVA = "0xE907D8", Offset = "0xE907D8", VA = "0xE907D8", Slot = "20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60036BC")]
	[Address(RVA = "0xE88410", Offset = "0xE88410", VA = "0xE88410")]
	public JsonTextReader(TextReader reader)
	{
	}

	[Token(Token = "0x60036BF")]
	[Address(RVA = "0xE8B52C", Offset = "0xE8B52C", VA = "0xE8B52C")]
	private void ParseString(char quote)
	{
	}

	[Token(Token = "0x60036C0")]
	[Address(RVA = "0xE8B754", Offset = "0xE8B754", VA = "0xE8B754")]
	private void ReadStringIntoBuffer(char quote)
	{
	}

	[Token(Token = "0x60036C1")]
	[Address(RVA = "0xE8C238", Offset = "0xE8C238", VA = "0xE8C238")]
	private JsonReaderException CreateJsonReaderException(string format, params object[] args)
	{
		return null;
	}

	[Token(Token = "0x60036C2")]
	[Address(RVA = "0xE8C304", Offset = "0xE8C304", VA = "0xE8C304")]
	private TimeSpan ReadOffset(string offsetText)
	{
		return default;
	}

	[Token(Token = "0x60036C3")]
	[Address(RVA = "0xE8BEA4", Offset = "0xE8BEA4", VA = "0xE8BEA4")]
	private void ParseDate(string text)
	{
	}

	[Token(Token = "0x60036C4")]
	[Address(RVA = "0xE8C144", Offset = "0xE8C144", VA = "0xE8C144")]
	private char MoveNext()
	{
		return default;
	}

	[Token(Token = "0x60036C5")]
	[Address(RVA = "0xE8C4FC", Offset = "0xE8C4FC", VA = "0xE8C4FC")]
	private bool HasNext()
	{
		return default;
	}

	[Token(Token = "0x60036C6")]
	[Address(RVA = "0xE8C538", Offset = "0xE8C538", VA = "0xE8C538")]
	private int PeekNext()
	{
		return default;
	}

	[Token(Token = "0x60036C7")]
	[Address(RVA = "0xE8C568", Offset = "0xE8C568", VA = "0xE8C568", Slot = "11")]
	public override bool Read()
	{
		return default;
	}

	[Token(Token = "0x60036C8")]
	[Address(RVA = "0xE8C814", Offset = "0xE8C814", VA = "0xE8C814", Slot = "12")]
	public override byte[] ReadAsBytes()
	{
		return null;
	}

	[Token(Token = "0x60036C9")]
	[Address(RVA = "0xE8CD4C", Offset = "0xE8CD4C", VA = "0xE8CD4C", Slot = "13")]
	public override decimal? ReadAsDecimal()
	{
		return null;
	}

	[Token(Token = "0x60036CA")]
	[Address(RVA = "0xE8D238", Offset = "0xE8D238", VA = "0xE8D238", Slot = "14")]
	public override DateTimeOffset? ReadAsDateTimeOffset()
	{
		return null;
	}

	[Token(Token = "0x60036CB")]
	[Address(RVA = "0xE8C570", Offset = "0xE8C570", VA = "0xE8C570")]
	private bool ReadInternal()
	{
		return default;
	}

	[Token(Token = "0x60036CC")]
	[Address(RVA = "0xE8E084", Offset = "0xE8E084", VA = "0xE8E084")]
	private bool ParsePostValue(char currentChar)
	{
		return default;
	}

	[Token(Token = "0x60036CD")]
	[Address(RVA = "0xE8DF54", Offset = "0xE8DF54", VA = "0xE8DF54")]
	private bool ParseObject(char currentChar)
	{
		return default;
	}

	[Token(Token = "0x60036CE")]
	[Address(RVA = "0xE8E5E4", Offset = "0xE8E5E4", VA = "0xE8E5E4")]
	private bool ParseProperty(char firstChar)
	{
		return default;
	}

	[Token(Token = "0x60036CF")]
	[Address(RVA = "0xE8E9EC", Offset = "0xE8E9EC", VA = "0xE8E9EC")]
	private bool ValidIdentifierChar(char value)
	{
		return default;
	}

	[Token(Token = "0x60036D0")]
	[Address(RVA = "0xE8EA7C", Offset = "0xE8EA7C", VA = "0xE8EA7C")]
	private char ParseUnquotedProperty(char firstChar)
	{
		return default;
	}

	[Token(Token = "0x60036D1")]
	[Address(RVA = "0xE8D760", Offset = "0xE8D760", VA = "0xE8D760")]
	private bool ParseValue(char currentChar)
	{
		return default;
	}

	[Token(Token = "0x60036D2")]
	[Address(RVA = "0xE8EDD8", Offset = "0xE8EDD8", VA = "0xE8EDD8")]
	private bool EatWhitespace(char initialChar, bool oneOrMore, out char finalChar)
	{
		return default;
	}

	[Token(Token = "0x60036D3")]
	[Address(RVA = "0xE8F410", Offset = "0xE8F410", VA = "0xE8F410")]
	private void ParseConstructor()
	{
	}

	[Token(Token = "0x60036D4")]
	[Address(RVA = "0xE8FC80", Offset = "0xE8FC80", VA = "0xE8FC80")]
	private void ParseNumber(char firstChar)
	{
	}

	[Token(Token = "0x60036D5")]
	[Address(RVA = "0xE8E394", Offset = "0xE8E394", VA = "0xE8E394")]
	private void ParseComment()
	{
	}

	[Token(Token = "0x60036D6")]
	[Address(RVA = "0xE90688", Offset = "0xE90688", VA = "0xE90688")]
	private bool MatchValue(char firstChar, string value)
	{
		return default;
	}

	[Token(Token = "0x60036D7")]
	[Address(RVA = "0xE90488", Offset = "0xE90488", VA = "0xE90488")]
	private bool MatchValue(char firstChar, string value, bool noTrailingNonSeperatorCharacters)
	{
		return default;
	}

	[Token(Token = "0x60036D8")]
	[Address(RVA = "0xE90514", Offset = "0xE90514", VA = "0xE90514")]
	private bool IsSeperator(char c)
	{
		return default;
	}

	[Token(Token = "0x60036D9")]
	[Address(RVA = "0xE8EEAC", Offset = "0xE8EEAC", VA = "0xE8EEAC")]
	private void ParseTrue()
	{
	}

	[Token(Token = "0x60036DA")]
	[Address(RVA = "0xE8F258", Offset = "0xE8F258", VA = "0xE8F258")]
	private void ParseNull()
	{
	}

	[Token(Token = "0x60036DB")]
	[Address(RVA = "0xE902D0", Offset = "0xE902D0", VA = "0xE902D0")]
	private void ParseUndefined()
	{
	}

	[Token(Token = "0x60036DC")]
	[Address(RVA = "0xE8F084", Offset = "0xE8F084", VA = "0xE8F084")]
	private void ParseFalse()
	{
	}

	[Token(Token = "0x60036DD")]
	[Address(RVA = "0xE8FAA8", Offset = "0xE8FAA8", VA = "0xE8FAA8")]
	private void ParseNumberNegativeInfinity()
	{
	}

	[Token(Token = "0x60036DE")]
	[Address(RVA = "0xE8F8D0", Offset = "0xE8F8D0", VA = "0xE8F8D0")]
	private void ParseNumberPositiveInfinity()
	{
	}

	[Token(Token = "0x60036DF")]
	[Address(RVA = "0xE8F6F8", Offset = "0xE8F6F8", VA = "0xE8F6F8")]
	private void ParseNumberNaN()
	{
	}

	[Token(Token = "0x60036E0")]
	[Address(RVA = "0xE90758", Offset = "0xE90758", VA = "0xE90758", Slot = "17")]
	public override void Close()
	{
	}

	[Token(Token = "0x60036E1")]
	[Address(RVA = "0xE907B8", Offset = "0xE907B8", VA = "0xE907B8", Slot = "18")]
	public bool HasLineInfo()
	{
		return default;
	}
}
