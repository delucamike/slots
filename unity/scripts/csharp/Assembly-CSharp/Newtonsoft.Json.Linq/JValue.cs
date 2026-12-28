using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x2000902")]
public class JValue : JToken, IEquatable<JValue>, IFormattable, IComparable, IComparable<JValue>
{
	[Token(Token = "0x4002D51")]
	[FieldOffset(Offset = "0x38")]
	private JTokenType _valueType;

	[Token(Token = "0x4002D52")]
	[FieldOffset(Offset = "0x40")]
	private object _value;

	[Token(Token = "0x170006E8")]
	public override bool HasValues
	{
		[Token(Token = "0x6003933")]
		[Address(RVA = "0xDF6670", Offset = "0xDF6670", VA = "0xDF6670", Slot = "14")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006E9")]
	public override JTokenType Type
	{
		[Token(Token = "0x600393B")]
		[Address(RVA = "0xDF7434", Offset = "0xDF7434", VA = "0xDF7434", Slot = "13")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006EA")]
	public new object Value
	{
		[Token(Token = "0x600393C")]
		[Address(RVA = "0xDE9B20", Offset = "0xDE9B20", VA = "0xDE9B20")]
		get
		{
			return null;
		}
		[Token(Token = "0x600393D")]
		[Address(RVA = "0xDF743C", Offset = "0xDF743C", VA = "0xDF743C")]
		set
		{
		}
	}

	[Token(Token = "0x6003926")]
	[Address(RVA = "0xDE5D84", Offset = "0xDE5D84", VA = "0xDE5D84")]
	internal JValue(object value, JTokenType type)
	{
	}

	[Token(Token = "0x6003927")]
	[Address(RVA = "0xDECA40", Offset = "0xDECA40", VA = "0xDECA40")]
	public JValue(JValue other)
	{
	}

	[Token(Token = "0x6003928")]
	[Address(RVA = "0xDF1520", Offset = "0xDF1520", VA = "0xDF1520")]
	public JValue(long value)
	{
	}

	[Token(Token = "0x6003929")]
	[Address(RVA = "0xDF22C0", Offset = "0xDF22C0", VA = "0xDF22C0")]
	public JValue(ulong value)
	{
	}

	[Token(Token = "0x600392A")]
	[Address(RVA = "0xDF2070", Offset = "0xDF2070", VA = "0xDF2070")]
	public JValue(double value)
	{
	}

	[Token(Token = "0x600392B")]
	[Address(RVA = "0xDF1ABC", Offset = "0xDF1ABC", VA = "0xDF1ABC")]
	public JValue(DateTime value)
	{
	}

	[Token(Token = "0x600392C")]
	[Address(RVA = "0xDF12D0", Offset = "0xDF12D0", VA = "0xDF12D0")]
	public JValue(bool value)
	{
	}

	[Token(Token = "0x600392D")]
	[Address(RVA = "0xDF21CC", Offset = "0xDF21CC", VA = "0xDF21CC")]
	public JValue(string value)
	{
	}

	[Token(Token = "0x600392E")]
	[Address(RVA = "0xDF6044", Offset = "0xDF6044", VA = "0xDF6044")]
	public JValue(Guid value)
	{
	}

	[Token(Token = "0x600392F")]
	[Address(RVA = "0xDF60D0", Offset = "0xDF60D0", VA = "0xDF60D0")]
	public JValue(Uri value)
	{
	}

	[Token(Token = "0x6003930")]
	[Address(RVA = "0xDF6104", Offset = "0xDF6104", VA = "0xDF6104")]
	public JValue(TimeSpan value)
	{
	}

	[Token(Token = "0x6003931")]
	[Address(RVA = "0xDE2FEC", Offset = "0xDE2FEC", VA = "0xDE2FEC")]
	public JValue(object value)
	{
	}

	[Token(Token = "0x6003932")]
	[Address(RVA = "0xDF6540", Offset = "0xDF6540", VA = "0xDF6540", Slot = "12")]
	internal override bool DeepEquals(JToken node)
	{
		return default;
	}

	[Token(Token = "0x6003934")]
	[Address(RVA = "0xDF6678", Offset = "0xDF6678", VA = "0xDF6678")]
	private static int Compare(JTokenType valueType, object objA, object objB)
	{
		return default;
	}

	[Token(Token = "0x6003935")]
	[Address(RVA = "0xDF7190", Offset = "0xDF7190", VA = "0xDF7190")]
	private static int CompareFloat(object objA, object objB)
	{
		return default;
	}

	[Token(Token = "0x6003936")]
	[Address(RVA = "0xDF72B8", Offset = "0xDF72B8", VA = "0xDF72B8", Slot = "11")]
	internal override JToken CloneToken()
	{
		return null;
	}

	[Token(Token = "0x6003937")]
	[Address(RVA = "0xDE5D18", Offset = "0xDE5D18", VA = "0xDE5D18")]
	public static JValue CreateComment(string value)
	{
		return null;
	}

	[Token(Token = "0x6003938")]
	[Address(RVA = "0xDF7318", Offset = "0xDF7318", VA = "0xDF7318")]
	public static JValue CreateString(string value)
	{
		return null;
	}

	[Token(Token = "0x6003939")]
	[Address(RVA = "0xDF618C", Offset = "0xDF618C", VA = "0xDF618C")]
	private static JTokenType GetValueType(JTokenType? current, object value)
	{
		return default;
	}

	[Token(Token = "0x600393A")]
	[Address(RVA = "0xDF7384", Offset = "0xDF7384", VA = "0xDF7384")]
	private static JTokenType GetStringValueType(JTokenType? current)
	{
		return default;
	}

	[Token(Token = "0x600393E")]
	[Address(RVA = "0xDF74FC", Offset = "0xDF74FC", VA = "0xDF74FC", Slot = "22")]
	public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
	{
	}

	[Token(Token = "0x600393F")]
	[Address(RVA = "0xDF7B68", Offset = "0xDF7B68", VA = "0xDF7B68", Slot = "23")]
	internal override int GetDeepHashCode()
	{
		return default;
	}

	[Token(Token = "0x6003940")]
	[Address(RVA = "0xDF65E0", Offset = "0xDF65E0", VA = "0xDF65E0")]
	private static bool ValuesEquals(JValue v1, JValue v2)
	{
		return default;
	}

	[Token(Token = "0x6003941")]
	[Address(RVA = "0xDF7C24", Offset = "0xDF7C24", VA = "0xDF7C24", Slot = "24")]
	public bool Equals(JValue other)
	{
		return default;
	}

	[Token(Token = "0x6003942")]
	[Address(RVA = "0xDF7C40", Offset = "0xDF7C40", VA = "0xDF7C40", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6003943")]
	[Address(RVA = "0xDF7CFC", Offset = "0xDF7CFC", VA = "0xDF7CFC", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6003944")]
	[Address(RVA = "0xDF7D18", Offset = "0xDF7D18", VA = "0xDF7D18", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003945")]
	[Address(RVA = "0xDF7DA0", Offset = "0xDF7DA0", VA = "0xDF7DA0")]
	public string ToString(string format)
	{
		return null;
	}

	[Token(Token = "0x6003946")]
	[Address(RVA = "0xDF7F6C", Offset = "0xDF7F6C", VA = "0xDF7F6C")]
	public string ToString(IFormatProvider formatProvider)
	{
		return null;
	}

	[Token(Token = "0x6003947")]
	[Address(RVA = "0xDF7E24", Offset = "0xDF7E24", VA = "0xDF7E24", Slot = "25")]
	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	[Token(Token = "0x6003948")]
	[Address(RVA = "0xDF7F7C", Offset = "0xDF7F7C", VA = "0xDF7F7C", Slot = "26")]
	private int System_002EIComparable_002ECompareTo(object obj)
	{
		return default;
	}

	[Token(Token = "0x6003949")]
	[Address(RVA = "0xDF801C", Offset = "0xDF801C", VA = "0xDF801C", Slot = "27")]
	public int CompareTo(JValue obj)
	{
		return default;
	}
}
