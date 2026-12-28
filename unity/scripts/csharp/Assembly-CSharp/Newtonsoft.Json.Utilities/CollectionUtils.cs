using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200094E")]
internal static class CollectionUtils
{
	[Token(Token = "0x6003BF0")]
	public static IEnumerable<T> CastValid<T>(this IEnumerable enumerable)
	{
		return null;
	}

	[Token(Token = "0x6003BF1")]
	public static List<T> CreateList<T>(params T[] values)
	{
		return null;
	}

	[Token(Token = "0x6003BF2")]
	[Address(RVA = "0xBBD724", Offset = "0xBBD724", VA = "0xBBD724")]
	public static bool IsNullOrEmpty(ICollection collection)
	{
		return default;
	}

	[Token(Token = "0x6003BF3")]
	public static bool IsNullOrEmpty<T>(ICollection<T> collection)
	{
		return default;
	}

	[Token(Token = "0x6003BF4")]
	public static bool IsNullOrEmptyOrDefault<T>(IList<T> list)
	{
		return default;
	}

	[Token(Token = "0x6003BF5")]
	public static IList<T> Slice<T>(IList<T> list, int? start, int? end)
	{
		return null;
	}

	[Token(Token = "0x6003BF6")]
	public static IList<T> Slice<T>(IList<T> list, int? start, int? end, int? step)
	{
		return null;
	}

	[Token(Token = "0x6003BF7")]
	public static Dictionary<K, List<V>> GroupBy<K, V>(ICollection<V> source, Func<V, K> keySelector)
	{
		return null;
	}

	[Token(Token = "0x6003BF8")]
	public static void AddRange<T>(this IList<T> initial, IEnumerable<T> collection)
	{
	}

	[Token(Token = "0x6003BF9")]
	[Address(RVA = "0xBBD7E0", Offset = "0xBBD7E0", VA = "0xBBD7E0")]
	public static void AddRange(this IList initial, IEnumerable collection)
	{
	}

	[Token(Token = "0x6003BFA")]
	public static List<T> Distinct<T>(List<T> collection)
	{
		return null;
	}

	[Token(Token = "0x6003BFB")]
	public static List<List<T>> Flatten<T>(params IList<T>[] lists)
	{
		return null;
	}

	[Token(Token = "0x6003BFC")]
	private static void Recurse<T>(IList<IList<T>> global, int current, Dictionary<int, T> currentSet, List<List<T>> flattenedResult)
	{
	}

	[Token(Token = "0x6003BFD")]
	public static List<T> CreateList<T>(ICollection collection)
	{
		return null;
	}

	[Token(Token = "0x6003BFE")]
	public static bool ListEquals<T>(IList<T> a, IList<T> b)
	{
		return default;
	}

	[Token(Token = "0x6003BFF")]
	public static bool TryGetSingleItem<T>(IList<T> list, out T value)
	{
		return default;
	}

	[Token(Token = "0x6003C00")]
	public static bool TryGetSingleItem<T>(IList<T> list, bool returnDefaultIfEmpty, out T value)
	{
		return default;
	}

	[Token(Token = "0x6003C01")]
	public static T GetSingleItem<T>(IList<T> list)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C02")]
	public static T GetSingleItem<T>(IList<T> list, bool returnDefaultIfEmpty)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C03")]
	public static IList<T> Minus<T>(IList<T> list, IList<T> minus)
	{
		return null;
	}

	[Token(Token = "0x6003C04")]
	[Address(RVA = "0xBBD898", Offset = "0xBBD898", VA = "0xBBD898")]
	public static IList CreateGenericList(Type listType)
	{
		return null;
	}

	[Token(Token = "0x6003C05")]
	[Address(RVA = "0xBBDA9C", Offset = "0xBBDA9C", VA = "0xBBDA9C")]
	public static IDictionary CreateGenericDictionary(Type keyType, Type valueType)
	{
		return null;
	}

	[Token(Token = "0x6003C06")]
	[Address(RVA = "0xBBDC38", Offset = "0xBBDC38", VA = "0xBBDC38")]
	public static bool IsListType(Type type)
	{
		return default;
	}

