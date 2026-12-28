using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200063B")]
public class MirrorsCache
{
	[Token(Token = "0x200063C")]
	public enum RuntimeTargetPlatform
	{
		[Token(Token = "0x40023F4")]
		unknown = -1,
		[Token(Token = "0x40023F5")]
		iOS,
		[Token(Token = "0x40023F6")]
		android,
		[Token(Token = "0x40023F7")]
		amazon,
		[Token(Token = "0x40023F8")]
		facebook,
		[Token(Token = "0x40023F9")]
		webGL
	}

	[Token(Token = "0x40023E6")]
	public const string kLive = "Live";

	[Token(Token = "0x40023E7")]
	public const string kStage = "Stage";

	[Token(Token = "0x40023E8")]
	public const string kQA = "QA";

	[Token(Token = "0x40023E9")]
	public const string kUAT = "UAT";

	[Token(Token = "0x40023EA")]
	public const string kDev = "Dev";

	[Token(Token = "0x40023EB")]
	[FieldOffset(Offset = "0x10")]
	private string _serverURL;

	[Token(Token = "0x40023EC")]
	[FieldOffset(Offset = "0x18")]
	private string _clientDataUrl;

	[Token(Token = "0x40023ED")]
	[FieldOffset(Offset = "0x20")]
	private string _cookie;

	[Token(Token = "0x40023EE")]
	[FieldOffset(Offset = "0x28")]
	private string _apiKey;

	[Token(Token = "0x40023EF")]
	[FieldOffset(Offset = "0x30")]
	private string _loginUserId;

	[Token(Token = "0x40023F0")]
	[FieldOffset(Offset = "0x38")]
	private Player _activePlayer;

	[Token(Token = "0x40023F1")]
	[FieldOffset(Offset = "0x40")]
	private string _urlEncodedNextPage;

	[Token(Token = "0x40023F2")]
	[FieldOffset(Offset = "0x0")]
	private static MirrorsCache _instance;

