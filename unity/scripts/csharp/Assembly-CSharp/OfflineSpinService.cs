using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using IGT.Gemini.LogicFramework.BetDataObjects;
using Il2CppDummyDll;

[Token(Token = "0x20001EB")]
public class OfflineSpinService : SpinService
{
	[Token(Token = "0x4000A61")]
	private const long _kDenomination = 1L;

	[Token(Token = "0x4000A62")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private ProgressiveLevels _progressiveLevels;

	[Token(Token = "0x6000AD6")]
	[Address(RVA = "0x185B688", Offset = "0x185B688", VA = "0x185B688")]
	public OfflineSpinService()
	{
	}

	[Token(Token = "0x6000AD7")]
	[Address(RVA = "0x185B6F0", Offset = "0x185B6F0", VA = "0x185B6F0", Slot = "4")]
	public override void GenerateVirtualStops(SlotPaytableSection paytableSection, Action<List<int>> onComplete)
	{
	}

	[Token(Token = "0x6000AD8")]
	[Address(RVA = "0x185B794", Offset = "0x185B794", VA = "0x185B794", Slot = "5")]
	public override void GenerateSpinOutcome(SlotPaytableSection paytableSection, List<int> virtualStops, Action<CellPopulationOutcome> onComplete)
	{
	}

	[Token(Token = "0x6000AD9")]
	[Address(RVA = "0x185B858", Offset = "0x185B858", VA = "0x185B858", Slot = "6")]
	public override void EvaluateSpinOutcome(SlotPaytableSection paytableSection, CellPopulationOutcome cellPopulationOutcome, SlotBetData betData, Action<EvaluationResult> onComplete)
	{
	}

	[Token(Token = "0x6000ADA")]
	[Address(RVA = "0x185B910", Offset = "0x185B910", VA = "0x185B910", Slot = "7")]
	public override Pick GetPick(PickPaytableSection section, out int pickIndex, [Optional] List<uint> alreadyPicked)
	{
		return null;
	}

	[Token(Token = "0x6000ADB")]
	[Address(RVA = "0x185B9E0", Offset = "0x185B9E0", VA = "0x185B9E0", Slot = "8")]
	public override Pick GetPick(PickPaytableSection section)
	{
		return null;
	}
}
