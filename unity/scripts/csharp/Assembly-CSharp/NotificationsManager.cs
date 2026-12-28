using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x20001D2")]
public class NotificationsManager : ManagerSingleton<NotificationsManager>
{
	[Token(Token = "0x40009A7")]
	[FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle NotificationLogger;

	[Token(Token = "0x40009A8")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "ListAttribute", RVA = "0x822164", Offset = "0x822164")]
	public List<NotificationTemplate> LocalNotifications;

	[Token(Token = "0x40009A9")]
	[FieldOffset(Offset = "0x20")]
	private LocalNotificationsScheduler _localNotificationScheduler;

	[Token(Token = "0x40009AA")]
	[FieldOffset(Offset = "0x28")]
	private bool _isInitialized;

	[Token(Token = "0x40009AB")]
	[FieldOffset(Offset = "0x29")]
	private bool _notificationsScheduled;

	[Token(Token = "0x6000A30")]
	[Address(RVA = "0x1859E1C", Offset = "0x1859E1C", VA = "0x1859E1C")]
	public NotificationsManager()
	{
	}

	[Token(Token = "0x6000A31")]
	[Address(RVA = "0x1859E8C", Offset = "0x1859E8C", VA = "0x1859E8C", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000A32")]
	[Address(RVA = "0x1859F48", Offset = "0x1859F48", VA = "0x1859F48")]
	protected void OnApplicationPause(bool paused)
	{
	}

	[Token(Token = "0x6000A33")]
	[Address(RVA = "0x185A0C4", Offset = "0x185A0C4", VA = "0x185A0C4", Slot = "6")]
	[GameObjectUtils.IgnoreWebGLWarning]
	protected override void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6000A34")]
	[Address(RVA = "0x185A00C", Offset = "0x185A00C", VA = "0x185A00C")]
	public void ScheduleAllNotifications()
	{
	}

	[Token(Token = "0x6000A35")]
	[Address(RVA = "0x1859F0C", Offset = "0x1859F0C", VA = "0x1859F0C")]
	public void CancelAllScheduledNotifications()
	{
	}
}
