using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200073B")]
public class AppSettingsBinding
{
	[Token(Token = "0x4002654")]
	private const string kGuestId = "GuestID";

	[Token(Token = "0x4002655")]
	private const string kSocialId = "SocialID";

	[Token(Token = "0x4002656")]
	[FieldOffset(Offset = "0x0")]
	private static AndroidJavaClass _appSettings;

	[Token(Token = "0x170003E1")]
	private static AndroidJavaClass AppSettings
	{
		[Token(Token = "0x60028DC")]
		[Address(RVA = "0x18D9930", Offset = "0x18D9930", VA = "0x18D9930")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60028DB")]
	[Address(RVA = "0x18D9928", Offset = "0x18D9928", VA = "0x18D9928")]
	public AppSettingsBinding()
	{
	}

	[Token(Token = "0x60028DD")]
	[Address(RVA = "0x18D99C4", Offset = "0x18D99C4", VA = "0x18D99C4")]
	public static void SetGuestId(string guestId)
	{
	}

	[Token(Token = "0x60028DE")]
	[Address(RVA = "0x18D9BE8", Offset = "0x18D9BE8", VA = "0x18D9BE8")]
	public static void ResetGuestId()
	{
	}

	[Token(Token = "0x60028DF")]
	[Address(RVA = "0x18D9D7C", Offset = "0x18D9D7C", VA = "0x18D9D7C")]
	public static void SetSocialId(string socialId)
	{
	}

	[Token(Token = "0x60028E0")]
	[Address(RVA = "0x18D9FA0", Offset = "0x18D9FA0", VA = "0x18D9FA0")]
	public static void ResetSocialId()
	{
	}
}
