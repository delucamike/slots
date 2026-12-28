using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using IGT.Gemini.LogicFramework.BetDataObjects;
using IGT.Gemini.LogicFramework.Rng;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001EC")]
public abstract class SpinService : ScriptableObject
{
	[Token(Token = "0x4000A63")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static SpinService _instance;

	[Token(Token = "0x4000A64")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	protected ProtoRng _prng;

	[Token(Token = "0x170000FE")]
	public static SpinService Instance
	{
		[Token(Token = "0x6000ADE")]
		[Address(RVA = "0xA95C00", Offset = "0xA95C00", VA = "0xA95C00")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000ADD")]
		[Address(RVA = "0xA9738C", Offset = "0xA9738C", VA = "0xA9738C")]
		set
		{
		}
	}

	[Token(Token = "0x6000ADC")]
	[Address(RVA = "0xA972C4", Offset = "0xA972C4", VA = "0xA972C4")]
	protected SpinService()
	{
	}

	[Token(Token = "0x6000ADF")]
	[Address(RVA = "0xA973E0", Offset = "0xA973E0", VA = "0xA973E0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000AE0")]
	public abstract void GenerateVirtualStops(SlotPaytableSection paytableSection, Action<List<int>> onComplete);

	[Token(Token = "0x6000AE1")]
	public abstract void GenerateSpinOutcome(SlotPaytableSection paytableSection, List<int> virtualStops, Action<CellPopulationOutcome> onComplete);

	[Token(Token = "0x6000AE2")]
	public abstract void EvaluateSpinOutcome(SlotPaytableSection paytableSection, CellPopulationOutcome cellPopulationOutcome, SlotBetData betData, Action<EvaluationResult> onComplete);

	[Token(Token = "0x6000AE3")]
	public abstract Pick GetPick(PickPaytableSection section, out int pickIndex, [Optional] List<uint> alreadyPicked);

	[Token(Token = "0x6000AE4")]
	public abstract Pick GetPick(PickPaytableSection section);
}
