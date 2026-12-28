using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20007AE")]
public static class BhvrExtensions
{
	[Token(Token = "0x4002812")]
	[FieldOffset(Offset = "0x0")]
	private static System.Random _sRandom;

	[Token(Token = "0x6002BDC")]
	public static void SafeDynamicPersistentInvoke<T>(this UnityEvent<T> unityEvent, T parameter)
	{
	}

	[Token(Token = "0x6002BDD")]
	public static T GetOrCreateValue<U, T>(this Dictionary<U, T> dictionnary, U key) where T : new()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002BDE")]
	[Address(RVA = "0x1966418", Offset = "0x1966418", VA = "0x1966418")]
	public static Transform FindChildRecursive(this Transform t, string name)
	{
		return null;
	}

	[Token(Token = "0x6002BDF")]
	public static void RemoveComponentsOfType<T>(this GameObject gameObject, bool includeChildren = false, bool includeInactive = false) where T : Component
	{
	}

	[Token(Token = "0x6002BE0")]
	public static T GetOrAddComponent<T>(this GameObject obj) where T : Component
	{
		return null;
	}

	[Token(Token = "0x6002BE1")]
	public static bool HasComponent<T>(this GameObject obj) where T : Component
	{
		return default;
	}

	[Token(Token = "0x6002BE2")]
	public static T GetOrAddComponent<T>(this Component obj) where T : Component
	{
		return null;
	}

	[Token(Token = "0x6002BE3")]
	public static T GetComponentInParent<T>(this Component obj, bool includeInactive) where T : Component
	{
		return null;
	}

	[Token(Token = "0x6002BE4")]
	public static bool AddUnique<T>(this List<T> list, T item)
	{
		return default;
	}

	[Token(Token = "0x6002BE5")]
	public static void AddRangeUnique<T>(this List<T> list, IEnumerable<T> listToAdd)
	{
	}

	[Token(Token = "0x6002BE6")]
	public static T ToEnum<T>(this string name)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002BE7")]
	[Address(RVA = "0x19665A0", Offset = "0x19665A0", VA = "0x19665A0")]
	public static string UppercaseFirst(this string s)
	{
		return null;
	}

	[Token(Token = "0x6002BE8")]
	[Address(RVA = "0x19666D4", Offset = "0x19666D4", VA = "0x19666D4")]
	public static string ToHexadecimal(this Color color, bool includeAlpha = true)
	{
		return null;
	}

	[Token(Token = "0x6002BE9")]
	public static bool TryGetValue<T, U>(this U[] array, int index, out T value, bool includeNull = false) where T : U
	{
		return default;
	}

	[Token(Token = "0x6002BEA")]
	public static bool TryGetValue<T, U>(this U[] array, int index, bool includeNull = false) where T : U
	{
		return default;
	}

	[Token(Token = "0x6002BEB")]
	public static T SafeGetValue<T, U>(this U[] array, int index) where T : U
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002BEC")]
	public static T Clamp<T>(this T value, T min, T max) where T : struct, IComparable<T>
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002BED")]
	public static T ClampMin<T>(this T value, T min) where T : struct, IComparable<T>
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002BEE")]
	public static T ClampMax<T>(this T value, T max) where T : struct, IComparable<T>
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002BEF")]
	public static bool Between<T>(this T value, T min, T max, bool inclMax = true) where T : struct, IComparable<T>
	{
		return default;
	}

	[Token(Token = "0x6002BF0")]
	public static void Shuffle<T>(this List<T> list)
	{
	}

	[Token(Token = "0x6002BF1")]
	public static bool TryGetTypedValue<T, U, Ux>(this IDictionary<T, U> dict, T key, out Ux value) where Ux : U
	{
		return default;
	}

	[Token(Token = "0x6002BF2")]
	public static void AddRange<T, U>(this List<T> list, IEnumerable<U> collection) where U : T
	{
	}

	[Token(Token = "0x6002BF3")]
	public static void AddRange<T, U>(this List<T> list, List<U> collection) where U : T
	{
	}

	[Token(Token = "0x6002BF4")]
	[Address(RVA = "0x1966884", Offset = "0x1966884", VA = "0x1966884")]
	public static void SafeInvoke(this Action action)
	{
	}

	[Token(Token = "0x6002BF5")]
	public static void SafeInvoke<T>(this Action<T> action, T arg)
	{
	}

	[Token(Token = "0x6002BF6")]
	public static bool SafeInvoke<T, U>(this Action<T, U> action, T arg1, U arg2)
	{
		return default;
	}

	[Token(Token = "0x6002BF7")]
	public static bool SafeInvoke<T, U, V>(this Action<T, U, V> action, T arg1, U arg2, V arg3)
	{
		return default;
	}

