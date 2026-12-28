using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001E1")]
public abstract class AuthService : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x20001E2")]
	protected class TokenPayload
	{
		[Token(Token = "0x4000A48")]
		[FieldOffset(Offset = "0x10")]
		public string iss;

		[Token(Token = "0x4000A49")]
		[FieldOffset(Offset = "0x18")]
		public string aud;

		[Token(Token = "0x4000A4A")]
		[FieldOffset(Offset = "0x20")]
		public string exp;

		[Token(Token = "0x4000A4B")]
		[FieldOffset(Offset = "0x28")]
		public string jti;

		[Token(Token = "0x4000A4C")]
		[FieldOffset(Offset = "0x30")]
		public string iat;

		[Token(Token = "0x4000A4D")]
		[FieldOffset(Offset = "0x38")]
		public string nbf;

		[Token(Token = "0x4000A4E")]
		[FieldOffset(Offset = "0x40")]
		public string sub;

		[Token(Token = "0x4000A4F")]
		[FieldOffset(Offset = "0x48")]
		public string provider;

		[Token(Token = "0x4000A50")]
		[FieldOffset(Offset = "0x50")]
		public string providerId;

		[Token(Token = "0x4000A51")]
		[FieldOffset(Offset = "0x58")]
		public string providerToken;

		[Token(Token = "0x4000A52")]
		[FieldOffset(Offset = "0x60")]
		public string role;

		[Token(Token = "0x4000A53")]
		[FieldOffset(Offset = "0x68")]
		public string userId;

		[Token(Token = "0x4000A54")]
		[FieldOffset(Offset = "0x70")]
		public string platform;

		[Token(Token = "0x4000A55")]
		[FieldOffset(Offset = "0x78")]
		public string device;

		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x18DF560", Offset = "0x18DF560", VA = "0x18DF560")]
		public TokenPayload()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001E3")]
	protected class AuthenticationRequest
	{
		[Token(Token = "0x4000A56")]
		[FieldOffset(Offset = "0x10")]
		public string provider;

		[Token(Token = "0x4000A57")]
		[FieldOffset(Offset = "0x18")]
		public string providerId;

		[Token(Token = "0x4000A58")]
		[FieldOffset(Offset = "0x20")]
		public string providerToken;

		[Token(Token = "0x4000A59")]
		[FieldOffset(Offset = "0x28")]
		public string device;

		[Token(Token = "0x4000A5A")]
		[FieldOffset(Offset = "0x30")]
		public string platform;

		[Token(Token = "0x6000ABC")]
		[Address(RVA = "0x18DEE04", Offset = "0x18DEE04", VA = "0x18DEE04")]
		public AuthenticationRequest()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20001E4")]
	protected class AuthenticationResponse
	{
		[Token(Token = "0x4000A5B")]
		[FieldOffset(Offset = "0x10")]
		public string provider;

		[Token(Token = "0x4000A5C")]
		[FieldOffset(Offset = "0x18")]
		public string access_token;

		[Token(Token = "0x6000ABD")]
		[Address(RVA = "0x18DEE0C", Offset = "0x18DEE0C", VA = "0x18DEE0C")]
		public AuthenticationResponse()
		{
		}
	}

	[Token(Token = "0x20001E5")]
	protected class AuthenticationResult : IAuthenticationResult
	{
		[Token(Token = "0x4000A5D")]
		[FieldOffset(Offset = "0x10")]
		private AuthService authService;

		[Token(Token = "0x6000ABE")]
		[Address(RVA = "0x18DED9C", Offset = "0x18DED9C", VA = "0x18DED9C")]
		public AuthenticationResult(AuthService service)
		{
		}

		[Token(Token = "0x6000ABF")]
		[Address(RVA = "0x18DEE14", Offset = "0x18DEE14", VA = "0x18DEE14", Slot = "7")]
		public AuthService Service()
		{
			return null;
		}

		[Token(Token = "0x6000AC0")]
		[Address(RVA = "0x18DEED4", Offset = "0x18DEED4", VA = "0x18DEED4", Slot = "4")]
		public string UserId()
		{
			return null;
		}

		[Token(Token = "0x6000AC1")]
		[Address(RVA = "0x18DEFAC", Offset = "0x18DEFAC", VA = "0x18DEFAC", Slot = "5")]
		public string ProviderId()
		{
			return null;
		}

		[Token(Token = "0x6000AC2")]
		[Address(RVA = "0x18DF084", Offset = "0x18DF084", VA = "0x18DF084", Slot = "6")]
		public string Token()
		{
			return null;
		}

		[Token(Token = "0x6000AC3")]
		[Address(RVA = "0x18DEDC8", Offset = "0x18DEDC8", VA = "0x18DEDC8")]
		public void Invalidate()
		{
		}
	}

	[Token(Token = "0x20001E6")]
	public delegate void OnAccessTokenValidated(IAuthenticationResult validatedInterface);

	[Token(Token = "0x20001E7")]
	public delegate void OnAuthenticationRequestComplete(IAuthenticationResult validatedAuthServiceInterface);

	[Token(Token = "0x4000A43")]
	[FieldOffset(Offset = "0x18")]
	protected bool authenticated;

	[Token(Token = "0x4000A44")]
	[FieldOffset(Offset = "0x20")]
	protected TokenPayload tokenPayload;

	[Token(Token = "0x4000A45")]
	[FieldOffset(Offset = "0x28")]
	protected string token;

	[Token(Token = "0x4000A46")]
	[FieldOffset(Offset = "0x30")]
	protected AuthenticationRequest lastAuthenticationRequest;

	[Token(Token = "0x4000A47")]
	[FieldOffset(Offset = "0x0")]
	private static AuthService _instance;

	[Token(Token = "0x170000FC")]
	public bool Authenticated
	{
		[Token(Token = "0x6000AB4")]
		[Address(RVA = "0x18DE6CC", Offset = "0x18DE6CC", VA = "0x18DE6CC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000FD")]
	public static AuthService Instance
	{
		[Token(Token = "0x6000AB6")]
		[Address(RVA = "0x18DE728", Offset = "0x18DE728", VA = "0x18DE728")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000AB5")]
		[Address(RVA = "0x18DE6D4", Offset = "0x18DE6D4", VA = "0x18DE6D4")]
		set
		{
		}
	}

	[Token(Token = "0x6000AB3")]
	[Address(RVA = "0x18DE6C4", Offset = "0x18DE6C4", VA = "0x18DE6C4")]
	protected AuthService()
	{
	}

	[Token(Token = "0x6000AB7")]
	[Address(RVA = "0x18DE778", Offset = "0x18DE778", VA = "0x18DE778")]
	public void Unauthenticate()
	{
	}

	[Token(Token = "0x6000AB8")]
	[Address(RVA = "0x18DE784", Offset = "0x18DE784", VA = "0x18DE784")]
	private bool IsTokenExpired(TokenPayload token)
	{
		return default;
	}

	[Token(Token = "0x6000AB9")]
	[Address(RVA = "0x18DE87C", Offset = "0x18DE87C", VA = "0x18DE87C")]
	public void IsSessionValid(OnAccessTokenValidated withValidToken)
	{
	}

	[Token(Token = "0x6000ABA")]
	public abstract void Authenticate(string provider, string providerId, string providerToken, OnAuthenticationRequestComplete onComplete);
}
