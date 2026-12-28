using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000775")]
public class ResourcesDatabasePrefs : ScriptableObject
{
	[Token(Token = "0x400274F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static readonly string _sPrefsFileName;

	[Token(Token = "0x4002750")]
	private const string _kAssetPrefsPath = "Assets/Resources";

	[Token(Token = "0x4002751")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static ResourcesDatabasePrefs _sInstance;

	[Token(Token = "0x4002752")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SerializeField]
	[HideInInspector]
	private StringToStringData.Dictionary _prefs;

	[Token(Token = "0x1700044A")]
	private static ResourcesDatabasePrefs sInstance
	{
		[Token(Token = "0x6002A60")]
		[Address(RVA = "0x19585E8", Offset = "0x19585E8", VA = "0x19585E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002A5F")]
	[Address(RVA = "0x1958580", Offset = "0x1958580", VA = "0x1958580")]
	public ResourcesDatabasePrefs()
	{
	}

	[Token(Token = "0x6002A61")]
	[Address(RVA = "0x19587A4", Offset = "0x19587A4", VA = "0x19587A4")]
	public static void SetConstantString(string key, string value)
	{
	}

	[Token(Token = "0x6002A62")]
	[Address(RVA = "0x1958A3C", Offset = "0x1958A3C", VA = "0x1958A3C")]
	public static void SetDynamicString(string key, string value)
	{
	}

	[Token(Token = "0x6002A63")]
	[Address(RVA = "0x195881C", Offset = "0x195881C", VA = "0x195881C")]
	private static void SetString(string key, string value, bool constant = true)
	{
	}

	[Token(Token = "0x6002A64")]
	[Address(RVA = "0x1958AB4", Offset = "0x1958AB4", VA = "0x1958AB4")]
	public static string GetString(string key, [Optional] string defaultValue)
	{
		return null;
	}

	[Token(Token = "0x6002A65")]
	[Address(RVA = "0x1958C04", Offset = "0x1958C04", VA = "0x1958C04")]
	public static bool HasKey(string key)
	{
		return default;
	}

	[Token(Token = "0x6002A66")]
	[Address(RVA = "0x1958D10", Offset = "0x1958D10", VA = "0x1958D10")]
	public static void DeleteKey(string key)
	{
	}
}
