using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x20002FE")]
public class SpinOutcome : BaseOutcome
{
	[Token(Token = "0x40011B2")]
	[FieldOffset(Offset = "0x40")]
	public bool SlamStop;

	[Token(Token = "0x40011B3")]
	[FieldOffset(Offset = "0x41")]
	public bool Freebie;

	[Token(Token = "0x40011B4")]
	[FieldOffset(Offset = "0x48")]
	public List<int> VirtualStops;

	[Token(Token = "0x40011B5")]
	[FieldOffset(Offset = "0x50")]
	public CellPopulationOutcome CellPopulationOutcome;

	[Token(Token = "0x40011B6")]
	[FieldOffset(Offset = "0x58")]
	public EvaluationResult EvaluationResult;

	[Token(Token = "0x600128C")]
	[Address(RVA = "0xA97014", Offset = "0xA97014", VA = "0xA97014")]
	public SpinOutcome()
	{
	}

	[Token(Token = "0x600128D")]
	[Address(RVA = "0xA9701C", Offset = "0xA9701C", VA = "0xA9701C", Slot = "5")]
	protected override string OutcomeToString()
	{
		return null;
	}
}
