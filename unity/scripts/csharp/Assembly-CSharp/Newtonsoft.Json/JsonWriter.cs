using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace Newtonsoft.Json;

[Token(Token = "0x20008EE")]
public abstract class JsonWriter : IDisposable
{
	[Token(Token = "0x20008EF")]
	private enum State
	{
		[Token(Token = "0x4002D16")]
		Start,
		[Token(Token = "0x4002D17")]
		Property,
		[Token(Token = "0x4002D18")]
		ObjectStart,
		[Token(Token = "0x4002D19")]
		Object,
		[Token(Token = "0x4002D1A")]
		ArrayStart,
		[Token(Token = "0x4002D1B")]
		Array,
		[Token(Token = "0x4002D1C")]
		ConstructorStart,
		[Token(Token = "0x4002D1D")]
		Constructor,
		[Token(Token = "0x4002D1E")]
		Bytes,
		[Token(Token = "0x4002D1F")]
		Closed,
		[Token(Token = "0x4002D20")]
		Error
	}

	[Token(Token = "0x4002D0F")]
	[FieldOffset(Offset = "0x0")]
	private static readonly State[][] stateArray;

	[Token(Token = "0x4002D10")]
	[FieldOffset(Offset = "0x10")]
	private int _top;

	[Token(Token = "0x4002D11")]
	[FieldOffset(Offset = "0x18")]
	private readonly List<JTokenType> _stack;

	[Token(Token = "0x4002D12")]
	[FieldOffset(Offset = "0x20")]
	private State _currentState;

	[Token(Token = "0x4002D13")]
	[FieldOffset(Offset = "0x24")]
	private Formatting _formatting;

