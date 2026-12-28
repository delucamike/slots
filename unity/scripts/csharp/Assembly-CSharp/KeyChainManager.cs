using System;
using Il2CppDummyDll;

[Token(Token = "0x2000739")]
public class KeyChainManager
{
	[Token(Token = "0x4002649")]
	[FieldOffset(Offset = "0x0")]
	public static readonly string sEnvironementId;

	[Token(Token = "0x400264A")]
	private const string kKeyChainDataSeparator = "*";

	[Token(Token = "0x400264B")]
	[FieldOffset(Offset = "0x8")]
	public static bool KeyChainWasReset;

	[Token(Token = "0x170003D5")]
	private static string ApplicationKey
	{
		[Token(Token = "0x60028B2")]
		[Address(RVA = "0x90B61C", Offset = "0x90B61C", VA = "0x90B61C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60028B1")]
	[Address(RVA = "0x90B614", Offset = "0x90B614", VA = "0x90B614")]
	public KeyChainManager()
	{
	}

	[Token(Token = "0x60028B3")]
	[Address(RVA = "0x90B664", Offset = "0x90B664", VA = "0x90B664")]
	public static void ClearSocialKeyChainData(KeyChainData data)
	{
	}

	[Token(Token = "0x60028B4")]
	[Address(RVA = "0x90B6EC", Offset = "0x90B6EC", VA = "0x90B6EC")]
	public static void SetKeyChainData(KeyChainData newData, bool writeEmptyStrings = false)
	{
	}

	[Token(Token = "0x60028B5")]
	[Address(RVA = "0x90BCB0", Offset = "0x90BCB0", VA = "0x90BCB0")]
	public static KeyChainData GetKeyChainData()
	{
		return null;
	}

	[Token(Token = "0x60028B6")]
	[Address(RVA = "0x90C050", Offset = "0x90C050", VA = "0x90C050")]
	public static void ClearKeyChainData()
	{
	}

	[Token(Token = "0x60028B7")]
	[Address(RVA = "0x90C0AC", Offset = "0x90C0AC", VA = "0x90C0AC")]
	public static void UpdateAppBindingSettings()
	{
	}

	[Token(Token = "0x60028B8")]
	[Address(RVA = "0x90C150", Offset = "0x90C150", VA = "0x90C150")]
	public static void TryRestoreKeyChain(Action<bool> onComplete)
	{
	}

	[Token(Token = "0x60028B9")]
	[Address(RVA = "0x90BE10", Offset = "0x90BE10", VA = "0x90BE10")]
	private static void ParseKeyChainData(string input, string environnementId, out string guestId, out string guestCookie, out string socialId, out string socialProviderId)
	{
	}
}
