using Il2CppDummyDll;

namespace Facebook.Unity.Example;

[Token(Token = "0x2000839")]
internal class AppRequests : MenuBase
{
	[Token(Token = "0x4002A01")]
	[FieldOffset(Offset = "0x60")]
	private string requestMessage;

	[Token(Token = "0x4002A02")]
	[FieldOffset(Offset = "0x68")]
	private string requestTo;

	[Token(Token = "0x4002A03")]
	[FieldOffset(Offset = "0x70")]
	private string requestFilter;

	[Token(Token = "0x4002A04")]
	[FieldOffset(Offset = "0x78")]
	private string requestExcludes;

	[Token(Token = "0x4002A05")]
	[FieldOffset(Offset = "0x80")]
	private string requestMax;

	[Token(Token = "0x4002A06")]
	[FieldOffset(Offset = "0x88")]
	private string requestData;

	[Token(Token = "0x4002A07")]
	[FieldOffset(Offset = "0x90")]
	private string requestTitle;

	[Token(Token = "0x4002A08")]
	[FieldOffset(Offset = "0x98")]
	private string requestObjectID;

	[Token(Token = "0x4002A09")]
	[FieldOffset(Offset = "0xA0")]
	private int selectedAction;

	[Token(Token = "0x4002A0A")]
	[FieldOffset(Offset = "0xA8")]
	private string[] actionTypeStrings;

	[Token(Token = "0x60030AA")]
	[Address(RVA = "0x9FCE84", Offset = "0x9FCE84", VA = "0x9FCE84")]
	public AppRequests()
	{
	}

	[Token(Token = "0x60030AB")]
	[Address(RVA = "0x9FD1C4", Offset = "0x9FD1C4", VA = "0x9FD1C4", Slot = "5")]
	protected override void GetGui()
	{
	}

	[Token(Token = "0x60030AC")]
	[Address(RVA = "0x9FE28C", Offset = "0x9FE28C", VA = "0x9FE28C")]
	private OGActionType? GetSelectedOGActionType()
	{
		return null;
	}
}
