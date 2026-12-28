using Il2CppDummyDll;

[Token(Token = "0x2000635")]
public class ServerLogin : BaseLogin
{
	[Token(Token = "0x40023E2")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845A08", Offset = "0x845A08")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845A08", Offset = "0x845A08")]
	private PlayerLogin.OnLoginCompletedHandler m__onCompleted;

	[Token(Token = "0x1700031C")]
	[field: Token(Token = "0x40023E0")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845990", Offset = "0x845990")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845990", Offset = "0x845990")]
	public string Username
	{
		[Token(Token = "0x60023B6")]
		[Address(RVA = "0x97CBB8", Offset = "0x97CBB8", VA = "0x97CBB8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845A44", Offset = "0x845A44")]
		get
		{
			return null;
		}
		[Token(Token = "0x60023B7")]
		[Address(RVA = "0x97CBC0", Offset = "0x97CBC0", VA = "0x97CBC0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845A54", Offset = "0x845A54")]
		set
		{
		}
	}

	[Token(Token = "0x1700031D")]
	[field: Token(Token = "0x40023E1")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8459CC", Offset = "0x8459CC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8459CC", Offset = "0x8459CC")]
	public string Password
	{
		[Token(Token = "0x60023B8")]
		[Address(RVA = "0x97CBC8", Offset = "0x97CBC8", VA = "0x97CBC8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845A64", Offset = "0x845A64")]
		get
		{
			return null;
		}
		[Token(Token = "0x60023B9")]
		[Address(RVA = "0x97CBD0", Offset = "0x97CBD0", VA = "0x97CBD0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845A74", Offset = "0x845A74")]
		set
		{
		}
	}

	[Token(Token = "0x140000E5")]
	private event PlayerLogin.OnLoginCompletedHandler _onCompleted
	{
		[Token(Token = "0x60023BA")]
		[Address(RVA = "0x97CBD8", Offset = "0x97CBD8", VA = "0x97CBD8")]
		add
		{
		}
		[Token(Token = "0x60023BB")]
		[Address(RVA = "0x97CCC0", Offset = "0x97CCC0", VA = "0x97CCC0")]
		remove
		{
		}
	}

	[Token(Token = "0x60023B5")]
	[Address(RVA = "0x97CBB0", Offset = "0x97CBB0", VA = "0x97CBB0")]
	public ServerLogin()
	{
	}

	[Token(Token = "0x60023BC")]
	[Address(RVA = "0x97CDA8", Offset = "0x97CDA8", VA = "0x97CDA8", Slot = "4")]
	public override void Login(PlayerLogin.OnLoginCompletedHandler onLoginCompleted, bool relogin)
	{
	}

	[Token(Token = "0x60023BD")]
	[Address(RVA = "0x97CF44", Offset = "0x97CF44", VA = "0x97CF44", Slot = "7")]
	public override void SaveToCache()
	{
	}

	[Token(Token = "0x60023BE")]
	[Address(RVA = "0x97D014", Offset = "0x97D014", VA = "0x97D014", Slot = "6")]
	public override void LoadFromCache()
	{
	}

	[Token(Token = "0x60023BF")]
	[Address(RVA = "0x97D094", Offset = "0x97D094", VA = "0x97D094", Slot = "5")]
	public override BaseLogout CreateLogout()
	{
		return null;
	}

	[Token(Token = "0x60023C0")]
	[Address(RVA = "0x97D0F8", Offset = "0x97D0F8", VA = "0x97D0F8")]
	private void OnServerLoginCompleted(RequestResult result, PlayerLoginRequest request)
	{
	}
}