	[Token(Token = "0x6003C07")]
	[Address(RVA = "0xBBDD9C", Offset = "0xBBDD9C", VA = "0xBBDD9C")]
	public static bool IsCollectionType(Type type)
	{
		return default;
	}

	[Token(Token = "0x6003C08")]
	[Address(RVA = "0xBBDED8", Offset = "0xBBDED8", VA = "0xBBDED8")]
	public static bool IsDictionaryType(Type type)
	{
		return default;
	}

	[Token(Token = "0x6003C09")]
	[Address(RVA = "0xBABE74", Offset = "0xBABE74", VA = "0xBABE74")]
	public static IWrappedCollection CreateCollectionWrapper(object list)
	{
		return null;
	}

	[Token(Token = "0x6003C0A")]
	[Address(RVA = "0xBBE0F0", Offset = "0xBBE0F0", VA = "0xBBE0F0")]
	public static IWrappedList CreateListWrapper(object list)
	{
		return null;
	}

	[Token(Token = "0x6003C0B")]
	[Address(RVA = "0xBACA50", Offset = "0xBACA50", VA = "0xBACA50")]
	public static IWrappedDictionary CreateDictionaryWrapper(object dictionary)
	{
		return null;
	}

	[Token(Token = "0x6003C0C")]
	[Address(RVA = "0xBB2654", Offset = "0xBB2654", VA = "0xBB2654")]
	public static object CreateAndPopulateList(Type listType, Action<IList, bool> populateList)
	{
		return null;
	}

	[Token(Token = "0x6003C0D")]
	[Address(RVA = "0xBBEAEC", Offset = "0xBBEAEC", VA = "0xBBEAEC")]
	public static Array ToArray(Array initial, Type type)
	{
		return null;
	}

	[Token(Token = "0x6003C0E")]
	[Address(RVA = "0xBBEC50", Offset = "0xBBEC50", VA = "0xBBEC50")]
	private static IList<int> GetDimensions(IList values)
	{
		return null;
	}

	[Token(Token = "0x6003C0F")]
	[Address(RVA = "0xBBE934", Offset = "0xBBE934", VA = "0xBBE934")]
	public static Array ToMultidimensionalArray(IList values, Type type, int rank)
	{
		return null;
	}

	[Token(Token = "0x6003C10")]
	[Address(RVA = "0xBBF260", Offset = "0xBBF260", VA = "0xBBF260")]
	private static object JaggedArrayGetValue(IList values, int[] indices)
	{
		return null;
	}

	[Token(Token = "0x6003C11")]
	[Address(RVA = "0xBBEF24", Offset = "0xBBEF24", VA = "0xBBEF24")]
	private static void CopyFromJaggedToMultidimensionalArray(IList values, Array multidimensionalArray, int[] indices)
	{
	}

	[Token(Token = "0x6003C12")]
	public static bool AddDistinct<T>(this IList<T> list, T value)
	{
		return default;
	}

	[Token(Token = "0x6003C13")]
	public static bool AddDistinct<T>(this IList<T> list, T value, IEqualityComparer<T> comparer)
	{
		return default;
	}

	[Token(Token = "0x6003C14")]
	public static bool ContainsValue<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
	{
		return default;
	}

	[Token(Token = "0x6003C15")]
	public static bool AddRangeDistinct<T>(this IList<T> list, IEnumerable<T> values)
	{
		return default;
	}

	[Token(Token = "0x6003C16")]
	public static bool AddRangeDistinct<T>(this IList<T> list, IEnumerable<T> values, IEqualityComparer<T> comparer)
	{
		return default;
	}

	[Token(Token = "0x6003C17")]
	public static int IndexOf<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
	{
		return default;
	}

	[Token(Token = "0x6003C18")]
	public static int IndexOf<TSource>(this IEnumerable<TSource> list, TSource value) where TSource : IEquatable<TSource>
	{
		return default;
	}

	[Token(Token = "0x6003C19")]
	public static int IndexOf<TSource>(this IEnumerable<TSource> list, TSource value, IEqualityComparer<TSource> comparer)
	{
		return default;
	}

	[Token(Token = "0x6003C1A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A230", Offset = "0x85A230")]
	private static bool _003CCastValid_00601_003Em__0<T>(object o)
	{
		return default;
	}
}
