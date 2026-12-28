using System;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x2000859")]
public static class BetProcessor
{
	[Token(Token = "0x4002AB4")]
	public const string BetAll = "ALL";

	[Token(Token = "0x4002AB5")]
	public const string BetMax = "MAX";

	[Token(Token = "0x4002AB6")]
	public const string AnyPattern = "ANY";

	[Token(Token = "0x4002AB7")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F730", Offset = "0x84F730")]
	private static Func<PatternListPattern, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002AB8")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F740", Offset = "0x84F740")]
	private static Func<BetDefinition, string> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002AB9")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F750", Offset = "0x84F750")]
	private static Func<WinAmount, bool> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x60031BB")]
	[Address(RVA = "0xCB0550", Offset = "0xCB0550", VA = "0xCB0550")]
	public static void ProcessBetRequirements(WinOutcome winOutcome, SlotPrizeScale slotPrizeScale, BetDefinitionList betDefinitions, PatternList patternList)
	{
	}

	[Token(Token = "0x60031BC")]
	[Address(RVA = "0xCB0CD0", Offset = "0xCB0CD0", VA = "0xCB0CD0")]
	public static void ValidateBetDefinitions(BetDefinitionList betDefinitions, PatternList patternList)
	{
	}

	[Token(Token = "0x60031BD")]
	[Address(RVA = "0xCB0F88", Offset = "0xCB0F88", VA = "0xCB0F88")]
	public static bool ProcessWinAmounts(BetDefinitionList betDefinitions, WinOutcomeItem win, SlotPrize prizeFromScale, PrizePay scalePay)
	{
		return default;
	}

	[Token(Token = "0x60031BE")]
	[Address(RVA = "0xCB1C80", Offset = "0xCB1C80", VA = "0xCB1C80")]
	public static long GetAmountWithModification(SlotPrize prize, WinAmount winAmount, ulong betOnPattern, ulong totalBet, uint multiplier)
	{
		return default;
	}

	[Token(Token = "0x60031BF")]
	[Address(RVA = "0xCB1538", Offset = "0xCB1538", VA = "0xCB1538")]
	public static bool CheckTotalBet(string requiredTotalBet, BetDefinitionList betDefinitions)
	{
		return default;
	}

	[Token(Token = "0x60031C0")]
	[Address(RVA = "0xCB218C", Offset = "0xCB218C", VA = "0xCB218C")]
	public static bool CheckBet(string requiredBet, BetDefinition betDefinition)
	{
		return default;
	}

	[Token(Token = "0x60031C1")]
	[Address(RVA = "0xCB17E8", Offset = "0xCB17E8", VA = "0xCB17E8")]
	public static bool CheckRequiredPatterns(WinAmount winAmount, BetDefinitionList betDefinitions)
	{
		return default;
	}

	[Token(Token = "0x60031C2")]
	[Address(RVA = "0xCB2464", Offset = "0xCB2464", VA = "0xCB2464")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F760", Offset = "0x84F760")]
	private static string _003CValidateBetDefinitions_003Em__0(PatternListPattern value)
	{
		return null;
	}

	[Token(Token = "0x60031C3")]
	[Address(RVA = "0xCB2494", Offset = "0xCB2494", VA = "0xCB2494")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F770", Offset = "0x84F770")]
	private static string _003CValidateBetDefinitions_003Em__1(BetDefinition value)
	{
		return null;
	}

	[Token(Token = "0x60031C4")]
	[Address(RVA = "0xCB24C4", Offset = "0xCB24C4", VA = "0xCB24C4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F780", Offset = "0x84F780")]
	private static bool _003CProcessWinAmounts_003Em__2(WinAmount winAmount)
	{
		return default;
	}
}
