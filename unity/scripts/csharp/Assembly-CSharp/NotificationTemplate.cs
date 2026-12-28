using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001D4")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x822188", Offset = "0x822188")]
public class NotificationTemplate : ScriptableObject
{
	[Token(Token = "0x20001D5")]
	public enum TextSelectionStrategy
	{
		[Token(Token = "0x40009BA")]
		FirstOrDefault,
		[Token(Token = "0x40009BB")]
		Random
	}

	[Token(Token = "0x40009AF")]
	[FieldOffset(Offset = "0x18")]
	public LocalNotificationType NotificationType;

	[Token(Token = "0x40009B0")]
	[FieldOffset(Offset = "0x1C")]
	public bool IsActive;

	[Token(Token = "0x40009B1")]
	[FieldOffset(Offset = "0x20")]
	public int BeginSafeHour;

	[Token(Token = "0x40009B2")]
	[FieldOffset(Offset = "0x24")]
	public int EndSafeHour;

	[Token(Token = "0x40009B3")]
	[FieldOffset(Offset = "0x28")]
	public long MinimumSecondsForTrigger;

	[Token(Token = "0x40009B4")]
	[FieldOffset(Offset = "0x30")]
	public long MinimumSecondsForNextTrigger;

	[Token(Token = "0x40009B5")]
	[FieldOffset(Offset = "0x38")]
	public string NotificationTitleLocKey;

	[Token(Token = "0x40009B6")]
	[FieldOffset(Offset = "0x40")]
	public string NotificationDescriptionFBLoggedInLocKey;

	[Token(Token = "0x40009B7")]
	[FieldOffset(Offset = "0x48")]
	public string[] NotificationDescriptionLocKeys;

	[Token(Token = "0x40009B8")]
	[FieldOffset(Offset = "0x50")]
	public TextSelectionStrategy DescriptionSelectionStrategy;

	[Token(Token = "0x170000F4")]
	public string NotificationKey
	{
		[Token(Token = "0x6000A38")]
		[Address(RVA = "0x185A220", Offset = "0x185A220", VA = "0x185A220")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000A37")]
	[Address(RVA = "0x185A204", Offset = "0x185A204", VA = "0x185A204")]
	public NotificationTemplate()
	{
	}

	[Token(Token = "0x6000A39")]
	[Address(RVA = "0x185A2BC", Offset = "0x185A2BC", VA = "0x185A2BC")]
	public bool IsInSafeHours(DateTime fireDate)
	{
		return default;
	}

	[Token(Token = "0x6000A3A")]
	[Address(RVA = "0x185A318", Offset = "0x185A318", VA = "0x185A318")]
	public long GetSafeDurationFromNow(DateTime unmodifiedDate)
	{
		return default;
	}

	[Token(Token = "0x6000A3B")]
	[Address(RVA = "0x185A568", Offset = "0x185A568", VA = "0x185A568")]
	public long GetDurationFromNow(DateTime fireDate)
	{
		return default;
	}

	[Token(Token = "0x6000A3C")]
	[Address(RVA = "0x185A62C", Offset = "0x185A62C", VA = "0x185A62C")]
	public long GetMinimumTimeBeforeFiringAgain(DateTime lastFireDate)
	{
		return default;
	}
}
