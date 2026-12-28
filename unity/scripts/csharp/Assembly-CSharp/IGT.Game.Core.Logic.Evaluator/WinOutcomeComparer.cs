using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x20008A6")]
public class WinOutcomeComparer : IComparer<WinOutcomeItem>
{
	[Token(Token = "0x4002BEA")]
	[FieldOffset(Offset = "0x10")]
	private readonly ProgressiveLevels progressiveLevels;

	[Token(Token = "0x4002BEB")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8551F4", Offset = "0x8551F4")]
	private static Func<uint, uint> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002BEC")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855204", Offset = "0x855204")]
	private static Func<uint, uint> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x6003476")]
	[Address(RVA = "0x8F4C2C", Offset = "0x8F4C2C", VA = "0x8F4C2C")]
	public WinOutcomeComparer(ProgressiveLevels progressiveLevels)
	{
	}

	[Token(Token = "0x6003477")]
	[Address(RVA = "0x8F4C58", Offset = "0x8F4C58", VA = "0x8F4C58", Slot = "4")]
	public int Compare(WinOutcomeItem x, WinOutcomeItem y)
	{
		return default;
	}

	[Token(Token = "0x6003478")]
	[Address(RVA = "0x8F4C88", Offset = "0x8F4C88", VA = "0x8F4C88")]
	public static long CompareWinOutcomeItems(WinOutcomeItem item1, WinOutcomeItem item2, ProgressiveLevels progressiveLevels)
	{
		return default;
	}

	[Token(Token = "0x6003479")]
	[Address(RVA = "0x8F523C", Offset = "0x8F523C", VA = "0x8F523C")]
	public static long CompareWinOutcomeItemAmounts(WinOutcomeItem item1, WinOutcomeItem item2)
	{
		return default;
	}

	[Token(Token = "0x600347A")]
	[Address(RVA = "0x8F4E28", Offset = "0x8F4E28", VA = "0x8F4E28")]
	public static long CompareProgressiveLevels(WinOutcomeItem item1, WinOutcomeItem item2, ProgressiveLevels progressiveLevels)
	{
		return default;
	}

	[Token(Token = "0x600347B")]
	[Address(RVA = "0x8F56CC", Offset = "0x8F56CC", VA = "0x8F56CC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855214", Offset = "0x855214")]
	private static uint _003CCompareProgressiveLevels_003Em__0(uint level)
	{
		return default;
	}

	[Token(Token = "0x600347C")]
	[Address(RVA = "0x8F56D4", Offset = "0x8F56D4", VA = "0x8F56D4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855224", Offset = "0x855224")]
	private static uint _003CCompareProgressiveLevels_003Em__1(uint level)
	{
		return default;
	}
}
