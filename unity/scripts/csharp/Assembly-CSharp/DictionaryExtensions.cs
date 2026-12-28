using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000637")]
public static class DictionaryExtensions
{
	[Token(Token = "0x60023C3")]
	[Address(RVA = "0x92B940", Offset = "0x92B940", VA = "0x92B940")]
	public static string GetString(this Dictionary<string, object> dict, string key, string defaultValue = "")
	{
		return null;
	}

	[Token(Token = "0x60023C4")]
	[Address(RVA = "0x92BCA0", Offset = "0x92BCA0", VA = "0x92BCA0")]
	public static DateTime GetDateTime(this Dictionary<string, object> dict, string key)
	{
		return default;
	}

	[Token(Token = "0x60023C5")]
	[Address(RVA = "0x92BFD0", Offset = "0x92BFD0", VA = "0x92BFD0")]
	public static int GetInt(this Dictionary<string, object> dict, string key, int defaultValue = 0)
	{
		return default;
	}

	[Token(Token = "0x60023C6")]
	[Address(RVA = "0x92C30C", Offset = "0x92C30C", VA = "0x92C30C")]
	public static uint GetUint(this Dictionary<string, object> dict, string key, uint defaultValue = 0u)
	{
		return default;
	}

	[Token(Token = "0x60023C7")]
	[Address(RVA = "0x92C648", Offset = "0x92C648", VA = "0x92C648")]
	public static long GetLong(this Dictionary<string, object> dict, string key, long defaultValue = 0L)
	{
		return default;
	}

	[Token(Token = "0x60023C8")]
	[Address(RVA = "0x92C984", Offset = "0x92C984", VA = "0x92C984")]
	public static float GetFloat(this Dictionary<string, object> dict, string key, float defaultValue = 0f)
	{
		return default;
	}

	[Token(Token = "0x60023C9")]
	[Address(RVA = "0x92CCC0", Offset = "0x92CCC0", VA = "0x92CCC0")]
	public static bool GetBool(this Dictionary<string, object> dict, string key, bool defaultValue = false)
	{
		return default;
	}

	[Token(Token = "0x60023CA")]
	[Address(RVA = "0x92CFFC", Offset = "0x92CFFC", VA = "0x92CFFC")]
	public static Type GetType(this Dictionary<string, object> dict, string key)
	{
		return null;
	}

	[Token(Token = "0x60023CB")]
	public static T GetEnum<T>(this Dictionary<string, object> dict, string key, T defaultValue)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x60023CC")]
	[Address(RVA = "0x92D358", Offset = "0x92D358", VA = "0x92D358")]
	public static RequestErrorCode GetErrorCode(this Dictionary<string, object> dict, string key, RequestErrorCode defaultValue = RequestErrorCode.None)
	{
		return default;
	}

	[Token(Token = "0x60023CD")]
	[Address(RVA = "0x92D6D0", Offset = "0x92D6D0", VA = "0x92D6D0")]
	public static Dictionary<string, object> GetDictionary(this Dictionary<string, object> dict, string key)
	{
		return null;
	}

	[Token(Token = "0x60023CE")]
	public static List<T> GetList<T>(this Dictionary<string, object> dict, string key)
	{
		return null;
	}

	[Token(Token = "0x60023CF")]
	public static List<T> GetMyDefinedList<T>(this Dictionary<string, object> dict, string key) where T : new()
	{
		return null;
	}

	[Token(Token = "0x60023D0")]
	public static T GetMyDefinedObject<T>(this Dictionary<string, object> dict, string key) where T : new()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x60023D1")]
	[Address(RVA = "0x92D90C", Offset = "0x92D90C", VA = "0x92D90C")]
	public static string GetString(this Dictionary<string, string> dict, string key, string defaultValue = "")
	{
		return null;
	}

	[Token(Token = "0x60023D2")]
	[Address(RVA = "0x92DC54", Offset = "0x92DC54", VA = "0x92DC54")]
	public static DateTime GetDateTime(this Dictionary<string, string> dict, string key)
	{
		return default;
	}

	[Token(Token = "0x60023D3")]
	[Address(RVA = "0x92DF84", Offset = "0x92DF84", VA = "0x92DF84")]
	public static string ConvertToString(this Dictionary<string, string> dict)
	{
		return null;
	}

	[Token(Token = "0x60023D4")]
	public static U GetValue<T, U>(this Dictionary<T, U> dict, T key)
	{
		//IL_0002: Expected VT, but got Obj
		return (U)null;
	}

	[Token(Token = "0x60023D5")]
	public static void SetValueAll<T, U>(this Dictionary<T, U> dict, U value)
	{
	}

	[Token(Token = "0x60023D6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845BE4", Offset = "0x845BE4")]
	private static T _003CGetList_00601_003Em__0<T>(object e)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}
}
