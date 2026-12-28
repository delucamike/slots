using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using MirrorsAccount;
using UnityEngine.UI;

[Token(Token = "0x200073F")]
public class MirrorsBaseSocialLogin
{
	[Token(Token = "0x170003E2")]
	[field: Token(Token = "0x400265C")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847A90", Offset = "0x847A90")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847A90", Offset = "0x847A90")]
	public ClientData ClientData
	{
		[Token(Token = "0x60028F3")]
		[Address(RVA = "0x18B7BDC", Offset = "0x18B7BDC", VA = "0x18B7BDC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847ACC", Offset = "0x847ACC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60028F4")]
		[Address(RVA = "0x18B7BE4", Offset = "0x18B7BE4", VA = "0x18B7BE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847ADC", Offset = "0x847ADC")]
		set
		{
		}
	}

	[Token(Token = "0x170003E3")]
	protected string LoggedInMirrorsId
	{
		[Token(Token = "0x60028F5")]
		[Address(RVA = "0x18B7BEC", Offset = "0x18B7BEC", VA = "0x18B7BEC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60028EE")]
	[Address(RVA = "0x18B7BC4", Offset = "0x18B7BC4", VA = "0x18B7BC4")]
	public MirrorsBaseSocialLogin()
	{
	}

	[Token(Token = "0x60028EF")]
	[Address(RVA = "0x18B7BCC", Offset = "0x18B7BCC", VA = "0x18B7BCC", Slot = "4")]
	public virtual void LoginToSocial([Optional] Action<bool, RequestErrorCode> loginCallback)
	{
	}

	[Token(Token = "0x60028F0")]
	[Address(RVA = "0x18B7BD0", Offset = "0x18B7BD0", VA = "0x18B7BD0", Slot = "5")]
	public virtual void LinkToSocial([Optional] Action<bool, RequestErrorCode> linkCallback)
	{
	}

	[Token(Token = "0x60028F1")]
	[Address(RVA = "0x18B7BD4", Offset = "0x18B7BD4", VA = "0x18B7BD4", Slot = "6")]
	public virtual void FetchPlayerName([Optional] Action<string> onFetchPlayerDone, string userId = "me")
	{
	}

	[Token(Token = "0x60028F2")]
	[Address(RVA = "0x18B7BD8", Offset = "0x18B7BD8", VA = "0x18B7BD8", Slot = "7")]
	public virtual void LoadProfilePicture(Image image, string userId = "me")
	{
	}
}
