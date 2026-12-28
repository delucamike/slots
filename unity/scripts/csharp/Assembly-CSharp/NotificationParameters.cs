using Il2CppDummyDll;

[Token(Token = "0x20001D1")]
public class NotificationParameters
{
	[Token(Token = "0x40009A1")]
	[FieldOffset(Offset = "0x18")]
	public string Title;

	[Token(Token = "0x40009A2")]
	[FieldOffset(Offset = "0x20")]
	public string Text;

	[Token(Token = "0x40009A3")]
	[FieldOffset(Offset = "0x28")]
	public string Uri;

	[Token(Token = "0x40009A4")]
	[FieldOffset(Offset = "0x30")]
	public long TimeUntilFire;

	[Token(Token = "0x40009A5")]
	[FieldOffset(Offset = "0x38")]
	public int Index;

	[Token(Token = "0x40009A6")]
	[FieldOffset(Offset = "0x40")]
	private string _indexStr;

	[Token(Token = "0x170000F3")]
	[field: Token(Token = "0x40009A0")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822108", Offset = "0x822108")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x822108", Offset = "0x822108")]
	public NotificationTemplate Template
	{
		[Token(Token = "0x6000A2B")]
		[Address(RVA = "0xBCA6E0", Offset = "0xBCA6E0", VA = "0xBCA6E0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822144", Offset = "0x822144")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A2C")]
		[Address(RVA = "0xBCA5B4", Offset = "0xBCA5B4", VA = "0xBCA5B4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822154", Offset = "0x822154")]
		private set
		{
		}
	}

	[Token(Token = "0x6000A2A")]
	[Address(RVA = "0xBCA454", Offset = "0xBCA454", VA = "0xBCA454")]
	public NotificationParameters(NotificationTemplate template, int index = 0)
	{
	}

	[Token(Token = "0x6000A2D")]
	[Address(RVA = "0xBCA5BC", Offset = "0xBCA5BC", VA = "0xBCA5BC")]
	public void SetNotificationTitle()
	{
	}

	[Token(Token = "0x6000A2E")]
	[Address(RVA = "0xBCA6E8", Offset = "0xBCA6E8", VA = "0xBCA6E8")]
	public void SetNotificationText()
	{
	}

	[Token(Token = "0x6000A2F")]
	[Address(RVA = "0xBCA8B0", Offset = "0xBCA8B0", VA = "0xBCA8B0")]
	public void SetNotificationText_FBLoggedIn(string name)
	{
	}
}
