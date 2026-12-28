using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x2000749")]
public static class Utils
{
	[Token(Token = "0x20007DB")]
	public static class Memory
	{
		[Token(Token = "0x6002CC0")]
		[Address(RVA = "0x1965F60", Offset = "0x1965F60", VA = "0x1965F60")]
		public static ulong GetAvailableDiskSpace()
		{
			return default;
		}

		[Token(Token = "0x6002CC1")]
		[Address(RVA = "0x196616C", Offset = "0x196616C", VA = "0x196616C")]
		private static bool IsPermissionGranted(string permission)
		{
			return default;
		}
	}

	[Token(Token = "0x4002691")]
	[FieldOffset(Offset = "0x0")]
	public static readonly DateTime EpochTime;

	[Token(Token = "0x6002903")]
	[Address(RVA = "0x19634AC", Offset = "0x19634AC", VA = "0x19634AC")]
	public static bool IsUIObject(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x6002904")]
	[Address(RVA = "0x1963540", Offset = "0x1963540", VA = "0x1963540")]
	public static void SetLayerRecursively(GameObject go, int layer)
	{
	}

	[Token(Token = "0x6002905")]
	[Address(RVA = "0x1963854", Offset = "0x1963854", VA = "0x1963854")]
	public static Transform FindChildDeep(this Transform transform, string childName)
	{
		return null;
	}

	[Token(Token = "0x6002906")]
	[Address(RVA = "0x1963BE8", Offset = "0x1963BE8", VA = "0x1963BE8")]
	public static bool TryMethodUntilTrue(Func<bool> method, int retries)
	{
		return default;
	}

	[Token(Token = "0x6002907")]
	[Address(RVA = "0x1963C7C", Offset = "0x1963C7C", VA = "0x1963C7C")]
	public static void SafeDestroy(UnityEngine.Object objectToDestroy)
	{
	}

	[Token(Token = "0x6002908")]
	[Address(RVA = "0x1963D74", Offset = "0x1963D74", VA = "0x1963D74")]
	public static List<GameObject> GetUIVisibleObjects(List<GameObject> objects, Camera camera)
	{
		return null;
	}

	[Token(Token = "0x6002909")]
	public static E ParseEnum<E>(string serializedEnumString, E defaultValue) where E : struct, IConvertible
	{
		//IL_0002: Expected VT, but got Obj
		return (E)null;
	}

	[Token(Token = "0x600290A")]
	[Address(RVA = "0x19640D0", Offset = "0x19640D0", VA = "0x19640D0")]
	public static void RemoveChildren(Transform parent)
	{
	}

	[Token(Token = "0x600290B")]
	[Address(RVA = "0x19644F8", Offset = "0x19644F8", VA = "0x19644F8")]
	public static Bounds EncapsulateAllBounds(GameObject gameObject, bool prefabSpawnerOnly = false, float minBoundsSize = 0f)
	{
		return default;
	}

	[Token(Token = "0x600290C")]
	[Address(RVA = "0x1964730", Offset = "0x1964730", VA = "0x1964730")]
	private static void EncapsulateHelper(ref Bounds targetBounds, ref bool initialized, Bounds boundsToEncapsulate)
	{
	}

	[Token(Token = "0x600290D")]
	[Address(RVA = "0x1964790", Offset = "0x1964790", VA = "0x1964790")]
	public static void UnparentChildren(Transform parent)
	{
	}

	[Token(Token = "0x600290E")]
	public static T ParseEnumOrDefault<T>(string value)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x600290F")]
	[Address(RVA = "0x1964B60", Offset = "0x1964B60", VA = "0x1964B60")]
	public static float Remap(float value, float sourceMin, float sourceMax, float targetMin, float targetMax)
	{
		return default;
	}

	[Token(Token = "0x6002910")]
	public static string GetFormattedSize<T>(T bytes) where T : IConvertible
	{
		return null;
	}

	[Token(Token = "0x6002911")]
	public static string GetFormattedSize<T>(T bytes, T scale) where T : IConvertible
	{
		return null;
	}

	[Token(Token = "0x6002912")]
	[Address(RVA = "0x1964C14", Offset = "0x1964C14", VA = "0x1964C14")]
	private static int HexToInt(char hexChar)
	{
		return default;
	}

	[Token(Token = "0x6002913")]
	[Address(RVA = "0x1964C48", Offset = "0x1964C48", VA = "0x1964C48")]
	public static Color HexToColor(string color)
	{
		return default;
	}

	[Token(Token = "0x6002914")]
	[Address(RVA = "0x196525C", Offset = "0x196525C", VA = "0x196525C")]
	public static string ColorToHex(Color32 color)
	{
		return null;
	}

	[Token(Token = "0x6002915")]
	public static T CycleEnum<T>(T value, bool increment = true)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002916")]
	[Address(RVA = "0x1965478", Offset = "0x1965478", VA = "0x1965478")]
	public static string GetGameObjectPath(GameObject gameObject)
	{
		return null;
	}

	[Token(Token = "0x6002917")]
	[Address(RVA = "0x1965634", Offset = "0x1965634", VA = "0x1965634")]
	public static bool IsSubclassOfRawGeneric(Type generic, Type toCheck)
	{
		return default;
	}

	[Token(Token = "0x6002918")]
	[Address(RVA = "0x196573C", Offset = "0x196573C", VA = "0x196573C")]
	public static string GetAssetPathFromFullPath(string fullPath)
	{
		return null;
	}

	[Token(Token = "0x6002919")]
	[Address(RVA = "0x1965848", Offset = "0x1965848", VA = "0x1965848")]
	public static string PathCombine(params string[] args)
	{
		return null;
	}

	[Token(Token = "0x600291A")]
	[Address(RVA = "0x1965958", Offset = "0x1965958", VA = "0x1965958")]
	public static int FirstAvailableIndex(List<int> arr, int minValue = 1, bool ignoreDuplicateCheck = false)
	{
		return default;
	}

	[Token(Token = "0x600291B")]
	public static void Swap<T>(ref T a, ref T b)
	{
	}

	[Token(Token = "0x600291C")]
	[Address(RVA = "0x1965D38", Offset = "0x1965D38", VA = "0x1965D38")]
	public static DateTime GetUTCDateTimeFromUnixTimestamp(long unixTimestamp)
	{
		return default;
	}
}
