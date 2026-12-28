using System.Collections.Generic;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000028")]
public sealed class fsData
{
	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x10")]
	private object _value;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x0")]
	public static readonly fsData True;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x8")]
	public static readonly fsData False;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x10")]
	public static readonly fsData Null;

	[Token(Token = "0x17000004")]
	public fsDataType Type
	{
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0xD205FC", Offset = "0xD205FC", VA = "0xD205FC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000005")]
	public bool IsNull
	{
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0xD21F5C", Offset = "0xD21F5C", VA = "0xD21F5C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000006")]
	public bool IsDouble
	{
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0xD21F6C", Offset = "0xD21F6C", VA = "0xD21F6C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000007")]
	public bool IsInt64
	{
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0xD21FD4", Offset = "0xD21FD4", VA = "0xD21FD4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000008")]
	public bool IsBool
	{
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0xD2203C", Offset = "0xD2203C", VA = "0xD2203C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000009")]
	public bool IsString
	{
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0xD220A4", Offset = "0xD220A4", VA = "0xD220A4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000A")]
	public bool IsDictionary
	{
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0xD2210C", Offset = "0xD2210C", VA = "0xD2210C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000B")]
	public bool IsList
	{
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0xD22190", Offset = "0xD22190", VA = "0xD22190")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000C")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x817570", Offset = "0x817570")]
	public double AsDouble
	{
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0xD22214", Offset = "0xD22214", VA = "0xD22214")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000D")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x817584", Offset = "0x817584")]
	public long AsInt64
	{
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0xD22264", Offset = "0xD22264", VA = "0xD22264")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000E")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x817598", Offset = "0x817598")]
	public bool AsBool
	{
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0xD222B4", Offset = "0xD222B4", VA = "0xD222B4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000F")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8175AC", Offset = "0x8175AC")]
	public string AsString
	{
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0xD22304", Offset = "0xD22304", VA = "0xD22304")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000010")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8175C0", Offset = "0x8175C0")]
	public Dictionary<string, fsData> AsDictionary
	{
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0xD20BC0", Offset = "0xD20BC0", VA = "0xD20BC0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000011")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8175D4", Offset = "0x8175D4")]
	public List<fsData> AsList
	{
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0xD22354", Offset = "0xD22354", VA = "0xD22354")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0xD21A34", Offset = "0xD21A34", VA = "0xD21A34")]
	public fsData()
	{
	}

	[Token(Token = "0x60000B5")]
	[Address(RVA = "0xD21A5C", Offset = "0xD21A5C", VA = "0xD21A5C")]
	public fsData(bool boolean)
	{
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0xD21ADC", Offset = "0xD21ADC", VA = "0xD21ADC")]
	public fsData(double f)
	{
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0xD21B58", Offset = "0xD21B58", VA = "0xD21B58")]
	public fsData(long i)
	{
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0xD21BD4", Offset = "0xD21BD4", VA = "0xD21BD4")]
	public fsData(string str)
	{
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0xD21C00", Offset = "0xD21C00", VA = "0xD21C00")]
	public fsData(Dictionary<string, fsData> dict)
	{
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0xD21C2C", Offset = "0xD21C2C", VA = "0xD21C2C")]
	public fsData(List<fsData> list)
	{
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0xD21C58", Offset = "0xD21C58", VA = "0xD21C58")]
	public static fsData CreateDictionary()
	{
		return null;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0xD21D70", Offset = "0xD21D70", VA = "0xD21D70")]
	public static fsData CreateList()
	{
		return null;
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0xD21DF4", Offset = "0xD21DF4", VA = "0xD21DF4")]
	public static fsData CreateList(int capacity)
	{
		return null;
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0xD21E80", Offset = "0xD21E80", VA = "0xD21E80")]
	internal void BecomeDictionary()
	{
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0xD21EE8", Offset = "0xD21EE8", VA = "0xD21EE8")]
	internal fsData Clone()
	{
		return null;
	}

	[Token(Token = "0x60000CE")]
	private T Cast<T>()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0xD223A4", Offset = "0xD223A4", VA = "0xD223A4", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0xD22500", Offset = "0xD22500", VA = "0xD22500", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0xD22574", Offset = "0xD22574", VA = "0xD22574")]
	public bool Equals(fsData other)
	{
		return default;
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0xD22A68", Offset = "0xD22A68", VA = "0xD22A68")]
	public static bool operator ==(fsData a, fsData b)
	{
		return default;
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0xD22B60", Offset = "0xD22B60", VA = "0xD22B60")]
	public static bool operator !=(fsData a, fsData b)
	{
		return default;
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0xD22BE0", Offset = "0xD22BE0", VA = "0xD22BE0", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}
}
