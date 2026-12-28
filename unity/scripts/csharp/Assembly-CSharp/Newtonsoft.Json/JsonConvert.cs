using System;
using System.IO;
using System.Xml;
using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x20008D9")]
public static class JsonConvert
{
	[Token(Token = "0x4002C77")]
	[FieldOffset(Offset = "0x0")]
	public static readonly string True;

	[Token(Token = "0x4002C78")]
	[FieldOffset(Offset = "0x8")]
	public static readonly string False;

	[Token(Token = "0x4002C79")]
	[FieldOffset(Offset = "0x10")]
	public static readonly string Null;

	[Token(Token = "0x4002C7A")]
	[FieldOffset(Offset = "0x18")]
	public static readonly string Undefined;

	[Token(Token = "0x4002C7B")]
	[FieldOffset(Offset = "0x20")]
	public static readonly string PositiveInfinity;

	[Token(Token = "0x4002C7C")]
	[FieldOffset(Offset = "0x28")]
	public static readonly string NegativeInfinity;

	[Token(Token = "0x4002C7D")]
	[FieldOffset(Offset = "0x30")]
	public static readonly string NaN;

	[Token(Token = "0x4002C7E")]
	[FieldOffset(Offset = "0x38")]
	internal static readonly long InitialJavaScriptDateTicks;

	[Token(Token = "0x60035E7")]
	[Address(RVA = "0xE84B88", Offset = "0xE84B88", VA = "0xE84B88")]
	public static string ToString(DateTime value)
	{
		return null;
	}

	[Token(Token = "0x60035E8")]
	[Address(RVA = "0xE84F8C", Offset = "0xE84F8C", VA = "0xE84F8C")]
	public static string ToString(DateTimeOffset value)
	{
		return null;
	}

	[Token(Token = "0x60035E9")]
	[Address(RVA = "0xE84D0C", Offset = "0xE84D0C", VA = "0xE84D0C")]
	private static TimeSpan GetUtcOffset(DateTime dateTime)
	{
		return default;
	}

	[Token(Token = "0x60035EA")]
	[Address(RVA = "0xE85108", Offset = "0xE85108", VA = "0xE85108")]
	internal static void WriteDateTimeString(TextWriter writer, DateTime value)
	{
	}

	[Token(Token = "0x60035EB")]
	[Address(RVA = "0xE84DA4", Offset = "0xE84DA4", VA = "0xE84DA4")]
	internal static void WriteDateTimeString(TextWriter writer, DateTime value, TimeSpan offset, DateTimeKind kind)
	{
	}

	[Token(Token = "0x60035EC")]
	[Address(RVA = "0xE85238", Offset = "0xE85238", VA = "0xE85238")]
	private static long ToUniversalTicks(DateTime dateTime)
	{
		return default;
	}

	[Token(Token = "0x60035ED")]
	[Address(RVA = "0xE852E0", Offset = "0xE852E0", VA = "0xE852E0")]
	private static long ToUniversalTicks(DateTime dateTime, TimeSpan offset)
	{
		return default;
	}

