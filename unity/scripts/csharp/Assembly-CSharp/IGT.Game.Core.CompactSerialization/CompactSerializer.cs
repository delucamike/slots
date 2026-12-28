using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Il2CppDummyDll;

namespace IGT.Game.Core.CompactSerialization;

[Token(Token = "0x2000850")]
public class CompactSerializer
{
	[Token(Token = "0x2000851")]
	private enum TypeId : byte
	{
		[Token(Token = "0x4002A93")]
		TypeNotSupported,
		[Token(Token = "0x4002A94")]
		TypeSerializable,
		[Token(Token = "0x4002A95")]
		TypeBool,
		[Token(Token = "0x4002A96")]
		TypeByte,
		[Token(Token = "0x4002A97")]
		TypeChar,
		[Token(Token = "0x4002A98")]
		TypeShort,
		[Token(Token = "0x4002A99")]
		TypeInt,
		[Token(Token = "0x4002A9A")]
		TypeLong,
		[Token(Token = "0x4002A9B")]
		TypeUshort,
		[Token(Token = "0x4002A9C")]
		TypeUint,
		[Token(Token = "0x4002A9D")]
		TypeUlong,
		[Token(Token = "0x4002A9E")]
		TypeFloat,
		[Token(Token = "0x4002A9F")]
		TypeDouble,
		[Token(Token = "0x4002AA0")]
		TypeString,
		[Token(Token = "0x4002AA1")]
		TypeByteArray,
		[Token(Token = "0x4002AA2")]
		TypeEnum,
		[Token(Token = "0x4002AA3")]
		TypeNestedCollection,
		[Token(Token = "0x4002AA4")]
		TypeDecimal
	}

	[Token(Token = "0x2000852")]
	private enum CollectionId : byte
	{
		[Token(Token = "0x4002AA6")]
		CollectionNone,
		[Token(Token = "0x4002AA7")]
		CollectionList,
		[Token(Token = "0x4002AA8")]
		CollectionDictionary,
		[Token(Token = "0x4002AA9")]
		CollectionReadOnlyCollection
	}

	[Token(Token = "0x2000853")]
	private struct CompactType
	{
		[Token(Token = "0x4002AAA")]
		[FieldOffset(Offset = "0x0")]
		public CollectionId Collection;

		[Token(Token = "0x4002AAB")]
		[FieldOffset(Offset = "0x8")]
		public DataType BaseType;

		[Token(Token = "0x4002AAC")]
		[FieldOffset(Offset = "0x18")]
		public DataType SecondType;
	}

	[Token(Token = "0x2000854")]
	private struct DataType
	{
		[Token(Token = "0x4002AAD")]
		[FieldOffset(Offset = "0x0")]
		public TypeId TypeId;

		[Token(Token = "0x4002AAE")]
		[FieldOffset(Offset = "0x8")]
		public Type ImplementationType;
	}

	[Token(Token = "0x4002A6B")]
	private const ushort SerializableStopMarker = 42405;

