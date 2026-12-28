using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x2000901")]
public class JTokenWriter : JsonWriter
{
	[Token(Token = "0x4002D4E")]
	[FieldOffset(Offset = "0x30")]
	private JContainer _token;

	[Token(Token = "0x4002D4F")]
	[FieldOffset(Offset = "0x38")]
	private JContainer _parent;

	[Token(Token = "0x4002D50")]
	[FieldOffset(Offset = "0x40")]
	private JValue _value;

	[Token(Token = "0x170006E7")]
	public JToken Token
	{
		[Token(Token = "0x6003902")]
		[Address(RVA = "0xDF263C", Offset = "0xDF263C", VA = "0xDF263C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003900")]
	[Address(RVA = "0xDE4F84", Offset = "0xDE4F84", VA = "0xDE4F84")]
	public JTokenWriter(JContainer container)
	{
	}

	[Token(Token = "0x6003901")]
	[Address(RVA = "0xDF25D4", Offset = "0xDF25D4", VA = "0xDF25D4")]
	public JTokenWriter()
	{
	}

	[Token(Token = "0x6003903")]
	[Address(RVA = "0xDF50C8", Offset = "0xDF50C8", VA = "0xDF50C8", Slot = "5")]
	public override void Flush()
	{
	}

	[Token(Token = "0x6003904")]
	[Address(RVA = "0xDF50CC", Offset = "0xDF50CC", VA = "0xDF50CC", Slot = "6")]
	public override void Close()
	{
	}

	[Token(Token = "0x6003905")]
	[Address(RVA = "0xDF50D4", Offset = "0xDF50D4", VA = "0xDF50D4", Slot = "7")]
	public override void WriteStartObject()
	{
	}

	[Token(Token = "0x6003906")]
	[Address(RVA = "0xDF5160", Offset = "0xDF5160", VA = "0xDF5160")]
	private void AddParent(JContainer container)
	{
	}

	[Token(Token = "0x6003907")]
	[Address(RVA = "0xDF51A8", Offset = "0xDF51A8", VA = "0xDF51A8")]
	private void RemoveParent()
	{
	}

	[Token(Token = "0x6003908")]
	[Address(RVA = "0xDF5204", Offset = "0xDF5204", VA = "0xDF5204", Slot = "9")]
	public override void WriteStartArray()
	{
	}

	[Token(Token = "0x6003909")]
	[Address(RVA = "0xDF5294", Offset = "0xDF5294", VA = "0xDF5294", Slot = "11")]
	public override void WriteStartConstructor(string name)
	{
	}

	[Token(Token = "0x600390A")]
	[Address(RVA = "0xDF5338", Offset = "0xDF5338", VA = "0xDF5338", Slot = "15")]
	protected override void WriteEnd(JsonToken token)
	{
	}

	[Token(Token = "0x600390B")]
	[Address(RVA = "0xDF533C", Offset = "0xDF533C", VA = "0xDF533C", Slot = "13")]
	public override void WritePropertyName(string name)
	{
	}

	[Token(Token = "0x600390C")]
	[Address(RVA = "0xDF53DC", Offset = "0xDF53DC", VA = "0xDF53DC")]
	private void AddValue(object value, JsonToken token)
	{
	}

	[Token(Token = "0x600390D")]
	[Address(RVA = "0xDF5468", Offset = "0xDF5468", VA = "0xDF5468")]
	internal void AddValue(JValue value, JsonToken token)
	{
	}

	[Token(Token = "0x600390E")]
	[Address(RVA = "0xDF54DC", Offset = "0xDF54DC", VA = "0xDF54DC", Slot = "19")]
	public override void WriteNull()
	{
	}

	[Token(Token = "0x600390F")]
	[Address(RVA = "0xDF5508", Offset = "0xDF5508", VA = "0xDF5508", Slot = "20")]
	public override void WriteUndefined()
	{
	}

	[Token(Token = "0x6003910")]
	[Address(RVA = "0xDF5534", Offset = "0xDF5534", VA = "0xDF5534", Slot = "21")]
	public override void WriteRaw(string json)
	{
	}

	[Token(Token = "0x6003911")]
	[Address(RVA = "0xDF55C0", Offset = "0xDF55C0", VA = "0xDF55C0", Slot = "61")]
	public override void WriteComment(string text)
	{
	}

	[Token(Token = "0x6003912")]
	[Address(RVA = "0xDF55F8", Offset = "0xDF55F8", VA = "0xDF55F8", Slot = "23")]
	public override void WriteValue(string value)
	{
	}

	[Token(Token = "0x6003913")]
	[Address(RVA = "0xDF5698", Offset = "0xDF5698", VA = "0xDF5698", Slot = "24")]
	public override void WriteValue(int value)
	{
	}

	[Token(Token = "0x6003914")]
	[Address(RVA = "0xDF5724", Offset = "0xDF5724", VA = "0xDF5724", Slot = "25")]
	public override void WriteValue(uint value)
	{
	}

	[Token(Token = "0x6003915")]
	[Address(RVA = "0xDF57B0", Offset = "0xDF57B0", VA = "0xDF57B0", Slot = "26")]
	public override void WriteValue(long value)
	{
	}

	[Token(Token = "0x6003916")]
	[Address(RVA = "0xDF583C", Offset = "0xDF583C", VA = "0xDF583C", Slot = "27")]
	public override void WriteValue(ulong value)
	{
	}

	[Token(Token = "0x6003917")]
	[Address(RVA = "0xDF58C8", Offset = "0xDF58C8", VA = "0xDF58C8", Slot = "28")]
	public override void WriteValue(float value)
	{
	}

	[Token(Token = "0x6003918")]
	[Address(RVA = "0xDF5954", Offset = "0xDF5954", VA = "0xDF5954", Slot = "29")]
	public override void WriteValue(double value)
	{
	}

	[Token(Token = "0x6003919")]
	[Address(RVA = "0xDF59E0", Offset = "0xDF59E0", VA = "0xDF59E0", Slot = "30")]
	public override void WriteValue(bool value)
	{
	}

	[Token(Token = "0x600391A")]
	[Address(RVA = "0xDF5A70", Offset = "0xDF5A70", VA = "0xDF5A70", Slot = "31")]
	public override void WriteValue(short value)
	{
	}

	[Token(Token = "0x600391B")]
	[Address(RVA = "0xDF5AFC", Offset = "0xDF5AFC", VA = "0xDF5AFC", Slot = "32")]
	public override void WriteValue(ushort value)
	{
	}

	[Token(Token = "0x600391C")]
	[Address(RVA = "0xDF5B88", Offset = "0xDF5B88", VA = "0xDF5B88", Slot = "33")]
	public override void WriteValue(char value)
	{
	}

	[Token(Token = "0x600391D")]
	[Address(RVA = "0xDF5BD4", Offset = "0xDF5BD4", VA = "0xDF5BD4", Slot = "34")]
	public override void WriteValue(byte value)
	{
	}

	[Token(Token = "0x600391E")]
	[Address(RVA = "0xDF5C60", Offset = "0xDF5C60", VA = "0xDF5C60", Slot = "35")]
	public override void WriteValue(sbyte value)
	{
	}

	[Token(Token = "0x600391F")]
	[Address(RVA = "0xDF5CEC", Offset = "0xDF5CEC", VA = "0xDF5CEC", Slot = "36")]
	public override void WriteValue(decimal value)
	{
	}

	[Token(Token = "0x6003920")]
	[Address(RVA = "0xDF5D80", Offset = "0xDF5D80", VA = "0xDF5D80", Slot = "37")]
	public override void WriteValue(DateTime value)
	{
	}

	[Token(Token = "0x6003921")]
	[Address(RVA = "0xDF5E14", Offset = "0xDF5E14", VA = "0xDF5E14", Slot = "38")]
	public override void WriteValue(DateTimeOffset value)
	{
	}

	[Token(Token = "0x6003922")]
	[Address(RVA = "0xDF5EBC", Offset = "0xDF5EBC", VA = "0xDF5EBC", Slot = "58")]
	public override void WriteValue(byte[] value)
	{
	}

	[Token(Token = "0x6003923")]
	[Address(RVA = "0xDF5EF0", Offset = "0xDF5EF0", VA = "0xDF5EF0", Slot = "40")]
	public override void WriteValue(TimeSpan value)
	{
	}

	[Token(Token = "0x6003924")]
	[Address(RVA = "0xDF5F7C", Offset = "0xDF5F7C", VA = "0xDF5F7C", Slot = "39")]
	public override void WriteValue(Guid value)
	{
	}

	[Token(Token = "0x6003925")]
	[Address(RVA = "0xDF6010", Offset = "0xDF6010", VA = "0xDF6010", Slot = "59")]
	public override void WriteValue(Uri value)
	{
	}
}