	[Token(Token = "0x170006AB")]
	[field: Token(Token = "0x4002D14")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856848", Offset = "0x856848")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856848", Offset = "0x856848")]
	public bool CloseOutput
	{
		[Token(Token = "0x600374C")]
		[Address(RVA = "0xE7820C", Offset = "0xE7820C", VA = "0xE7820C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856884", Offset = "0x856884")]
		get
		{
			return default;
		}
		[Token(Token = "0x600374D")]
		[Address(RVA = "0xE98E10", Offset = "0xE98E10", VA = "0xE98E10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856894", Offset = "0x856894")]
		set
		{
		}
	}

	[Token(Token = "0x170006AC")]
	protected internal int Top
	{
		[Token(Token = "0x600374E")]
		[Address(RVA = "0xE77DDC", Offset = "0xE77DDC", VA = "0xE77DDC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006AD")]
	public WriteState WriteState
	{
		[Token(Token = "0x600374F")]
		[Address(RVA = "0xE98E1C", Offset = "0xE98E1C", VA = "0xE98E1C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006AE")]
	public Formatting Formatting
	{
		[Token(Token = "0x6003750")]
		[Address(RVA = "0xE90EE0", Offset = "0xE90EE0", VA = "0xE90EE0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003751")]
		[Address(RVA = "0xE88000", Offset = "0xE88000", VA = "0xE88000")]
		set
		{
		}
	}

	[Token(Token = "0x600374B")]
	[Address(RVA = "0xE77C1C", Offset = "0xE77C1C", VA = "0xE77C1C")]
	protected JsonWriter()
	{
	}

	[Token(Token = "0x6003752")]
	[Address(RVA = "0xE98F68", Offset = "0xE98F68", VA = "0xE98F68")]
	private void Push(JTokenType value)
	{
	}

	[Token(Token = "0x6003753")]
	[Address(RVA = "0xE9903C", Offset = "0xE9903C", VA = "0xE9903C")]
	private JTokenType Pop()
	{
		return default;
	}

	[Token(Token = "0x6003754")]
	[Address(RVA = "0xE99068", Offset = "0xE99068", VA = "0xE99068")]
	private JTokenType Peek()
	{
		return default;
	}

	[Token(Token = "0x6003755")]
	public abstract void Flush();

	[Token(Token = "0x6003756")]
	[Address(RVA = "0xE781C8", Offset = "0xE781C8", VA = "0xE781C8", Slot = "6")]
	public virtual void Close()
	{
	}

	[Token(Token = "0x6003757")]
	[Address(RVA = "0xE78104", Offset = "0xE78104", VA = "0xE78104", Slot = "7")]
	public virtual void WriteStartObject()
	{
	}

	[Token(Token = "0x6003758")]
	[Address(RVA = "0xE99110", Offset = "0xE99110", VA = "0xE99110", Slot = "8")]
	public virtual void WriteEndObject()
	{
	}

	[Token(Token = "0x6003759")]
	[Address(RVA = "0xE78030", Offset = "0xE78030", VA = "0xE78030", Slot = "9")]
	public virtual void WriteStartArray()
	{
	}

	[Token(Token = "0x600375A")]
	[Address(RVA = "0xE99370", Offset = "0xE99370", VA = "0xE99370", Slot = "10")]
	public virtual void WriteEndArray()
	{
	}

	[Token(Token = "0x600375B")]
	[Address(RVA = "0xE90C3C", Offset = "0xE90C3C", VA = "0xE90C3C", Slot = "11")]
	public virtual void WriteStartConstructor(string name)
	{
	}

	[Token(Token = "0x600375C")]
	[Address(RVA = "0xE99378", Offset = "0xE99378", VA = "0xE99378", Slot = "12")]
	public virtual void WriteEndConstructor()
	{
	}

	[Token(Token = "0x600375D")]
	[Address(RVA = "0xE7815C", Offset = "0xE7815C", VA = "0xE7815C", Slot = "13")]
	public virtual void WritePropertyName(string name)
	{
	}

	[Token(Token = "0x600375E")]
	[Address(RVA = "0xE99380", Offset = "0xE99380", VA = "0xE99380", Slot = "14")]
	public virtual void WriteEnd()
	{
	}

	[Token(Token = "0x600375F")]
	[Address(RVA = "0xE994EC", Offset = "0xE994EC", VA = "0xE994EC")]
	public void WriteToken(JsonReader reader)
	{
	}

	[Token(Token = "0x6003760")]
	[Address(RVA = "0xE995BC", Offset = "0xE995BC", VA = "0xE995BC")]
	internal void WriteToken(JsonReader reader, int initialDepth)
	{
	}

	[Token(Token = "0x6003761")]
	[Address(RVA = "0xE99C60", Offset = "0xE99C60", VA = "0xE99C60")]
	private void WriteConstructorDate(JsonReader reader)
	{
	}

	[Token(Token = "0x6003762")]
	[Address(RVA = "0xE99F38", Offset = "0xE99F38", VA = "0xE99F38")]
	private bool IsEndToken(JsonToken token)
	{
		return default;
	}

	[Token(Token = "0x6003763")]
	[Address(RVA = "0xE995AC", Offset = "0xE995AC", VA = "0xE995AC")]
	private bool IsStartToken(JsonToken token)
	{
		return default;
	}

	[Token(Token = "0x6003764")]
	[Address(RVA = "0xE993A8", Offset = "0xE993A8", VA = "0xE993A8")]
	private void WriteEnd(JTokenType type)
	{
	}

	[Token(Token = "0x6003765")]
	[Address(RVA = "0xE990CC", Offset = "0xE990CC", VA = "0xE990CC")]
	private void AutoCompleteAll()
	{
	}

	[Token(Token = "0x6003766")]
	[Address(RVA = "0xE99F48", Offset = "0xE99F48", VA = "0xE99F48")]
	private JTokenType GetTypeForCloseToken(JsonToken token)
	{
		return default;
	}

	[Token(Token = "0x6003767")]
	[Address(RVA = "0xE9A068", Offset = "0xE9A068", VA = "0xE9A068")]
	private JsonToken GetCloseTokenForType(JTokenType type)
	{
		return default;
	}

	[Token(Token = "0x6003768")]
	[Address(RVA = "0xE99118", Offset = "0xE99118", VA = "0xE99118")]
	private void AutoCompleteClose(JsonToken tokenBeingClosed)
	{
	}

	[Token(Token = "0x6003769")]
	[Address(RVA = "0xE77DA8", Offset = "0xE77DA8", VA = "0xE77DA8", Slot = "15")]
	protected virtual void WriteEnd(JsonToken token)
	{
	}

	[Token(Token = "0x600376A")]
	[Address(RVA = "0xE9A188", Offset = "0xE9A188", VA = "0xE9A188", Slot = "16")]
	protected virtual void WriteIndent()
	{
	}

	[Token(Token = "0x600376B")]
	[Address(RVA = "0xE9A18C", Offset = "0xE9A18C", VA = "0xE9A18C", Slot = "17")]
	protected virtual void WriteValueDelimiter()
	{
	}

	[Token(Token = "0x600376C")]
	[Address(RVA = "0xE9A190", Offset = "0xE9A190", VA = "0xE9A190", Slot = "18")]
	protected virtual void WriteIndentSpace()
	{
	}

	[Token(Token = "0x600376D")]
	[Address(RVA = "0xE79454", Offset = "0xE79454", VA = "0xE79454")]
	internal void AutoComplete(JsonToken tokenBeingWritten)
	{
	}

	[Token(Token = "0x600376E")]
	[Address(RVA = "0xE78618", Offset = "0xE78618", VA = "0xE78618", Slot = "19")]
	public virtual void WriteNull()
	{
	}

	[Token(Token = "0x600376F")]
	[Address(RVA = "0xE78650", Offset = "0xE78650", VA = "0xE78650", Slot = "20")]
	public virtual void WriteUndefined()
	{
	}

	[Token(Token = "0x6003770")]
	[Address(RVA = "0xE910F8", Offset = "0xE910F8", VA = "0xE910F8", Slot = "21")]
	public virtual void WriteRaw(string json)
	{
	}

	[Token(Token = "0x6003771")]
	[Address(RVA = "0xE9A194", Offset = "0xE9A194", VA = "0xE9A194", Slot = "22")]
	public virtual void WriteRawValue(string json)
	{
	}

	[Token(Token = "0x6003772")]
	[Address(RVA = "0xE78708", Offset = "0xE78708", VA = "0xE78708", Slot = "23")]
	public virtual void WriteValue(string value)
	{
	}

	[Token(Token = "0x6003773")]
	[Address(RVA = "0xE78798", Offset = "0xE78798", VA = "0xE78798", Slot = "24")]
	public virtual void WriteValue(int value)
	{
	}

	[Token(Token = "0x6003774")]
	[Address(RVA = "0xE7886C", Offset = "0xE7886C", VA = "0xE7886C", Slot = "25")]
	public virtual void WriteValue(uint value)
	{
	}

	[Token(Token = "0x6003775")]
	[Address(RVA = "0xE788FC", Offset = "0xE788FC", VA = "0xE788FC", Slot = "26")]
	public virtual void WriteValue(long value)
	{
	}

	[Token(Token = "0x6003776")]
	[Address(RVA = "0xE789D0", Offset = "0xE789D0", VA = "0xE789D0", Slot = "27")]
	public virtual void WriteValue(ulong value)
	{
	}

	[Token(Token = "0x6003777")]
	[Address(RVA = "0xE78A60", Offset = "0xE78A60", VA = "0xE78A60", Slot = "28")]
	public virtual void WriteValue(float value)
	{
	}

	[Token(Token = "0x6003778")]
	[Address(RVA = "0xE78AF0", Offset = "0xE78AF0", VA = "0xE78AF0", Slot = "29")]
	public virtual void WriteValue(double value)
	{
	}

	[Token(Token = "0x6003779")]
	[Address(RVA = "0xE78B84", Offset = "0xE78B84", VA = "0xE78B84", Slot = "30")]
	public virtual void WriteValue(bool value)
	{
	}

	[Token(Token = "0x600377A")]
	[Address(RVA = "0xE78C14", Offset = "0xE78C14", VA = "0xE78C14", Slot = "31")]
	public virtual void WriteValue(short value)
	{
	}

	[Token(Token = "0x600377B")]
	[Address(RVA = "0xE78CA4", Offset = "0xE78CA4", VA = "0xE78CA4", Slot = "32")]
	public virtual void WriteValue(ushort value)
	{
	}

	[Token(Token = "0x600377C")]
	[Address(RVA = "0xE78D5C", Offset = "0xE78D5C", VA = "0xE78D5C", Slot = "33")]
	public virtual void WriteValue(char value)
	{
	}

	[Token(Token = "0x600377D")]
	[Address(RVA = "0xE78DEC", Offset = "0xE78DEC", VA = "0xE78DEC", Slot = "34")]
	public virtual void WriteValue(byte value)
	{
	}

	[Token(Token = "0x600377E")]
	[Address(RVA = "0xE78E7C", Offset = "0xE78E7C", VA = "0xE78E7C", Slot = "35")]
	public virtual void WriteValue(sbyte value)
	{
	}

	[Token(Token = "0x600377F")]
	[Address(RVA = "0xE78F10", Offset = "0xE78F10", VA = "0xE78F10", Slot = "36")]
	public virtual void WriteValue(decimal value)
	{
	}

	[Token(Token = "0x6003780")]
	[Address(RVA = "0xE78FA4", Offset = "0xE78FA4", VA = "0xE78FA4", Slot = "37")]
	public virtual void WriteValue(DateTime value)
	{
	}

	[Token(Token = "0x6003781")]
	[Address(RVA = "0xE79040", Offset = "0xE79040", VA = "0xE79040", Slot = "38")]
	public virtual void WriteValue(DateTimeOffset value)
	{
	}

	[Token(Token = "0x6003782")]
	[Address(RVA = "0xE79164", Offset = "0xE79164", VA = "0xE79164", Slot = "39")]
	public virtual void WriteValue(Guid value)
	{
	}

	[Token(Token = "0x6003783")]
	[Address(RVA = "0xE7921C", Offset = "0xE7921C", VA = "0xE7921C", Slot = "40")]
	public virtual void WriteValue(TimeSpan value)
	{
	}

	[Token(Token = "0x6003784")]
	[Address(RVA = "0xE9A1D0", Offset = "0xE9A1D0", VA = "0xE9A1D0", Slot = "41")]
	public virtual void WriteValue(int? value)
	{
	}

	[Token(Token = "0x6003785")]
	[Address(RVA = "0xE9A27C", Offset = "0xE9A27C", VA = "0xE9A27C", Slot = "42")]
	public virtual void WriteValue(uint? value)
	{
	}

	[Token(Token = "0x6003786")]
	[Address(RVA = "0xE9A328", Offset = "0xE9A328", VA = "0xE9A328", Slot = "43")]
	public virtual void WriteValue(long? value)
	{
	}

	[Token(Token = "0x6003787")]
	[Address(RVA = "0xE9A3D0", Offset = "0xE9A3D0", VA = "0xE9A3D0", Slot = "44")]
	public virtual void WriteValue(ulong? value)
	{
	}

	[Token(Token = "0x6003788")]
	[Address(RVA = "0xE9A478", Offset = "0xE9A478", VA = "0xE9A478", Slot = "45")]
	public virtual void WriteValue(float? value)
	{
	}

	[Token(Token = "0x6003789")]
	[Address(RVA = "0xE9A520", Offset = "0xE9A520", VA = "0xE9A520", Slot = "46")]
	public virtual void WriteValue(double? value)
	{
	}

	[Token(Token = "0x600378A")]
	[Address(RVA = "0xE9A5C4", Offset = "0xE9A5C4", VA = "0xE9A5C4", Slot = "47")]
	public virtual void WriteValue(bool? value)
	{
	}

	[Token(Token = "0x600378B")]
	[Address(RVA = "0xE9A670", Offset = "0xE9A670", VA = "0xE9A670", Slot = "48")]
	public virtual void WriteValue(short? value)
	{
	}

	[Token(Token = "0x600378C")]
	[Address(RVA = "0xE9A71C", Offset = "0xE9A71C", VA = "0xE9A71C", Slot = "49")]
	public virtual void WriteValue(ushort? value)
	{
	}

	[Token(Token = "0x600378D")]
	[Address(RVA = "0xE9A7C8", Offset = "0xE9A7C8", VA = "0xE9A7C8", Slot = "50")]
	public virtual void WriteValue(char? value)
	{
	}

	[Token(Token = "0x600378E")]
	[Address(RVA = "0xE9A874", Offset = "0xE9A874", VA = "0xE9A874", Slot = "51")]
	public virtual void WriteValue(byte? value)
	{
	}

	[Token(Token = "0x600378F")]
	[Address(RVA = "0xE9A920", Offset = "0xE9A920", VA = "0xE9A920", Slot = "52")]
	public virtual void WriteValue(sbyte? value)
	{
	}

	[Token(Token = "0x6003790")]
	[Address(RVA = "0xE9A9CC", Offset = "0xE9A9CC", VA = "0xE9A9CC", Slot = "53")]
	public virtual void WriteValue(decimal? value)
	{
	}

	[Token(Token = "0x6003791")]
	[Address(RVA = "0xE9AA88", Offset = "0xE9AA88", VA = "0xE9AA88", Slot = "54")]
	public virtual void WriteValue(DateTime? value)
	{
	}

	[Token(Token = "0x6003792")]
	[Address(RVA = "0xE9AB44", Offset = "0xE9AB44", VA = "0xE9AB44", Slot = "55")]
	public virtual void WriteValue(DateTimeOffset? value)
	{
	}

	[Token(Token = "0x6003793")]
	[Address(RVA = "0xE9AC28", Offset = "0xE9AC28", VA = "0xE9AC28", Slot = "56")]
	public virtual void WriteValue(Guid? value)
	{
	}

	[Token(Token = "0x6003794")]
	[Address(RVA = "0xE9ACE4", Offset = "0xE9ACE4", VA = "0xE9ACE4", Slot = "57")]
	public virtual void WriteValue(TimeSpan? value)
	{
	}

	[Token(Token = "0x6003795")]
	[Address(RVA = "0xE7909C", Offset = "0xE7909C", VA = "0xE7909C", Slot = "58")]
	public virtual void WriteValue(byte[] value)
	{
	}

	[Token(Token = "0x6003796")]
	[Address(RVA = "0xE792D4", Offset = "0xE792D4", VA = "0xE792D4", Slot = "59")]
	public virtual void WriteValue(Uri value)
	{
	}

	[Token(Token = "0x6003797")]
	[Address(RVA = "0xE9AD8C", Offset = "0xE9AD8C", VA = "0xE9AD8C", Slot = "60")]
	public virtual void WriteValue(object value)
	{
	}

	[Token(Token = "0x6003798")]
	[Address(RVA = "0xE91F30", Offset = "0xE91F30", VA = "0xE91F30", Slot = "61")]
	public virtual void WriteComment(string text)
	{
	}

	[Token(Token = "0x6003799")]
	[Address(RVA = "0xE91F7C", Offset = "0xE91F7C", VA = "0xE91F7C", Slot = "62")]
	public virtual void WriteWhitespace(string ws)
	{
	}

	[Token(Token = "0x600379A")]
	[Address(RVA = "0xE9BC70", Offset = "0xE9BC70", VA = "0xE9BC70", Slot = "4")]
	private void System_002EIDisposable_002EDispose()
	{
	}

	[Token(Token = "0x600379B")]
	[Address(RVA = "0xE9BCB0", Offset = "0xE9BCB0", VA = "0xE9BCB0")]
	private void Dispose(bool disposing)
	{
	}
}