	[Token(Token = "0x4002A6C")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Dictionary<Type, TypeId> SupportedTypes;

	[Token(Token = "0x4002A6D")]
	[FieldOffset(Offset = "0x8")]
	private static readonly Dictionary<Type, CollectionId> SupportedCollections;

	[Token(Token = "0x4002A6E")]
	private const int NullLength = -1;

	[Token(Token = "0x4002A6F")]
	[FieldOffset(Offset = "0x10")]
	private static readonly Type CompactSerializableType;

	[Token(Token = "0x4002A70")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F474", Offset = "0x84F474")]
	private static Func<bool, byte[]> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4002A71")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F484", Offset = "0x84F484")]
	private static Func<byte[], int, bool> _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x4002A72")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F494", Offset = "0x84F494")]
	private static Func<char, byte[]> _003C_003Ef__mg_0024cache2;

	[Token(Token = "0x4002A73")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F4A4", Offset = "0x84F4A4")]
	private static Func<byte[], int, char> _003C_003Ef__mg_0024cache3;

	[Token(Token = "0x4002A74")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F4B4", Offset = "0x84F4B4")]
	private static Func<short, byte[]> _003C_003Ef__mg_0024cache4;

	[Token(Token = "0x4002A75")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F4C4", Offset = "0x84F4C4")]
	private static Func<byte[], int, short> _003C_003Ef__mg_0024cache5;

	[Token(Token = "0x4002A76")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F4D4", Offset = "0x84F4D4")]
	private static Func<int, byte[]> _003C_003Ef__mg_0024cache6;

	[Token(Token = "0x4002A77")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F4E4", Offset = "0x84F4E4")]
	private static Func<byte[], int, int> _003C_003Ef__mg_0024cache7;

	[Token(Token = "0x4002A78")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F4F4", Offset = "0x84F4F4")]
	private static Func<long, byte[]> _003C_003Ef__mg_0024cache8;

	[Token(Token = "0x4002A79")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F504", Offset = "0x84F504")]
	private static Func<byte[], int, long> _003C_003Ef__mg_0024cache9;

	[Token(Token = "0x4002A7A")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F514", Offset = "0x84F514")]
	private static Func<ushort, byte[]> _003C_003Ef__mg_0024cacheA;

	[Token(Token = "0x4002A7B")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F524", Offset = "0x84F524")]
	private static Func<byte[], int, ushort> _003C_003Ef__mg_0024cacheB;

	[Token(Token = "0x4002A7C")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F534", Offset = "0x84F534")]
	private static Func<uint, byte[]> _003C_003Ef__mg_0024cacheC;

	[Token(Token = "0x4002A7D")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F544", Offset = "0x84F544")]
	private static Func<byte[], int, uint> _003C_003Ef__mg_0024cacheD;

	[Token(Token = "0x4002A7E")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F554", Offset = "0x84F554")]
	private static Func<ulong, byte[]> _003C_003Ef__mg_0024cacheE;

	[Token(Token = "0x4002A7F")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F564", Offset = "0x84F564")]
	private static Func<byte[], int, ulong> _003C_003Ef__mg_0024cacheF;

	[Token(Token = "0x4002A80")]
	[FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F574", Offset = "0x84F574")]
	private static Func<float, byte[]> _003C_003Ef__mg_0024cache10;

	[Token(Token = "0x4002A81")]
	[FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F584", Offset = "0x84F584")]
	private static Func<byte[], int, float> _003C_003Ef__mg_0024cache11;

	[Token(Token = "0x4002A82")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F594", Offset = "0x84F594")]
	private static Func<double, byte[]> _003C_003Ef__mg_0024cache12;

	[Token(Token = "0x4002A83")]
	[FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F5A4", Offset = "0x84F5A4")]
	private static Func<byte[], int, double> _003C_003Ef__mg_0024cache13;

	[Token(Token = "0x4002A84")]
	[FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F5B4", Offset = "0x84F5B4")]
	private static Func<Type, DataType> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002A85")]
	[FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F5C4", Offset = "0x84F5C4")]
	private static Func<Stream, bool> _003C_003Ef__mg_0024cache14;

	[Token(Token = "0x4002A86")]
	[FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F5D4", Offset = "0x84F5D4")]
	private static Func<Stream, byte> _003C_003Ef__mg_0024cache15;

	[Token(Token = "0x4002A87")]
	[FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F5E4", Offset = "0x84F5E4")]
	private static Func<Stream, char> _003C_003Ef__mg_0024cache16;

	[Token(Token = "0x4002A88")]
	[FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F5F4", Offset = "0x84F5F4")]
	private static Func<Stream, short> _003C_003Ef__mg_0024cache17;

	[Token(Token = "0x4002A89")]
	[FieldOffset(Offset = "0xE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F604", Offset = "0x84F604")]
	private static Func<Stream, int> _003C_003Ef__mg_0024cache18;

	[Token(Token = "0x4002A8A")]
	[FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F614", Offset = "0x84F614")]
	private static Func<Stream, long> _003C_003Ef__mg_0024cache19;

	[Token(Token = "0x4002A8B")]
	[FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F624", Offset = "0x84F624")]
	private static Func<Stream, ushort> _003C_003Ef__mg_0024cache1A;

	[Token(Token = "0x4002A8C")]
	[FieldOffset(Offset = "0xF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F634", Offset = "0x84F634")]
	private static Func<Stream, uint> _003C_003Ef__mg_0024cache1B;

	[Token(Token = "0x4002A8D")]
	[FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F644", Offset = "0x84F644")]
	private static Func<Stream, ulong> _003C_003Ef__mg_0024cache1C;

	[Token(Token = "0x4002A8E")]
	[FieldOffset(Offset = "0x108")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F654", Offset = "0x84F654")]
	private static Func<Stream, float> _003C_003Ef__mg_0024cache1D;

	[Token(Token = "0x4002A8F")]
	[FieldOffset(Offset = "0x110")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F664", Offset = "0x84F664")]
	private static Func<Stream, double> _003C_003Ef__mg_0024cache1E;

	[Token(Token = "0x4002A90")]
	[FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F674", Offset = "0x84F674")]
	private static Func<Stream, string> _003C_003Ef__mg_0024cache1F;

	[Token(Token = "0x4002A91")]
	[FieldOffset(Offset = "0x120")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F684", Offset = "0x84F684")]
	private static Func<Stream, byte[]> _003C_003Ef__mg_0024cache20;

	[Token(Token = "0x6003161")]
	[Address(RVA = "0x9C8D54", Offset = "0x9C8D54", VA = "0x9C8D54")]
	public CompactSerializer()
	{
	}

	[Token(Token = "0x6003162")]
	private static void WriteRaw<T>(Stream stream, T data, Func<T, byte[]> byteConverter)
	{
	}

	[Token(Token = "0x6003163")]
	private static T ReadRaw<T>(Stream stream, int dataSize, Func<byte[], int, T> typeConverter)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003164")]
	[Address(RVA = "0x9C8D5C", Offset = "0x9C8D5C", VA = "0x9C8D5C")]
	public static void Write(Stream stream, bool data)
	{
	}

	[Token(Token = "0x6003165")]
	[Address(RVA = "0x9C8E80", Offset = "0x9C8E80", VA = "0x9C8E80")]
	public static bool ReadBool(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6003166")]
	[Address(RVA = "0x9C8F98", Offset = "0x9C8F98", VA = "0x9C8F98")]
	public static void Write(Stream stream, byte data)
	{
	}

	[Token(Token = "0x6003167")]
	[Address(RVA = "0x9C903C", Offset = "0x9C903C", VA = "0x9C903C")]
	public static byte ReadByte(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6003168")]
	[Address(RVA = "0x9C90D4", Offset = "0x9C90D4", VA = "0x9C90D4")]
	public static void Write(Stream stream, char data)
	{
	}

	[Token(Token = "0x6003169")]
	[Address(RVA = "0x9C91F8", Offset = "0x9C91F8", VA = "0x9C91F8")]
	public static char ReadChar(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x600316A")]
	[Address(RVA = "0x9C9310", Offset = "0x9C9310", VA = "0x9C9310")]
	public static void Write(Stream stream, short data)
	{
	}

	[Token(Token = "0x600316B")]
	[Address(RVA = "0x9C9434", Offset = "0x9C9434", VA = "0x9C9434")]
	public static short ReadShort(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x600316C")]
	[Address(RVA = "0x9C954C", Offset = "0x9C954C", VA = "0x9C954C")]
	public static void Write(Stream stream, int data)
	{
	}

	[Token(Token = "0x600316D")]
	[Address(RVA = "0x9C9670", Offset = "0x9C9670", VA = "0x9C9670")]
	public static int ReadInt(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x600316E")]
	[Address(RVA = "0x9C9788", Offset = "0x9C9788", VA = "0x9C9788")]
	public static void Write(Stream stream, long data)
	{
	}

	[Token(Token = "0x600316F")]
	[Address(RVA = "0x9C98AC", Offset = "0x9C98AC", VA = "0x9C98AC")]
	public static long ReadLong(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6003170")]
	[Address(RVA = "0x9C99C4", Offset = "0x9C99C4", VA = "0x9C99C4")]
	public static void Write(Stream stream, ushort data)
	{
	}

	[Token(Token = "0x6003171")]
	[Address(RVA = "0x9C9AE8", Offset = "0x9C9AE8", VA = "0x9C9AE8")]
	public static ushort ReadUshort(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6003172")]
	[Address(RVA = "0x9C9C00", Offset = "0x9C9C00", VA = "0x9C9C00")]
	public static void Write(Stream stream, uint data)
	{
	}

	[Token(Token = "0x6003173")]
	[Address(RVA = "0x9C9D24", Offset = "0x9C9D24", VA = "0x9C9D24")]
	public static uint ReadUint(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6003174")]
	[Address(RVA = "0x9C9E3C", Offset = "0x9C9E3C", VA = "0x9C9E3C")]
	public static void Write(Stream stream, ulong data)
	{
	}

	[Token(Token = "0x6003175")]
	[Address(RVA = "0x9C9F60", Offset = "0x9C9F60", VA = "0x9C9F60")]
	public static ulong ReadUlong(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6003176")]
	[Address(RVA = "0x9CA078", Offset = "0x9CA078", VA = "0x9CA078")]
	public static void Write(Stream stream, float data)
	{
	}

	[Token(Token = "0x6003177")]
	[Address(RVA = "0x9CA19C", Offset = "0x9CA19C", VA = "0x9CA19C")]
	public static float ReadFloat(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6003178")]
	[Address(RVA = "0x9CA2B4", Offset = "0x9CA2B4", VA = "0x9CA2B4")]
	public static void Write(Stream stream, double data)
	{
	}

	[Token(Token = "0x6003179")]
	[Address(RVA = "0x9CA3D8", Offset = "0x9CA3D8", VA = "0x9CA3D8")]
	public static double ReadDouble(Stream stream)
	{
		return default;
	}

	[Token(Token = "0x600317A")]
	[Address(RVA = "0x9CA4F0", Offset = "0x9CA4F0", VA = "0x9CA4F0")]
	public static void Write(Stream stream, decimal data)
	{
	}

	[Token(Token = "0x600317B")]
	[Address(RVA = "0x9CA5F0", Offset = "0x9CA5F0", VA = "0x9CA5F0")]
	public static decimal ReadDecimal(Stream stream)
	{
		return 0m;
	}

	[Token(Token = "0x600317C")]
	[Address(RVA = "0x9CA6E8", Offset = "0x9CA6E8", VA = "0x9CA6E8")]
	public static void Write(Stream stream, string data)
	{
	}

	[Token(Token = "0x600317D")]
	[Address(RVA = "0x9CA85C", Offset = "0x9CA85C", VA = "0x9CA85C")]
	public static string ReadString(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x600317E")]
	[Address(RVA = "0x9CAA98", Offset = "0x9CAA98", VA = "0x9CAA98")]
	public static void Write(Stream stream, byte[] data)
	{
	}

	[Token(Token = "0x600317F")]
	[Address(RVA = "0x9CABA8", Offset = "0x9CABA8", VA = "0x9CABA8")]
	public static byte[] ReadByteArray(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x6003180")]
	[Address(RVA = "0x9CACB8", Offset = "0x9CACB8", VA = "0x9CACB8")]
	public static void Write(Stream stream, Enum data)
	{
	}

	[Token(Token = "0x6003181")]
	public static TEnum ReadEnum<TEnum>(Stream stream)
	{
		//IL_0002: Expected VT, but got Obj
		return (TEnum)null;
	}

	[Token(Token = "0x6003182")]
	[Address(RVA = "0x9CADC8", Offset = "0x9CADC8", VA = "0x9CADC8")]
	public static object ReadEnum(Stream stream, Type enumType)
	{
		return null;
	}

	[Token(Token = "0x6003183")]
	[Address(RVA = "0x9CAF00", Offset = "0x9CAF00", VA = "0x9CAF00")]
	public static void Write(Stream stream, ICompactSerializable data)
	{
	}

	[Token(Token = "0x6003184")]
	[Address(RVA = "0x9CB180", Offset = "0x9CB180", VA = "0x9CB180")]
	public static object ReadSerializable(Stream stream, Type dataType)
	{
		return null;
	}

	[Token(Token = "0x6003185")]
	public static T ReadSerializable<T>(Stream stream)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003186")]
	[Address(RVA = "0x9CB580", Offset = "0x9CB580", VA = "0x9CB580")]
	public static bool Supports(Type dataType)
	{
		return default;
	}

	[Token(Token = "0x6003187")]
	[Address(RVA = "0x9CBB68", Offset = "0x9CBB68", VA = "0x9CBB68")]
	public static void Serialize(Stream stream, object data)
	{
	}

	[Token(Token = "0x6003188")]
	public static T Deserialize<T>(Stream stream)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003189")]
	[Address(RVA = "0x9CCDB4", Offset = "0x9CCDB4", VA = "0x9CCDB4")]
	public static object Deserialize(Stream stream, Type dataType)
	{
		return null;
	}

	[Token(Token = "0x600318A")]
	[Address(RVA = "0x9CB600", Offset = "0x9CB600", VA = "0x9CB600")]
	private static CompactType GetCompactType(Type dataType)
	{
		return default;
	}

	[Token(Token = "0x600318B")]
	[Address(RVA = "0x9CDC50", Offset = "0x9CDC50", VA = "0x9CDC50")]
	private static TypeId GetTypeIdFromType(Type type)
	{
		return default;
	}

	[Token(Token = "0x600318C")]
	[Address(RVA = "0x9CBE08", Offset = "0x9CBE08", VA = "0x9CBE08")]
	private static void WriteBaseType(Stream stream, object data, TypeId baseType)
	{
	}

	[Token(Token = "0x600318D")]
	[Address(RVA = "0x9CD2AC", Offset = "0x9CD2AC", VA = "0x9CD2AC")]
	private static object ReadBaseType(Stream stream, DataType baseType)
	{
		return null;
	}

	[Token(Token = "0x600318E")]
	[Address(RVA = "0x9CD744", Offset = "0x9CD744", VA = "0x9CD744")]
	private static object ReadCollectionList(Stream stream, CompactType compactType)
	{
		return null;
	}

	[Token(Token = "0x600318F")]
	public static void WriteDictionary<TKey, TValue>(Stream stream, Dictionary<TKey, TValue> dictionary)
	{
	}

	[Token(Token = "0x6003190")]
	[Address(RVA = "0x9CCA48", Offset = "0x9CCA48", VA = "0x9CCA48")]
	private static void WriteDictionary(Stream stream, IDictionary dictionary, Type keyType, Type valueType)
	{
	}

	[Token(Token = "0x6003191")]
	public static Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x6003192")]
	public static void WriteList<TItem>(Stream stream, IList<TItem> list)
	{
	}

	[Token(Token = "0x6003193")]
	[Address(RVA = "0x9CC7DC", Offset = "0x9CC7DC", VA = "0x9CC7DC")]
	public static void WriteList(Stream stream, IList list, Type itemType)
	{
	}

	[Token(Token = "0x6003194")]
	[Address(RVA = "0x9CEC70", Offset = "0x9CEC70", VA = "0x9CEC70")]
	private static void WriteCollectionType(Stream stream, IList list, CompactType compactType)
	{
	}

	[Token(Token = "0x6003195")]
	private static List<TItem> ReadList<TItem>(Stream stream, Func<Stream, TItem> itemReader)
	{
		return null;
	}

	[Token(Token = "0x6003196")]
	[Address(RVA = "0x9CDE6C", Offset = "0x9CDE6C", VA = "0x9CDE6C")]
	public static List<bool> ReadListBool(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x6003197")]
	[Address(RVA = "0x9CDF80", Offset = "0x9CDF80", VA = "0x9CDF80")]
	public static List<byte> ReadListByte(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x6003198")]
	[Address(RVA = "0x9CE094", Offset = "0x9CE094", VA = "0x9CE094")]
	public static List<char> ReadListChar(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x6003199")]
	[Address(RVA = "0x9CE1A8", Offset = "0x9CE1A8", VA = "0x9CE1A8")]
	public static List<short> ReadListShort(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x600319A")]
	[Address(RVA = "0x9CE2BC", Offset = "0x9CE2BC", VA = "0x9CE2BC")]
	public static List<int> ReadListInt(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x600319B")]
	[Address(RVA = "0x9CE3D0", Offset = "0x9CE3D0", VA = "0x9CE3D0")]
	public static List<long> ReadListLong(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x600319C")]
	[Address(RVA = "0x9CE4E4", Offset = "0x9CE4E4", VA = "0x9CE4E4")]
	public static List<ushort> ReadListUshort(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x600319D")]
	[Address(RVA = "0x9CE5F8", Offset = "0x9CE5F8", VA = "0x9CE5F8")]
	public static List<uint> ReadListUint(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x600319E")]
	[Address(RVA = "0x9CE70C", Offset = "0x9CE70C", VA = "0x9CE70C")]
	public static List<ulong> ReadListUlong(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x600319F")]
	[Address(RVA = "0x9CE820", Offset = "0x9CE820", VA = "0x9CE820")]
	public static List<float> ReadListFloat(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x60031A0")]
	[Address(RVA = "0x9CE934", Offset = "0x9CE934", VA = "0x9CE934")]
	public static List<double> ReadListDouble(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x60031A1")]
	[Address(RVA = "0x9CEA48", Offset = "0x9CEA48", VA = "0x9CEA48")]
	public static List<string> ReadListString(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x60031A2")]
	[Address(RVA = "0x9CEB5C", Offset = "0x9CEB5C", VA = "0x9CEB5C")]
	public static List<byte[]> ReadListByteArray(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x60031A3")]
	public static List<TItem> ReadListSerializable<TItem>(Stream stream) where TItem : ICompactSerializable, new()
	{
		return null;
	}

	[Token(Token = "0x60031A4")]
	public static List<TEnum> ReadListEnum<TEnum>(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x60031A5")]
	public static List<TItem> ReadNestedList<TItem>(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x60031A6")]
	private static TDictionary ReadDictionaryFromList<TDictionary>(Stream stream)
	{
		//IL_0002: Expected VT, but got Obj
		return (TDictionary)null;
	}

	[Token(Token = "0x60031A7")]
	private static TList ReadListFromList<TList>(Stream stream)
	{
		//IL_0002: Expected VT, but got Obj
		return (TList)null;
	}

	[Token(Token = "0x60031A8")]
	public static void WriteReadOnlyCollection<TItem>(Stream stream, ReadOnlyCollection<TItem> collection)
	{
	}

	[Token(Token = "0x60031A9")]
	public static ReadOnlyCollection<TItem> ReadReadOnlyCollection<TItem>(Stream stream)
	{
		return null;
	}

	[Token(Token = "0x60031AB")]
	[Address(RVA = "0x9CF9C0", Offset = "0x9CF9C0", VA = "0x9CF9C0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F694", Offset = "0x84F694")]
	private static DataType _003CGetCompactType_003Em__0(Type type)
	{
		return default;
	}
}
