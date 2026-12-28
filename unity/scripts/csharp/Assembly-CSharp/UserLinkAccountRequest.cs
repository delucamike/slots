using System;
using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x2000621")]
public class UserLinkAccountRequest : BaseRequest<UserLinkAccountRequest>
{
	[Token(Token = "0x40023A4")]
	[FieldOffset(Offset = "0x0")]
	public static Action<RequestErrorCode> OnUserLinkAccountRequestFailed;

	[Token(Token = "0x40023A5")]
	[FieldOffset(Offset = "0x8")]
	public static Action OnUserLinkAccountRequestSucceeded;

	[Token(Token = "0x600233F")]
	[Address(RVA = "0x8ED858", Offset = "0x8ED858", VA = "0x8ED858")]
	public UserLinkAccountRequest()
	{
	}

	[Token(Token = "0x6002340")]
	[Address(RVA = "0x8ED8A8", Offset = "0x8ED8A8", VA = "0x8ED8A8")]
	public void SetupRequest(string providerName, OAuthParam oAuthParam, bool force)
	{
	}

	[Token(Token = "0x6002341")]
	[Address(RVA = "0x8EDA0C", Offset = "0x8EDA0C", VA = "0x8EDA0C", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002342")]
	[Address(RVA = "0x8EDA14", Offset = "0x8EDA14", VA = "0x8EDA14", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002343")]
	[Address(RVA = "0x8EDA94", Offset = "0x8EDA94", VA = "0x8EDA94", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}

	[Token(Token = "0x6002345")]
	[Address(RVA = "0x8EDC18", Offset = "0x8EDC18", VA = "0x8EDC18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84578C", Offset = "0x84578C")]
	private static void _003COnUserLinkAccountRequestFailed_003Em__0(RequestErrorCode _)
	{
	}

	[Token(Token = "0x6002346")]
	[Address(RVA = "0x8EDC1C", Offset = "0x8EDC1C", VA = "0x8EDC1C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84579C", Offset = "0x84579C")]
	private static void _003COnUserLinkAccountRequestSucceeded_003Em__1()
	{
	}
}
