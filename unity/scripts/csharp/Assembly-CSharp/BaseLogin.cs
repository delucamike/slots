using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x200062C")]
public class BaseLogin
{
	[Token(Token = "0x1700030A")]
	[field: Token(Token = "0x40023C2")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8457AC", Offset = "0x8457AC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8457AC", Offset = "0x8457AC")]
	public ClientData ClientData
	{
		[Token(Token = "0x600235F")]
		[Address(RVA = "0x1910660", Offset = "0x1910660", VA = "0x1910660")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845824", Offset = "0x845824")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002360")]
		[Address(RVA = "0x1910668", Offset = "0x1910668", VA = "0x1910668")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845834", Offset = "0x845834")]
		set
		{
		}
	}

	[Token(Token = "0x1700030B")]
	[field: Token(Token = "0x40023C3")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8457E8", Offset = "0x8457E8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8457E8", Offset = "0x8457E8")]
	public LoginFeedbackMode FeedbackMode
	{
		[Token(Token = "0x6002361")]
		[Address(RVA = "0x1910670", Offset = "0x1910670", VA = "0x1910670")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845844", Offset = "0x845844")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002362")]
		[Address(RVA = "0x1910678", Offset = "0x1910678", VA = "0x1910678")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845854", Offset = "0x845854")]
		set
		{
		}
	}

	[Token(Token = "0x600235E")]
	[Address(RVA = "0x1910658", Offset = "0x1910658", VA = "0x1910658")]
	public BaseLogin()
	{
	}

	[Token(Token = "0x6002363")]
	[Address(RVA = "0x1910680", Offset = "0x1910680", VA = "0x1910680", Slot = "4")]
	public virtual void Login(PlayerLogin.OnLoginCompletedHandler onLoginCompleted, bool relogin)
	{
	}

	[Token(Token = "0x6002364")]
	[Address(RVA = "0x1910684", Offset = "0x1910684", VA = "0x1910684", Slot = "5")]
	public virtual BaseLogout CreateLogout()
	{
		return null;
	}

	[Token(Token = "0x6002365")]
	[Address(RVA = "0x191068C", Offset = "0x191068C", VA = "0x191068C", Slot = "6")]
	public virtual void LoadFromCache()
	{
	}

	[Token(Token = "0x6002366")]
	[Address(RVA = "0x1910690", Offset = "0x1910690", VA = "0x1910690", Slot = "7")]
	public virtual void SaveToCache()
	{
	}
}