	[Token(Token = "0x6002BF8")]
	public static bool SafeInvoke<T, U, V, W>(this Action<T, U, V, W> action, T arg1, U arg2, V arg3, W arg4)
	{
		return default;
	}

	[Token(Token = "0x6002BF9")]
	[Address(RVA = "0x196689C", Offset = "0x196689C", VA = "0x196689C")]
	public static void SafeInvoke(this UnityEvent action)
	{
	}

	[Token(Token = "0x6002BFA")]
	[Address(RVA = "0x19668B4", Offset = "0x19668B4", VA = "0x19668B4")]
	public static string BackSlash(this string value)
	{
		return null;
	}

	[Token(Token = "0x6002BFB")]
	[Address(RVA = "0x19668E8", Offset = "0x19668E8", VA = "0x19668E8")]
	public static string ForwardSlash(this string value)
	{
		return null;
	}

	[Token(Token = "0x6002BFC")]
	[Address(RVA = "0x196691C", Offset = "0x196691C", VA = "0x196691C")]
	public static string TrimSlashes(this string value)
	{
		return null;
	}

	[Token(Token = "0x6002BFD")]
	[Address(RVA = "0x19669D8", Offset = "0x19669D8", VA = "0x19669D8")]
	public static bool EqualsFast(this string str, string str2)
	{
		return default;
	}

	[Token(Token = "0x6002BFE")]
	[Address(RVA = "0x1966A00", Offset = "0x1966A00", VA = "0x1966A00")]
	public static bool Contains(this string source, string toCheck, StringComparison comp)
	{
		return default;
	}

	[Token(Token = "0x6002BFF")]
	[Address(RVA = "0x1966A50", Offset = "0x1966A50", VA = "0x1966A50")]
	public static bool EndsWithFast(this string str, string str2)
	{
		return default;
	}

	[Token(Token = "0x6002C00")]
	[Address(RVA = "0x1966BB0", Offset = "0x1966BB0", VA = "0x1966BB0")]
	public static bool StartsWithFast(this string str, string str2)
	{
		return default;
	}

	[Token(Token = "0x6002C01")]
	public static bool IsAnyOf<T>(this T value, params T[] values) where T : struct, IFormattable, IConvertible, IComparable
	{
		return default;
	}

	[Token(Token = "0x6002C02")]
	[Address(RVA = "0x1966D00", Offset = "0x1966D00", VA = "0x1966D00")]
	public static string UrlEncode(this string input)
	{
		return null;
	}

	[Token(Token = "0x6002C03")]
	public static bool IsDefinedEnum<T>(this string str)
	{
		return default;
	}

	[Token(Token = "0x6002C04")]
	[Address(RVA = "0x1966EDC", Offset = "0x1966EDC", VA = "0x1966EDC")]
	public static int ToInt(this string str)
	{
		return default;
	}

	[Token(Token = "0x6002C05")]
	[Address(RVA = "0x196706C", Offset = "0x196706C", VA = "0x196706C")]
	public static long ToLong(this string str)
	{
		return default;
	}

	[Token(Token = "0x6002C06")]
	[Address(RVA = "0x19671FC", Offset = "0x19671FC", VA = "0x19671FC")]
	public static float ToFloat(this string str)
	{
		return default;
	}

	[Token(Token = "0x6002C07")]
	[Address(RVA = "0x196738C", Offset = "0x196738C", VA = "0x196738C")]
	public static double ToDouble(this string str)
	{
		return default;
	}

	[Token(Token = "0x6002C08")]
	[Address(RVA = "0x196751C", Offset = "0x196751C", VA = "0x196751C")]
	public static string ToLowerFirstChar(this string str)
	{
		return null;
	}

	[Token(Token = "0x6002C09")]
	[Address(RVA = "0x196778C", Offset = "0x196778C", VA = "0x196778C")]
	public static bool IsEqualOrNullOrEmpty(this string str, string other)
	{
		return default;
	}

	[Token(Token = "0x6002C0A")]
	[Address(RVA = "0x196103C", Offset = "0x196103C", VA = "0x196103C")]
	public static bool IsNullOrWhiteSpace(this string str)
	{
		return default;
	}

	[Token(Token = "0x6002C0B")]
	public static bool IsNullOrEmpty<T>(this List<T> list)
	{
		return default;
	}

	[Token(Token = "0x6002C0C")]
	public static bool IsNullOrEmpty<T>(this T[] array)
	{
		return default;
	}

	[Token(Token = "0x6002C0D")]
	public static void RemoveWhere<T, U>(this Dictionary<T, U> dict, Predicate<T> removePredicate)
	{
	}

	[Token(Token = "0x6002C0E")]
	[Address(RVA = "0x1967890", Offset = "0x1967890", VA = "0x1967890")]
	public static long GetUnixTimestamp(this DateTime utcDateTime)
	{
		return default;
	}
}
