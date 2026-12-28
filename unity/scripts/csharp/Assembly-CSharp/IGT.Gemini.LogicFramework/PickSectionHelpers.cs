using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Gemini.LogicFramework;

[Token(Token = "0x20008AE")]
public static class PickSectionHelpers
{
	[Token(Token = "0x60034B1")]
	[Address(RVA = "0x8F902C", Offset = "0x8F902C", VA = "0x8F902C")]
	public static Pick GetPick(PickPaytableSection pickSection, IRandomNumbers rng, out int pickIndex)
	{
		return null;
	}

	[Token(Token = "0x60034B2")]
	[Address(RVA = "0x8F938C", Offset = "0x8F938C", VA = "0x8F938C")]
	public static int GetPickSectionTotalWeight(PickPaytableSection pickSection)
	{
		return default;
	}

	[Token(Token = "0x60034B3")]
	[Address(RVA = "0x8F94BC", Offset = "0x8F94BC", VA = "0x8F94BC")]
	public static int? GetIndexForWeight(PickPaytableSection pickSection, int weight)
	{
		return null;
	}

	[Token(Token = "0x60034B4")]
	[Address(RVA = "0x8F90C0", Offset = "0x8F90C0", VA = "0x8F90C0")]
	public static int GetPickIndex(PickPaytableSection pickSection, IRandomNumbers rng)
	{
		return default;
	}

	[Token(Token = "0x60034B5")]
	[Address(RVA = "0x8F963C", Offset = "0x8F963C", VA = "0x8F963C")]
	public static WinOutcomeItem GetWinOutcomeItemForPick(Pick pick, int appliedWinAmount, string name)
	{
		return null;
	}
}
