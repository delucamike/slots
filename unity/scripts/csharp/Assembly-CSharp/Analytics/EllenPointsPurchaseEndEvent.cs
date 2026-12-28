using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000583")]
public class EllenPointsPurchaseEndEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FFD")]
	[FieldOffset(Offset = "0x10")]
	public long EllenPointsBalance;

	[Token(Token = "0x4001FFE")]
	[FieldOffset(Offset = "0x18")]
	public long EllenPointsMax;

	[Token(Token = "0x4001FFF")]
	[FieldOffset(Offset = "0x20")]
	public long EllenPointSpent;

	[Token(Token = "0x4002000")]
	[FieldOffset(Offset = "0x28")]
	public string ItemName;

	[Token(Token = "0x4002001")]
	[FieldOffset(Offset = "0x30")]
	public string Location;

	[Token(Token = "0x600208E")]
	[Address(RVA = "0x18CB484", Offset = "0x18CB484", VA = "0x18CB484")]
	public EllenPointsPurchaseEndEvent()
	{
	}
}
