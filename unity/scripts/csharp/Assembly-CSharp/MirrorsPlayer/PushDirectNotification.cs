using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E9")]
public class PushDirectNotification
{
	[Token(Token = "0x400258C")]
	[FieldOffset(Offset = "0x10")]
	public PushdPayload Payload;

	[Token(Token = "0x400258D")]
	[FieldOffset(Offset = "0x18")]
	public List<string> FriendsList;

	[Token(Token = "0x400258E")]
	[FieldOffset(Offset = "0x20")]
	public bool FilterFriends;

	[Token(Token = "0x400258F")]
	[FieldOffset(Offset = "0x28")]
	public string NotificationId;

	[Token(Token = "0x4002590")]
	[FieldOffset(Offset = "0x30")]
	public List<long> ScheduleNotification;

	[Token(Token = "0x60026E8")]
	[Address(RVA = "0xAA9774", Offset = "0xAA9774", VA = "0xAA9774")]
	public PushDirectNotification()
	{
	}

	[Token(Token = "0x60026E9")]
	[Address(RVA = "0xAA9970", Offset = "0xAA9970", VA = "0xAA9970")]
	public static PushDirectNotification FromJson(string json)
	{
		return null;
	}

	[Token(Token = "0x60026EA")]
	[Address(RVA = "0xAA99E4", Offset = "0xAA99E4", VA = "0xAA99E4")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x60026EB")]
	[Address(RVA = "0xAA99EC", Offset = "0xAA99EC", VA = "0xAA99EC")]
	public static string ToJson(PushDirectNotification notif)
	{
		return null;
	}

	[Token(Token = "0x60026EC")]
	[Address(RVA = "0xAA9A58", Offset = "0xAA9A58", VA = "0xAA9A58", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
