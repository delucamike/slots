using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x200000C")]
public class JsonWriter : IDisposable
{
	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0x10")]
	private readonly TextWriter Writer;

	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x18")]
	private JsonWriterSettings settings;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0x20")]
	private int depth;

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x17A84E8", Offset = "0x17A84E8", VA = "0x17A84E8")]
	public JsonWriter(StringBuilder output)
	{
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x17A85C8", Offset = "0x17A85C8", VA = "0x17A85C8")]
	public JsonWriter(StringBuilder output, JsonWriterSettings settings)
	{
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x17A8718", Offset = "0x17A8718", VA = "0x17A8718", Slot = "4")]
	private void System_002EIDisposable_002EDispose()
	{
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x17A872C", Offset = "0x17A872C", VA = "0x17A872C")]
	public static string Serialize(object value)
	{
		return null;
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x17A887C", Offset = "0x17A887C", VA = "0x17A887C")]
	public void Write(object value)
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x17A888C", Offset = "0x17A888C", VA = "0x17A888C", Slot = "5")]
	protected virtual void Write(object value, bool isProperty)
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x17A9B40", Offset = "0x17A9B40", VA = "0x17A9B40", Slot = "6")]
	public virtual void Write(DateTime value)
	{
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x17A9D08", Offset = "0x17A9D08", VA = "0x17A9D08", Slot = "7")]
	public virtual void Write(Guid value)
	{
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x17A9D7C", Offset = "0x17A9D7C", VA = "0x17A9D7C", Slot = "8")]
	public virtual void Write(Enum value)
	{
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x17AA488", Offset = "0x17AA488", VA = "0x17AA488", Slot = "9")]
	public virtual void Write(string value)
	{
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x17AA830", Offset = "0x17AA830", VA = "0x17AA830", Slot = "10")]
	public virtual void Write(bool value)
	{
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x17AA8B8", Offset = "0x17AA8B8", VA = "0x17AA8B8", Slot = "11")]
	public virtual void Write(byte value)
	{
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x17AA974", Offset = "0x17AA974", VA = "0x17AA974", Slot = "12")]
	public virtual void Write(sbyte value)
	{
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x17AAA30", Offset = "0x17AAA30", VA = "0x17AAA30", Slot = "13")]
	public virtual void Write(short value)
	{
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x17AAAEC", Offset = "0x17AAAEC", VA = "0x17AAAEC", Slot = "14")]
	public virtual void Write(ushort value)
	{
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x17AABA8", Offset = "0x17AABA8", VA = "0x17AABA8", Slot = "15")]
	public virtual void Write(int value)
	{
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x17AAC64", Offset = "0x17AAC64", VA = "0x17AAC64", Slot = "16")]
	public virtual void Write(uint value)
	{
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x17AADD8", Offset = "0x17AADD8", VA = "0x17AADD8", Slot = "17")]
	public virtual void Write(long value)
	{
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x17AAF4C", Offset = "0x17AAF4C", VA = "0x17AAF4C", Slot = "18")]
	public virtual void Write(ulong value)
	{
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x17AB0C0", Offset = "0x17AB0C0", VA = "0x17AB0C0", Slot = "19")]
	public virtual void Write(float value)
	{
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x17AB1F0", Offset = "0x17AB1F0", VA = "0x17AB1F0", Slot = "20")]
	public virtual void Write(double value)
	{
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x17AB320", Offset = "0x17AB320", VA = "0x17AB320", Slot = "21")]
	public virtual void Write(decimal value)
	{
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x17AB45C", Offset = "0x17AB45C", VA = "0x17AB45C", Slot = "22")]
	public virtual void Write(char value)
	{
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x17AB498", Offset = "0x17AB498", VA = "0x17AB498", Slot = "23")]
	public virtual void Write(TimeSpan value)
	{
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x17AB4E4", Offset = "0x17AB4E4", VA = "0x17AB4E4", Slot = "24")]
	public virtual void Write(Uri value)
	{
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x17AB52C", Offset = "0x17AB52C", VA = "0x17AB52C", Slot = "25")]
	public virtual void Write(Version value)
	{
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x17AB570", Offset = "0x17AB570", VA = "0x17AB570", Slot = "26")]
	protected internal virtual void WriteArray(IEnumerable value)
	{
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x17AB9D0", Offset = "0x17AB9D0", VA = "0x17AB9D0", Slot = "27")]
	protected virtual void WriteArrayItem(object item)
	{
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x17AB9E0", Offset = "0x17AB9E0", VA = "0x17AB9E0", Slot = "28")]
	protected virtual void WriteObject(IDictionary value)
	{
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x17AB9F0", Offset = "0x17AB9F0", VA = "0x17AB9F0", Slot = "29")]
	protected virtual void WriteDictionary(IEnumerable value)
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x17ABE98", Offset = "0x17ABE98", VA = "0x17ABE98")]
	private void WriteObjectProperty(string key, object value)
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x17ABF24", Offset = "0x17ABF24", VA = "0x17ABF24", Slot = "30")]
	protected virtual void WriteObjectPropertyName(string name)
	{
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x17ABF30", Offset = "0x17ABF30", VA = "0x17ABF30", Slot = "31")]
	protected virtual void WriteObjectPropertyValue(object value)
	{
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x17ABF40", Offset = "0x17ABF40", VA = "0x17ABF40", Slot = "32")]
	protected virtual void WriteObject(object value, Type type)
	{
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x17AC9B0", Offset = "0x17AC9B0", VA = "0x17AC9B0", Slot = "33")]
	protected virtual void WriteArrayItemDelim()
	{
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x17AC9E4", Offset = "0x17AC9E4", VA = "0x17AC9E4", Slot = "34")]
	protected virtual void WriteObjectPropertyDelim()
	{
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x17ACA18", Offset = "0x17ACA18", VA = "0x17ACA18", Slot = "35")]
	protected virtual void WriteLine()
	{
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x17AC62C", Offset = "0x17AC62C", VA = "0x17AC62C")]
	private bool IsIgnored(Type objType, MemberInfo member, object obj)
	{
		return default;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x17AC87C", Offset = "0x17AC87C", VA = "0x17AC87C")]
	private bool IsDefaultValue(MemberInfo member, object value)
	{
		return default;
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x17AA104", Offset = "0x17AA104", VA = "0x17AA104")]
	private static Enum[] GetFlagList(Type enumType, object value)
	{
		return null;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x17ACADC", Offset = "0x17ACADC", VA = "0x17ACADC", Slot = "36")]
	protected virtual bool InvalidIeee754(decimal value)
	{
		return default;
	}
}