	[Token(Token = "0x1700031E")]
	public static MirrorsCache Instance
	{
		[Token(Token = "0x60023E7")]
		[Address(RVA = "0x18B7C5C", Offset = "0x18B7C5C", VA = "0x18B7C5C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700031F")]
	public string ServerURL
	{
		[Token(Token = "0x60023E8")]
		[Address(RVA = "0x18B8010", Offset = "0x18B8010", VA = "0x18B8010")]
		get
		{
			return null;
		}
		[Token(Token = "0x60023E9")]
		[Address(RVA = "0x18B8018", Offset = "0x18B8018", VA = "0x18B8018")]
		set
		{
		}
	}

	[Token(Token = "0x17000320")]
	public string ClientDataURL
	{
		[Token(Token = "0x60023EA")]
		[Address(RVA = "0x18B8020", Offset = "0x18B8020", VA = "0x18B8020")]
		get
		{
			return null;
		}
		[Token(Token = "0x60023EB")]
		[Address(RVA = "0x18B8028", Offset = "0x18B8028", VA = "0x18B8028")]
		set
		{
		}
	}

	[Token(Token = "0x17000321")]
	public string Cookie
	{
		[Token(Token = "0x60023EC")]
		[Address(RVA = "0x18B8030", Offset = "0x18B8030", VA = "0x18B8030")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000322")]
	public string ApiKey
	{
		[Token(Token = "0x60023ED")]
		[Address(RVA = "0x18B812C", Offset = "0x18B812C", VA = "0x18B812C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60023EE")]
		[Address(RVA = "0x18B8228", Offset = "0x18B8228", VA = "0x18B8228")]
		set
		{
		}
	}

	[Token(Token = "0x17000323")]
	public string LoginUserId
	{
		[Token(Token = "0x60023EF")]
		[Address(RVA = "0x18B8230", Offset = "0x18B8230", VA = "0x18B8230")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000324")]
	public Player ActivePlayer
	{
		[Token(Token = "0x60023F0")]
		[Address(RVA = "0x18B832C", Offset = "0x18B832C", VA = "0x18B832C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000325")]
	public string UrlEncodedNextPage
	{
		[Token(Token = "0x60023F1")]
		[Address(RVA = "0x18B8334", Offset = "0x18B8334", VA = "0x18B8334")]
		get
		{
			return null;
		}
		[Token(Token = "0x60023F2")]
		[Address(RVA = "0x18B833C", Offset = "0x18B833C", VA = "0x18B833C")]
		set
		{
		}
	}

	[Token(Token = "0x17000326")]
	public string ActivePlayerId
	{
		[Token(Token = "0x60023F3")]
		[Address(RVA = "0x18B7D1C", Offset = "0x18B7D1C", VA = "0x18B7D1C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000327")]
	public bool IsServerURLValid
	{
		[Token(Token = "0x60023F4")]
		[Address(RVA = "0x18B83D0", Offset = "0x18B83D0", VA = "0x18B83D0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000328")]
	public bool IsCookieValid
	{
		[Token(Token = "0x60023F5")]
		[Address(RVA = "0x18B80B0", Offset = "0x18B80B0", VA = "0x18B80B0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000329")]
	public bool IsApiKeyValid
	{
		[Token(Token = "0x60023F6")]
		[Address(RVA = "0x18B81AC", Offset = "0x18B81AC", VA = "0x18B81AC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700032A")]
	public bool IsLoginUserIdValid
	{
		[Token(Token = "0x60023F7")]
		[Address(RVA = "0x18B82B0", Offset = "0x18B82B0", VA = "0x18B82B0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700032B")]
	public bool IsActivePlayerValid
	{
		[Token(Token = "0x60023F8")]
		[Address(RVA = "0x18B8344", Offset = "0x18B8344", VA = "0x18B8344")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60023E6")]
	[Address(RVA = "0x18B7DA8", Offset = "0x18B7DA8", VA = "0x18B7DA8")]
	public MirrorsCache()
	{
	}

	[Token(Token = "0x60023F9")]
	[Address(RVA = "0x18B844C", Offset = "0x18B844C", VA = "0x18B844C")]
	public string GetCurrentEnvName()
	{
		return null;
	}

	[Token(Token = "0x60023FA")]
	[Address(RVA = "0x18B84D8", Offset = "0x18B84D8", VA = "0x18B84D8")]
	public RuntimeTargetPlatform GetRuntimeTargetPlatform()
	{
		return default;
	}

	[Token(Token = "0x60023FB")]
	[Address(RVA = "0x18B7E70", Offset = "0x18B7E70", VA = "0x18B7E70")]
	public void InitServerURL()
	{
	}

	[Token(Token = "0x60023FC")]
	[Address(RVA = "0x18B7F40", Offset = "0x18B7F40", VA = "0x18B7F40")]
	public void InitClientDataURL()
	{
	}

	[Token(Token = "0x60023FD")]
	[Address(RVA = "0x18B84E0", Offset = "0x18B84E0", VA = "0x18B84E0")]
	public void SetServerURL(string url)
	{
	}

	[Token(Token = "0x60023FE")]
	[Address(RVA = "0x18B8568", Offset = "0x18B8568", VA = "0x18B8568")]
	public RequestErrorCode SetApiKeyFromBody(Dictionary<string, object> body)
	{
		return default;
	}

	[Token(Token = "0x60023FF")]
	[Address(RVA = "0x18B8628", Offset = "0x18B8628", VA = "0x18B8628")]
	public RequestErrorCode SetCookieFromHeader(Dictionary<string, string> responseHeader, bool skipUpdatePlayerPrefCookies = false)
	{
		return default;
	}

	[Token(Token = "0x6002400")]
	[Address(RVA = "0x18B86F8", Offset = "0x18B86F8", VA = "0x18B86F8")]
	public void SetCookie(string cookie, bool skipPP = false)
	{
	}

	[Token(Token = "0x6002401")]
	[Address(RVA = "0x18B87E0", Offset = "0x18B87E0", VA = "0x18B87E0")]
	public void ResetCookie()
	{
	}

	[Token(Token = "0x6002402")]
	[Address(RVA = "0x18B8868", Offset = "0x18B8868", VA = "0x18B8868")]
	public void ResetApiKey()
	{
	}

	[Token(Token = "0x6002403")]
	[Address(RVA = "0x18B88D8", Offset = "0x18B88D8", VA = "0x18B88D8")]
	public void SetLoginUserId(string userId)
	{
	}

	[Token(Token = "0x6002404")]
	[Address(RVA = "0x18B8940", Offset = "0x18B8940", VA = "0x18B8940")]
	public void ResetLoginUserId()
	{
	}

	[Token(Token = "0x6002405")]
	[Address(RVA = "0x18B89C8", Offset = "0x18B89C8", VA = "0x18B89C8")]
	public void SetActivePlayer(Player player)
	{
	}

	[Token(Token = "0x6002406")]
	[Address(RVA = "0x18B89D0", Offset = "0x18B89D0", VA = "0x18B89D0")]
	public void ResetActivePlayer()
	{
	}

	[Token(Token = "0x6002407")]
	[Address(RVA = "0x18B89D8", Offset = "0x18B89D8", VA = "0x18B89D8")]
	public void Reset()
	{
	}
}
