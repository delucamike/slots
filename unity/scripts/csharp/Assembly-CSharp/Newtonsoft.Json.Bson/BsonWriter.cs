using System;
using System.IO;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008C0")]
public class BsonWriter : JsonWriter
{
	[Token(Token = "0x4002C4A")]
	[FieldOffset(Offset = "0x30")]
	private readonly BsonBinaryWriter _writer;

	[Token(Token = "0x4002C4B")]
	[FieldOffset(Offset = "0x38")]
	private BsonToken _root;

	[Token(Token = "0x4002C4C")]
	[FieldOffset(Offset = "0x40")]
	private BsonToken _parent;

	[Token(Token = "0x4002C4D")]
	[FieldOffset(Offset = "0x48")]
	private string _propertyName;

	[Token(Token = "0x17000636")]
	public DateTimeKind DateTimeKindHandling
	{
		[Token(Token = "0x600351F")]
		[Address(RVA = "0xE77CC0", Offset = "0xE77CC0", VA = "0xE77CC0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003520")]
		[Address(RVA = "0xE77CEC", Offset = "0xE77CEC", VA = "0xE77CEC")]
		set
		{
		}
	}

	[Token(Token = "0x600351E")]
	[Address(RVA = "0xE77B68", Offset = "0xE77B68", VA = "0xE77B68")]
	public BsonWriter(Stream stream)
	{
	}

	[Token(Token = "0x6003521")]
	[Address(RVA = "0xE77D20", Offset = "0xE77D20", VA = "0xE77D20", Slot = "5")]
	public override void Flush()
	{
	}

	[Token(Token = "0x6003522")]
	[Address(RVA = "0xE77D4C", Offset = "0xE77D4C", VA = "0xE77D4C", Slot = "15")]
	protected override void WriteEnd(JsonToken token)
	{
	}

	[Token(Token = "0x6003523")]
	[Address(RVA = "0xE77DE4", Offset = "0xE77DE4", VA = "0xE77DE4", Slot = "61")]
	public override void WriteComment(string text)
	{
	}

	[Token(Token = "0x6003524")]
	[Address(RVA = "0xE77E5C", Offset = "0xE77E5C", VA = "0xE77E5C", Slot = "11")]
	public override void WriteStartConstructor(string name)
	{
	}

	[Token(Token = "0x6003525")]
	[Address(RVA = "0xE77ECC", Offset = "0xE77ECC", VA = "0xE77ECC", Slot = "21")]
	public override void WriteRaw(string json)
	{
	}

	[Token(Token = "0x6003526")]
	[Address(RVA = "0xE77F3C", Offset = "0xE77F3C", VA = "0xE77F3C", Slot = "22")]
	public override void WriteRawValue(string json)
	{
	}

	[Token(Token = "0x6003527")]
	[Address(RVA = "0xE77FAC", Offset = "0xE77FAC", VA = "0xE77FAC", Slot = "9")]
	public override void WriteStartArray()
	{
	}

	[Token(Token = "0x6003528")]
	[Address(RVA = "0xE78084", Offset = "0xE78084", VA = "0xE78084", Slot = "7")]
	public override void WriteStartObject()
	{
	}

	[Token(Token = "0x6003529")]
	[Address(RVA = "0xE78130", Offset = "0xE78130", VA = "0xE78130", Slot = "13")]
	public override void WritePropertyName(string name)
	{
	}

	[Token(Token = "0x600352A")]
	[Address(RVA = "0xE78164", Offset = "0xE78164", VA = "0xE78164", Slot = "6")]
	public override void Close()
	{
	}

	[Token(Token = "0x600352B")]
	[Address(RVA = "0xE7805C", Offset = "0xE7805C", VA = "0xE7805C")]
	private void AddParent(BsonToken container)
	{
	}

	[Token(Token = "0x600352C")]
	[Address(RVA = "0xE77DAC", Offset = "0xE77DAC", VA = "0xE77DAC")]
	private void RemoveParent()
	{
	}

	[Token(Token = "0x600352D")]
	[Address(RVA = "0xE7856C", Offset = "0xE7856C", VA = "0xE7856C")]
	private void AddValue(object value, BsonType type)
	{
	}

	[Token(Token = "0x600352E")]
	[Address(RVA = "0xE78214", Offset = "0xE78214", VA = "0xE78214")]
	internal void AddToken(BsonToken token)
	{
	}

	[Token(Token = "0x600352F")]
	[Address(RVA = "0xE785E8", Offset = "0xE785E8", VA = "0xE785E8", Slot = "19")]
	public override void WriteNull()
	{
	}

	[Token(Token = "0x6003530")]
	[Address(RVA = "0xE78620", Offset = "0xE78620", VA = "0xE78620", Slot = "20")]
	public override void WriteUndefined()
	{
	}

