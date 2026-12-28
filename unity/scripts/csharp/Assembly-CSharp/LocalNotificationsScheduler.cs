using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20001D0")]
public class LocalNotificationsScheduler
{
	[Token(Token = "0x400099F")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<string, DateTime> _lastFiredDateOfNotifications;

	[Token(Token = "0x6000A22")]
	[Address(RVA = "0x192FE88", Offset = "0x192FE88", VA = "0x192FE88")]
	public LocalNotificationsScheduler()
	{
	}

	[Token(Token = "0x6000A23")]
	[Address(RVA = "0x192FEF8", Offset = "0x192FEF8", VA = "0x192FEF8")]
	public void ScheduleAllLocalNotifications()
	{
	}

	[Token(Token = "0x6000A24")]
	[Address(RVA = "0x1930470", Offset = "0x1930470", VA = "0x1930470")]
	private void ScheduleLocalNotification(NotificationParameters notificationParameters, int badgeNumber)
	{
	}

	[Token(Token = "0x6000A25")]
	[Address(RVA = "0x19305D8", Offset = "0x19305D8", VA = "0x19305D8")]
	public void CancelAllScheduledLocalNotifications()
	{
	}

	[Token(Token = "0x6000A26")]
	[Address(RVA = "0x1930614", Offset = "0x1930614", VA = "0x1930614")]
	public DateTime LastFireDateForNotification(string notificationKey)
	{
		return default;
	}

	[Token(Token = "0x6000A27")]
	[Address(RVA = "0x19306EC", Offset = "0x19306EC", VA = "0x19306EC")]
	private NotificationParameters Schedule(NotificationParameters notificationParameters)
	{
		return null;
	}

	[Token(Token = "0x6000A28")]
	[Address(RVA = "0x1930268", Offset = "0x1930268", VA = "0x1930268")]
	private NotificationParameters CreateReturnBonusNotification(NotificationTemplate template, TimeSpan remainingTime)
	{
		return null;
	}

	[Token(Token = "0x6000A29")]
	[Address(RVA = "0x1930338", Offset = "0x1930338", VA = "0x1930338")]
	private NotificationParameters CreatePiggyBankNotification(NotificationTemplate template, TimeSpan remainingTime)
	{
		return null;
	}
}