	[Token(Token = "0x60035EE")]
	[Address(RVA = "0xE851B4", Offset = "0xE851B4", VA = "0xE851B4")]
	internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, TimeSpan offset)
	{
		return default;
	}

	[Token(Token = "0x60035EF")]
	[Address(RVA = "0xE7A970", Offset = "0xE7A970", VA = "0xE7A970")]
	internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime)
	{
		return default;
	}

	[Token(Token = "0x60035F0")]
	[Address(RVA = "0xE853FC", Offset = "0xE853FC", VA = "0xE853FC")]
	internal static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, bool convertToUtc)
	{
		return default;
	}

	[Token(Token = "0x60035F1")]
	[Address(RVA = "0xE85370", Offset = "0xE85370", VA = "0xE85370")]
	private static long UniversialTicksToJavaScriptTicks(long universialTicks)
	{
		return default;
	}

	[Token(Token = "0x60035F2")]
	[Address(RVA = "0xE77010", Offset = "0xE77010", VA = "0xE77010")]
	internal static DateTime ConvertJavaScriptTicksToDateTime(long javaScriptTicks)
	{
		return default;
	}

	[Token(Token = "0x60035F3")]
	[Address(RVA = "0xE854C0", Offset = "0xE854C0", VA = "0xE854C0")]
	public static string ToString(bool value)
	{
		return null;
	}

	[Token(Token = "0x60035F4")]
	[Address(RVA = "0xE8555C", Offset = "0xE8555C", VA = "0xE8555C")]
	public static string ToString(char value)
	{
		return null;
	}

	[Token(Token = "0x60035F5")]
	[Address(RVA = "0xE8566C", Offset = "0xE8566C", VA = "0xE8566C")]
	public static string ToString(Enum value)
	{
		return null;
	}

	[Token(Token = "0x60035F6")]
	[Address(RVA = "0xE856C8", Offset = "0xE856C8", VA = "0xE856C8")]
	public static string ToString(int value)
	{
		return null;
	}

	[Token(Token = "0x60035F7")]
	[Address(RVA = "0xE85750", Offset = "0xE85750", VA = "0xE85750")]
	public static string ToString(short value)
	{
		return null;
	}

	[Token(Token = "0x60035F8")]
	[Address(RVA = "0xE857D8", Offset = "0xE857D8", VA = "0xE857D8")]
	public static string ToString(ushort value)
	{
		return null;
	}

	[Token(Token = "0x60035F9")]
	[Address(RVA = "0xE85860", Offset = "0xE85860", VA = "0xE85860")]
	public static string ToString(uint value)
	{
		return null;
	}

	[Token(Token = "0x60035FA")]
	[Address(RVA = "0xE858E8", Offset = "0xE858E8", VA = "0xE858E8")]
	public static string ToString(long value)
	{
		return null;
	}

	[Token(Token = "0x60035FB")]
	[Address(RVA = "0xE85970", Offset = "0xE85970", VA = "0xE85970")]
	public static string ToString(ulong value)
	{
		return null;
	}

	[Token(Token = "0x60035FC")]
	[Address(RVA = "0xE859F8", Offset = "0xE859F8", VA = "0xE859F8")]
	public static string ToString(float value)
	{
		return null;
	}

	[Token(Token = "0x60035FD")]
	[Address(RVA = "0xE85BD0", Offset = "0xE85BD0", VA = "0xE85BD0")]
	public static string ToString(double value)
	{
		return null;
	}

	[Token(Token = "0x60035FE")]
	[Address(RVA = "0xE85AC8", Offset = "0xE85AC8", VA = "0xE85AC8")]
	private static string EnsureDecimalPlace(double value, string text)
	{
		return null;
	}

	[Token(Token = "0x60035FF")]
	[Address(RVA = "0xE85CA0", Offset = "0xE85CA0", VA = "0xE85CA0")]
	private static string EnsureDecimalPlace(string text)
	{
		return null;
	}

	[Token(Token = "0x6003600")]
	[Address(RVA = "0xE85D48", Offset = "0xE85D48", VA = "0xE85D48")]
	public static string ToString(byte value)
	{
		return null;
	}

	[Token(Token = "0x6003601")]
	[Address(RVA = "0xE85DD0", Offset = "0xE85DD0", VA = "0xE85DD0")]
	public static string ToString(sbyte value)
	{
		return null;
	}

	[Token(Token = "0x6003602")]
	[Address(RVA = "0xE85E58", Offset = "0xE85E58", VA = "0xE85E58")]
	public static string ToString(decimal value)
	{
		return null;
	}

	[Token(Token = "0x6003603")]
	[Address(RVA = "0xE85F0C", Offset = "0xE85F0C", VA = "0xE85F0C")]
	public static string ToString(Guid value)
	{
		return null;
	}

	[Token(Token = "0x6003604")]
	[Address(RVA = "0xE86020", Offset = "0xE86020", VA = "0xE86020")]
	public static string ToString(TimeSpan value)
	{
		return null;
	}

	[Token(Token = "0x6003605")]
	[Address(RVA = "0xE860F4", Offset = "0xE860F4", VA = "0xE860F4")]
	public static string ToString(Uri value)
	{
		return null;
	}

	[Token(Token = "0x6003606")]
	[Address(RVA = "0xE855F8", Offset = "0xE855F8", VA = "0xE855F8")]
	public static string ToString(string value)
	{
		return null;
	}

	[Token(Token = "0x6003607")]
	[Address(RVA = "0xE861D4", Offset = "0xE861D4", VA = "0xE861D4")]
	public static string ToString(string value, char delimter)
	{
		return null;
	}

	[Token(Token = "0x6003608")]
	[Address(RVA = "0xE861E4", Offset = "0xE861E4", VA = "0xE861E4")]
	public static string ToString(object value)
	{
		return null;
	}

	[Token(Token = "0x6003609")]
	[Address(RVA = "0xE873C8", Offset = "0xE873C8", VA = "0xE873C8")]
	private static bool IsJsonPrimitiveTypeCode(TypeCode typeCode)
	{
		return default;
	}

	[Token(Token = "0x600360A")]
	[Address(RVA = "0xE873EC", Offset = "0xE873EC", VA = "0xE873EC")]
	internal static bool IsJsonPrimitiveType(Type type)
	{
		return default;
	}

	[Token(Token = "0x600360B")]
	[Address(RVA = "0xE87608", Offset = "0xE87608", VA = "0xE87608")]
	internal static bool IsJsonPrimitive(object value)
	{
		return default;
	}

	[Token(Token = "0x600360C")]
	[Address(RVA = "0xE877C8", Offset = "0xE877C8", VA = "0xE877C8")]
	public static string SerializeObject(object value)
	{
		return null;
	}

	[Token(Token = "0x600360D")]
	[Address(RVA = "0xE87A14", Offset = "0xE87A14", VA = "0xE87A14")]
	public static string SerializeObject(object value, Formatting formatting)
	{
		return null;
	}

	[Token(Token = "0x600360E")]
	[Address(RVA = "0xE87A8C", Offset = "0xE87A8C", VA = "0xE87A8C")]
	public static string SerializeObject(object value, params JsonConverter[] converters)
	{
		return null;
	}

	[Token(Token = "0x600360F")]
	[Address(RVA = "0xE87B04", Offset = "0xE87B04", VA = "0xE87B04")]
	public static string SerializeObject(object value, Formatting formatting, params JsonConverter[] converters)
	{
		return null;
	}

	[Token(Token = "0x6003610")]
	[Address(RVA = "0xE87834", Offset = "0xE87834", VA = "0xE87834")]
	public static string SerializeObject(object value, Formatting formatting, JsonSerializerSettings settings)
	{
		return null;
	}

	[Token(Token = "0x6003611")]
	[Address(RVA = "0xE88008", Offset = "0xE88008", VA = "0xE88008")]
	public static object DeserializeObject(string value)
	{
		return null;
	}

	[Token(Token = "0x6003612")]
	[Address(RVA = "0xE88268", Offset = "0xE88268", VA = "0xE88268")]
	public static object DeserializeObject(string value, JsonSerializerSettings settings)
	{
		return null;
	}

	[Token(Token = "0x6003613")]
	[Address(RVA = "0xE882E0", Offset = "0xE882E0", VA = "0xE882E0")]
	public static object DeserializeObject(string value, Type type)
	{
		return null;
	}

	[Token(Token = "0x6003614")]
	public static T DeserializeObject<T>(string value)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003615")]
	public static T DeserializeAnonymousType<T>(string value, T anonymousTypeObject)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003616")]
	public static T DeserializeObject<T>(string value, params JsonConverter[] converters)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003617")]
	public static T DeserializeObject<T>(string value, JsonSerializerSettings settings)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003618")]
	[Address(RVA = "0xE88358", Offset = "0xE88358", VA = "0xE88358")]
	public static object DeserializeObject(string value, Type type, params JsonConverter[] converters)
	{
		return null;
	}

	[Token(Token = "0x6003619")]
	[Address(RVA = "0xE88074", Offset = "0xE88074", VA = "0xE88074")]
	public static object DeserializeObject(string value, Type type, JsonSerializerSettings settings)
	{
		return null;
	}

	[Token(Token = "0x600361A")]
	[Address(RVA = "0xE884D8", Offset = "0xE884D8", VA = "0xE884D8")]
	public static void PopulateObject(string value, object target)
	{
	}

	[Token(Token = "0x600361B")]
	[Address(RVA = "0xE88550", Offset = "0xE88550", VA = "0xE88550")]
	public static void PopulateObject(string value, object target, JsonSerializerSettings settings)
	{
	}

	[Token(Token = "0x600361C")]
	[Address(RVA = "0xE88748", Offset = "0xE88748", VA = "0xE88748")]
	public static string SerializeXmlNode(XmlNode node)
	{
		return null;
	}

	[Token(Token = "0x600361D")]
	[Address(RVA = "0xE887B0", Offset = "0xE887B0", VA = "0xE887B0")]
	public static string SerializeXmlNode(XmlNode node, Formatting formatting)
	{
		return null;
	}

	[Token(Token = "0x600361E")]
	[Address(RVA = "0xE888AC", Offset = "0xE888AC", VA = "0xE888AC")]
	public static string SerializeXmlNode(XmlNode node, Formatting formatting, bool omitRootObject)
	{
		return null;
	}

	[Token(Token = "0x600361F")]
	[Address(RVA = "0xE889B8", Offset = "0xE889B8", VA = "0xE889B8")]
	public static XmlDocument DeserializeXmlNode(string value)
	{
		return null;
	}

	[Token(Token = "0x6003620")]
	[Address(RVA = "0xE88A20", Offset = "0xE88A20", VA = "0xE88A20")]
	public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName)
	{
		return null;
	}

	[Token(Token = "0x6003621")]
	[Address(RVA = "0xE88A98", Offset = "0xE88A98", VA = "0xE88A98")]
	public static XmlDocument DeserializeXmlNode(string value, string deserializeRootElementName, bool writeArrayAttribute)
	{
		return null;
	}
}
