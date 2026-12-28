using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x200039F")]
public class MatchSymbolTracker : SymbolParentTracker
{
	[Token(Token = "0x40015EF")]
	[FieldOffset(Offset = "0x18")]
	private List<Cell> _winningCells;

	[Token(Token = "0x17000261")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x6001722")]
		[Address(RVA = "0x194B0D8", Offset = "0x194B0D8", VA = "0x194B0D8", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001723")]
		[Address(RVA = "0x194B138", Offset = "0x194B138", VA = "0x194B138", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x17000262")]
	protected override bool SaveOnCreate
	{
		[Token(Token = "0x6001724")]
		[Address(RVA = "0x194B19C", Offset = "0x194B19C", VA = "0x194B19C", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001721")]
	[Address(RVA = "0x194B068", Offset = "0x194B068", VA = "0x194B068")]
	public MatchSymbolTracker()
	{
	}

	[Token(Token = "0x6001725")]
	[Address(RVA = "0x194B1A4", Offset = "0x194B1A4", VA = "0x194B1A4", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x6001726")]
	[Address(RVA = "0x194B208", Offset = "0x194B208", VA = "0x194B208", Slot = "14")]
	protected override void OnSpinResult(SpinOutcome spinOutcome)
	{
	}

	[Token(Token = "0x6001727")]
	[Address(RVA = "0x194B714", Offset = "0x194B714", VA = "0x194B714")]
	private string GetCellID(Cell cell, EvaluationResult result)
	{
		return null;
	}

	[Token(Token = "0x6001728")]
	[Address(RVA = "0x194B830", Offset = "0x194B830", VA = "0x194B830", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x6001729")]
	[Address(RVA = "0x194B838", Offset = "0x194B838", VA = "0x194B838", Slot = "10")]
	protected override int GetSpecifierIndex(string specifier)
	{
		return default;
	}
}
