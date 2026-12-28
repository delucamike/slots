using System;
using System.Runtime.Serialization;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000934")]
internal class JsonFormatterConverter : IFormatterConverter
{
	[Token(Token = "0x4002E32")]
	[FieldOffset(Offset = "0x10")]
	private readonly JsonSerializer _serializer;

	[Token(Token = "0x6003AEB")]
	[Address(RVA = "0xBAA450", Offset = "0xBAA450", VA = "0xBAA450")]
	public JsonFormatterConverter(JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003AEC")]
	private T GetTokenValue<T>(object value)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003AED")]
	[Address(RVA = "0xBAA4C0", Offset = "0xBAA4C0", VA = "0xBAA4C0", Slot = "4")]
	public object Convert(object value, Type type)
	{
		return null;
	}

	[Token(Token = "0x6003AEE")]
	[Address(RVA = "0xBAA5CC", Offset = "0xBAA5CC", VA = "0xBAA5CC", Slot = "11")]
	public object Convert(object value, TypeCode typeCode)
	{
		return null;
	}

	[Token(Token = "0x6003AEF")]
	[Address(RVA = "0xBAA6E8", Offset = "0xBAA6E8", VA = "0xBAA6E8", Slot = "5")]
	public bool ToBoolean(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF0")]
	[Address(RVA = "0xBAA748", Offset = "0xBAA748", VA = "0xBAA748", Slot = "12")]
	public byte ToByte(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF1")]
	[Address(RVA = "0xBAA7A8", Offset = "0xBAA7A8", VA = "0xBAA7A8", Slot = "13")]
	public char ToChar(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF2")]
	[Address(RVA = "0xBAA808", Offset = "0xBAA808", VA = "0xBAA808", Slot = "14")]
	public DateTime ToDateTime(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF3")]
	[Address(RVA = "0xBAA868", Offset = "0xBAA868", VA = "0xBAA868", Slot = "15")]
	public decimal ToDecimal(object value)
	{
		return 0m;
	}

	[Token(Token = "0x6003AF4")]
	[Address(RVA = "0xBAA8C8", Offset = "0xBAA8C8", VA = "0xBAA8C8", Slot = "16")]
	public double ToDouble(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF5")]
	[Address(RVA = "0xBAA928", Offset = "0xBAA928", VA = "0xBAA928", Slot = "6")]
	public short ToInt16(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF6")]
	[Address(RVA = "0xBAA988", Offset = "0xBAA988", VA = "0xBAA988", Slot = "7")]
	public int ToInt32(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF7")]
	[Address(RVA = "0xBAA9E8", Offset = "0xBAA9E8", VA = "0xBAA9E8", Slot = "8")]
	public long ToInt64(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF8")]
	[Address(RVA = "0xBAAA48", Offset = "0xBAAA48", VA = "0xBAAA48", Slot = "17")]
	public sbyte ToSByte(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AF9")]
	[Address(RVA = "0xBAAAA8", Offset = "0xBAAAA8", VA = "0xBAAAA8", Slot = "18")]
	public float ToSingle(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AFA")]
	[Address(RVA = "0xBAAB08", Offset = "0xBAAB08", VA = "0xBAAB08", Slot = "9")]
	public string ToString(object value)
	{
		return null;
	}

	[Token(Token = "0x6003AFB")]
	[Address(RVA = "0xBAAB68", Offset = "0xBAAB68", VA = "0xBAAB68", Slot = "19")]
	public ushort ToUInt16(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AFC")]
	[Address(RVA = "0xBAABC8", Offset = "0xBAABC8", VA = "0xBAABC8", Slot = "10")]
	public uint ToUInt32(object value)
	{
		return default;
	}

	[Token(Token = "0x6003AFD")]
	[Address(RVA = "0xBAAC28", Offset = "0xBAAC28", VA = "0xBAAC28", Slot = "20")]
	public ulong ToUInt64(object value)
	{
		return default;
	}
}
