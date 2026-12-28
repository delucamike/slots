using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001CF")]
public static class AndroidNativeNotifications
{
	[Token(Token = "0x6000A1D")]
	[Address(RVA = "0x18CFA14", Offset = "0x18CFA14", VA = "0x18CFA14")]
	public static AndroidJavaObject GetNativeNotifications(out AndroidJavaObject context)
	{
		return null;
	}

	[Token(Token = "0x6000A1E")]
	[Address(RVA = "0x18CFBF8", Offset = "0x18CFBF8", VA = "0x18CFBF8")]
	public static void CreateChannel(this AndroidJavaObject nativeNotifications, string channelId, string channelTittle, NotificationChannelImportance imporance, string description, bool enableLights, bool enableVibration, bool canShowBadge)
	{
	}

	[Token(Token = "0x6000A1F")]
	[Address(RVA = "0x18CFEEC", Offset = "0x18CFEEC", VA = "0x18CFEEC")]
	public static AndroidJavaObject ScheduleNotification(this AndroidJavaObject nativeNotifications, int id, string channelId, long delayMs, string title, string message)
	{
		return null;
	}

	[Token(Token = "0x6000A20")]
	[Address(RVA = "0x18D011C", Offset = "0x18D011C", VA = "0x18D011C")]
	public static void SendNotification(this AndroidJavaObject nativeNotifications, AndroidJavaObject context, AndroidJavaObject intent)
	{
	}

	[Token(Token = "0x6000A21")]
	[Address(RVA = "0x18D0234", Offset = "0x18D0234", VA = "0x18D0234")]
	public static void CancelAll(this AndroidJavaObject nativeNotifications)
	{
	}
}
