using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004E6")]
public static class AndroidPermissionManager
{
	[Token(Token = "0x20004E7")]
	public enum PermissionState
	{
		[Token(Token = "0x4001DE5")]
		PermissionGranted = 0,
		[Token(Token = "0x4001DE6")]
		PermissionDenied = -1
	}

	[Token(Token = "0x4001DDF")]
	public const string WRITE_EXTERNAL_STORAGE = "android.permission.WRITE_EXTERNAL_STORAGE";

	[Token(Token = "0x4001DE0")]
	public const string READ_EXTERNAL_STORAGE = "android.permission.READ_EXTERNAL_STORAGE";

	[Token(Token = "0x4001DE1")]
	private const string APPLICATION_DETAILS_SETTINGS = "android.settings.APPLICATION_DETAILS_SETTINGS";

	[Token(Token = "0x4001DE2")]
	[FieldOffset(Offset = "0x0")]
	private static AndroidJavaObject _androidActivity;

	[Token(Token = "0x4001DE3")]
	[FieldOffset(Offset = "0x8")]
	private static AndroidJavaObject _androidPermissionManager;

	[Token(Token = "0x170002B9")]
	private static AndroidJavaObject AndroidActivity
	{
		[Token(Token = "0x6001E87")]
		[Address(RVA = "0x18D02C0", Offset = "0x18D02C0", VA = "0x18D02C0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002BA")]
	private static AndroidJavaObject JavaPermissionManager
	{
		[Token(Token = "0x6001E88")]
		[Address(RVA = "0x18D037C", Offset = "0x18D037C", VA = "0x18D037C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001E89")]
	[Address(RVA = "0x18D0444", Offset = "0x18D0444", VA = "0x18D0444")]
	public static bool IsPermissionGranted(string permission)
	{
		return default;
	}

	[Token(Token = "0x6001E8A")]
	[Address(RVA = "0x18D056C", Offset = "0x18D056C", VA = "0x18D056C")]
	public static void RequestPermission(string[] permissions, RequestPermissionCallback callback)
	{
	}

	[Token(Token = "0x6001E8B")]
	[Address(RVA = "0x18D06D8", Offset = "0x18D06D8", VA = "0x18D06D8")]
	public static void ShowPermissionPopup(string title, string message, string approveButton, string denyButton, PermissionPopupCallback callback)
	{
	}

	[Token(Token = "0x6001E8C")]
	[Address(RVA = "0x18D0918", Offset = "0x18D0918", VA = "0x18D0918")]
	public static void OpenDetailSettingsPage()
	{
	}

	[Token(Token = "0x6001E8D")]
	[Address(RVA = "0x18D09F4", Offset = "0x18D09F4", VA = "0x18D09F4")]
	public static bool IsObbReadable()
	{
		return default;
	}

	[Token(Token = "0x6001E8E")]
	[Address(RVA = "0x18D0AD8", Offset = "0x18D0AD8", VA = "0x18D0AD8")]
	public static bool DoesObbExists()
	{
		return default;
	}
}
