using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x2000630")]
public static class LoginCache
{
	[Token(Token = "0x40023C5")]
	public const string kLoginTypeName = "LoginTypeName";

	[Token(Token = "0x40023C6")]
	public const string kAccountUserId = "AccountUserId";

	[Token(Token = "0x40023C7")]
	public const string kAccountUserName = "AccountUserName";

	[Token(Token = "0x40023C8")]
	public const string kAccountDisplayname = "AccountDisplayName";

	[Token(Token = "0x40023C9")]
	public const string kAccountPassword = "AccountPassword";

	[Token(Token = "0x40023CA")]
	public const string kAccountCredential = "AccountCredential";

	[Token(Token = "0x40023CB")]
	public const string kAccountEmail = "AccountEmail";

	[Token(Token = "0x40023CC")]
	public const string kAccountToken = "AccountToken";

	[Token(Token = "0x40023CD")]
	public const string kAccountTokenExpire = "AccountTokenExpire";

	[Token(Token = "0x40023CE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static string _cachedCurrentPlayerInfo;

	[Token(Token = "0x1700030E")]
	public static Type ActiveLoginType
	{
		[Token(Token = "0x6002376")]
		[Address(RVA = "0x1935AB4", Offset = "0x1935AB4", VA = "0x1935AB4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002377")]
		[Address(RVA = "0x1935BA4", Offset = "0x1935BA4", VA = "0x1935BA4")]
		set
		{
		}
	}

	[Token(Token = "0x1700030F")]
	public static DateTime ActiveAccountTokenExpire
	{
		[Token(Token = "0x6002378")]
		[Address(RVA = "0x1935C18", Offset = "0x1935C18", VA = "0x1935C18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002379")]
		[Address(RVA = "0x1935CF0", Offset = "0x1935CF0", VA = "0x1935CF0")]
		set
		{
		}
	}

	[Token(Token = "0x17000310")]
	public static string ActiveAccountUserId
	{
		[Token(Token = "0x600237A")]
		[Address(RVA = "0x1935D5C", Offset = "0x1935D5C", VA = "0x1935D5C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600237B")]
		[Address(RVA = "0x1935DDC", Offset = "0x1935DDC", VA = "0x1935DDC")]
		private set
		{
		}
	}

	[Token(Token = "0x17000311")]
	public static string ActiveAccountUserName
	{
		[Token(Token = "0x600237C")]
		[Address(RVA = "0x1935E34", Offset = "0x1935E34", VA = "0x1935E34")]
		get
		{
			return null;
		}
		[Token(Token = "0x600237D")]
		[Address(RVA = "0x1935EB4", Offset = "0x1935EB4", VA = "0x1935EB4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000312")]
	public static string ActiveAccountDisplayName
	{
		[Token(Token = "0x600237E")]
		[Address(RVA = "0x1935F0C", Offset = "0x1935F0C", VA = "0x1935F0C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600237F")]
		[Address(RVA = "0x1935F8C", Offset = "0x1935F8C", VA = "0x1935F8C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000313")]
	public static string ActiveAccountPassword
	{
		[Token(Token = "0x6002380")]
		[Address(RVA = "0x1935FE4", Offset = "0x1935FE4", VA = "0x1935FE4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002381")]
		[Address(RVA = "0x19360B0", Offset = "0x19360B0", VA = "0x19360B0")]
		private set
		{
		}
	}

	[Token(Token = "0x17000314")]
	public static string ActiveAccountToken
	{
		[Token(Token = "0x6002382")]
		[Address(RVA = "0x1936170", Offset = "0x1936170", VA = "0x1936170")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002383")]
		[Address(RVA = "0x193623C", Offset = "0x193623C", VA = "0x193623C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000315")]
	public static string ActiveAccountCredential
	{
		[Token(Token = "0x6002384")]
		[Address(RVA = "0x19362FC", Offset = "0x19362FC", VA = "0x19362FC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002385")]
		[Address(RVA = "0x19363C8", Offset = "0x19363C8", VA = "0x19363C8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000316")]
	public static string ActiveAccountEmail
	{
		[Token(Token = "0x6002386")]
		[Address(RVA = "0x1936488", Offset = "0x1936488", VA = "0x1936488")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002387")]
		[Address(RVA = "0x1936508", Offset = "0x1936508", VA = "0x1936508")]
		private set
		{
		}
	}

	[Token(Token = "0x6002388")]
	[Address(RVA = "0x1936560", Offset = "0x1936560", VA = "0x1936560")]
	public static void Set(Type loginType, string userId, string userName, string displayName, string password, string email, [Optional] string token, [Optional] string tokenExpire)
	{
	}

	[Token(Token = "0x6002389")]
	[Address(RVA = "0x193688C", Offset = "0x193688C", VA = "0x193688C")]
	public static void Set(Type loginType, string userId)
	{
	}

	[Token(Token = "0x600238A")]
	[Address(RVA = "0x1936950", Offset = "0x1936950", VA = "0x1936950")]
	public static BaseLogin CreateLoginFromCache()
	{
		return null;
	}

	[Token(Token = "0x600238B")]
	[Address(RVA = "0x1936A54", Offset = "0x1936A54", VA = "0x1936A54")]
	public static void OnLogout()
	{
	}

	[Token(Token = "0x600238C")]
	[Address(RVA = "0x1936AE8", Offset = "0x1936AE8", VA = "0x1936AE8")]
	public static bool IsUserInfoUpToDate()
	{
		return default;
	}

	[Token(Token = "0x600238D")]
	[Address(RVA = "0x1936B64", Offset = "0x1936B64", VA = "0x1936B64")]
	public static void SaveUserInfo()
	{
	}

	[Token(Token = "0x600238E")]
	[Address(RVA = "0x1936B68", Offset = "0x1936B68", VA = "0x1936B68")]
	public static bool IsPlayerInfoUpToDate()
	{
		return default;
	}

	[Token(Token = "0x600238F")]
	[Address(RVA = "0x1936C0C", Offset = "0x1936C0C", VA = "0x1936C0C")]
	public static void SavePlayerInfo()
	{
	}

	[Token(Token = "0x6002390")]
	[Address(RVA = "0x1936C78", Offset = "0x1936C78", VA = "0x1936C78")]
	public static void Reset()
	{
	}
}
