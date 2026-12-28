using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200086F")]
public enum SlotPrizeAmountModificationStrategy
{
	[Token(Token = "0x4002B03")]
	None,
	[Token(Token = "0x4002B04")]
	TimesTotalBet,
	[Token(Token = "0x4002B05")]
	TimesBetOnPattern,
	[Token(Token = "0x4002B06")]
	TimesMultiplierTimesBetOnPattern
}