	[Token(Token = "0x6003531")]
	[Address(RVA = "0xE78658", Offset = "0xE78658", VA = "0xE78658", Slot = "23")]
	public override void WriteValue(string value)
	{
	}

	[Token(Token = "0x6003532")]
	[Address(RVA = "0xE78710", Offset = "0xE78710", VA = "0xE78710", Slot = "24")]
	public override void WriteValue(int value)
	{
	}

	[Token(Token = "0x6003533")]
	[Address(RVA = "0xE787A0", Offset = "0xE787A0", VA = "0xE787A0", Slot = "25")]
	public override void WriteValue(uint value)
	{
	}

	[Token(Token = "0x6003534")]
	[Address(RVA = "0xE78874", Offset = "0xE78874", VA = "0xE78874", Slot = "26")]
	public override void WriteValue(long value)
	{
	}

	[Token(Token = "0x6003535")]
	[Address(RVA = "0xE78904", Offset = "0xE78904", VA = "0xE78904", Slot = "27")]
	public override void WriteValue(ulong value)
	{
	}

	[Token(Token = "0x6003536")]
	[Address(RVA = "0xE789D8", Offset = "0xE789D8", VA = "0xE789D8", Slot = "28")]
	public override void WriteValue(float value)
	{
	}

	[Token(Token = "0x6003537")]
	[Address(RVA = "0xE78A68", Offset = "0xE78A68", VA = "0xE78A68", Slot = "29")]
	public override void WriteValue(double value)
	{
	}

	[Token(Token = "0x6003538")]
	[Address(RVA = "0xE78AF8", Offset = "0xE78AF8", VA = "0xE78AF8", Slot = "30")]
	public override void WriteValue(bool value)
	{
	}

	[Token(Token = "0x6003539")]
	[Address(RVA = "0xE78B8C", Offset = "0xE78B8C", VA = "0xE78B8C", Slot = "31")]
	public override void WriteValue(short value)
	{
	}

	[Token(Token = "0x600353A")]
	[Address(RVA = "0xE78C1C", Offset = "0xE78C1C", VA = "0xE78C1C", Slot = "32")]
	public override void WriteValue(ushort value)
	{
	}

	[Token(Token = "0x600353B")]
	[Address(RVA = "0xE78CAC", Offset = "0xE78CAC", VA = "0xE78CAC", Slot = "33")]
	public override void WriteValue(char value)
	{
	}

	[Token(Token = "0x600353C")]
	[Address(RVA = "0xE78D64", Offset = "0xE78D64", VA = "0xE78D64", Slot = "34")]
	public override void WriteValue(byte value)
	{
	}

	[Token(Token = "0x600353D")]
	[Address(RVA = "0xE78DF4", Offset = "0xE78DF4", VA = "0xE78DF4", Slot = "35")]
	public override void WriteValue(sbyte value)
	{
	}

	[Token(Token = "0x600353E")]
	[Address(RVA = "0xE78E84", Offset = "0xE78E84", VA = "0xE78E84", Slot = "36")]
	public override void WriteValue(decimal value)
	{
	}

	[Token(Token = "0x600353F")]
	[Address(RVA = "0xE78F18", Offset = "0xE78F18", VA = "0xE78F18", Slot = "37")]
	public override void WriteValue(DateTime value)
	{
	}

	[Token(Token = "0x6003540")]
	[Address(RVA = "0xE78FAC", Offset = "0xE78FAC", VA = "0xE78FAC", Slot = "38")]
	public override void WriteValue(DateTimeOffset value)
	{
	}

	[Token(Token = "0x6003541")]
	[Address(RVA = "0xE79048", Offset = "0xE79048", VA = "0xE79048", Slot = "58")]
	public override void WriteValue(byte[] value)
	{
	}

	[Token(Token = "0x6003542")]
	[Address(RVA = "0xE790B8", Offset = "0xE790B8", VA = "0xE790B8", Slot = "39")]
	public override void WriteValue(Guid value)
	{
	}

	[Token(Token = "0x6003543")]
	[Address(RVA = "0xE7916C", Offset = "0xE7916C", VA = "0xE7916C", Slot = "40")]
	public override void WriteValue(TimeSpan value)
	{
	}

	[Token(Token = "0x6003544")]
	[Address(RVA = "0xE79224", Offset = "0xE79224", VA = "0xE79224", Slot = "59")]
	public override void WriteValue(Uri value)
	{
	}

	[Token(Token = "0x6003545")]
	[Address(RVA = "0xE79380", Offset = "0xE79380", VA = "0xE79380")]
	public void WriteObjectId(byte[] value)
	{
	}

	[Token(Token = "0x6003546")]
	[Address(RVA = "0xE797FC", Offset = "0xE797FC", VA = "0xE797FC")]
	public void WriteRegex(string pattern, string options)
	{
	}
}
