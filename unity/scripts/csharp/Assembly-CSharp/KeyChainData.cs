using Il2CppDummyDll;

[Token(Token = "0x200073E")]
public class KeyChainData
{
	[Token(Token = "0x4002658")]
	[FieldOffset(Offset = "0x10")]
	public string GuestId;

	[Token(Token = "0x4002659")]
	[FieldOffset(Offset = "0x18")]
	public string GuestCookie;

	[Token(Token = "0x400265A")]
	[FieldOffset(Offset = "0x20")]
	public string SocialId;

	[Token(Token = "0x400265B")]
	[FieldOffset(Offset = "0x28")]
	public string SocialProviderId;

	[Token(Token = "0x60028E9")]
	[Address(RVA = "0x90B400", Offset = "0x90B400", VA = "0x90B400")]
	public KeyChainData()
	{
	}

	[Token(Token = "0x60028EA")]
	[Address(RVA = "0x90B408", Offset = "0x90B408", VA = "0x90B408")]
	public KeyChainData(string guestId, string guestCookie, string socialId, string socialProviderId)
	{
	}

	[Token(Token = "0x60028EB")]
	[Address(RVA = "0x90B454", Offset = "0x90B454", VA = "0x90B454")]
	public bool HasGuestInformation()
	{
		return default;
	}

	[Token(Token = "0x60028EC")]
	[Address(RVA = "0x90B514", Offset = "0x90B514", VA = "0x90B514")]
	public bool HasSocialInformation()
	{
		return default;
	}

	[Token(Token = "0x60028ED")]
	[Address(RVA = "0x90B5D4", Offset = "0x90B5D4", VA = "0x90B5D4")]
	public bool IsEmpty()
	{
		return default;
	}
}
