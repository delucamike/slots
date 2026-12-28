using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x20002CB")]
public class CascadingReel : Reel
{
	[Token(Token = "0x20002CC")]
	public enum ReelState
	{
		[Token(Token = "0x40010AC")]
		Idle,
		[Token(Token = "0x40010AD")]
		WaitingForResult,
		[Token(Token = "0x40010AE")]
		ClearAll,
		[Token(Token = "0x40010AF")]
		ClearWon,
		[Token(Token = "0x40010B0")]
		Refill,
		[Token(Token = "0x40010B1")]
		Slaming
	}

	[Token(Token = "0x40010A6")]
	[FieldOffset(Offset = "0xE8")]
	public CascadingReelParameters Param;

	[Token(Token = "0x40010A8")]
	[FieldOffset(Offset = "0xF4")]
	public bool IsRespin;

	[Token(Token = "0x40010A9")]
	[FieldOffset(Offset = "0xF8")]
	private float _timeProgress;

	[Token(Token = "0x40010AA")]
	[FieldOffset(Offset = "0x100")]
	protected List<CascadingCellController> _cascadingCells;

	[Token(Token = "0x170001D6")]
	[field: Token(Token = "0x40010A7")]
	[field: FieldOffset(Offset = "0xF0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E9D8", Offset = "0x82E9D8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82E9D8", Offset = "0x82E9D8")]
	public ReelState CurrentReelState
	{
		[Token(Token = "0x6001130")]
		[Address(RVA = "0xA61B10", Offset = "0xA61B10", VA = "0xA61B10")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EA14", Offset = "0x82EA14")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001131")]
		[Address(RVA = "0xA61B18", Offset = "0xA61B18", VA = "0xA61B18")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EA24", Offset = "0x82EA24")]
		private set
		{
		}
	}

	[Token(Token = "0x170001D7")]
	public override bool IsIdle
	{
		[Token(Token = "0x6001132")]
		[Address(RVA = "0xA61B20", Offset = "0xA61B20", VA = "0xA61B20", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001D8")]
	public override bool IsStopped
	{
		[Token(Token = "0x6001133")]
		[Address(RVA = "0xA61B30", Offset = "0xA61B30", VA = "0xA61B30", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600112F")]
	[Address(RVA = "0xA61AA0", Offset = "0xA61AA0", VA = "0xA61AA0")]
	public CascadingReel()
	{
	}

	[Token(Token = "0x6001134")]
	[Address(RVA = "0xA61B44", Offset = "0xA61B44", VA = "0xA61B44")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001135")]
	[Address(RVA = "0xA61BD4", Offset = "0xA61BD4", VA = "0xA61BD4", Slot = "8")]
	public override void PreSpin()
	{
	}

	[Token(Token = "0x6001136")]
	[Address(RVA = "0xA61BD8", Offset = "0xA61BD8", VA = "0xA61BD8", Slot = "9")]
	public override void StartSpin()
	{
	}

	[Token(Token = "0x6001137")]
	[Address(RVA = "0xA61C5C", Offset = "0xA61C5C", VA = "0xA61C5C", Slot = "10")]
	public override void StopSpin(List<OutcomeCell> outcomeCellList)
	{
	}

	[Token(Token = "0x6001138")]
	[Address(RVA = "0xA61EC4", Offset = "0xA61EC4", VA = "0xA61EC4", Slot = "11")]
	public override void SlamStop()
	{
	}

	[Token(Token = "0x6001139")]
	[Address(RVA = "0xA61EC8", Offset = "0xA61EC8", VA = "0xA61EC8", Slot = "12")]
	public override void ForceStop()
	{
	}

	[Token(Token = "0x600113A")]
	[Address(RVA = "0xA61ED0", Offset = "0xA61ED0", VA = "0xA61ED0", Slot = "14")]
	public override CellController GetCellControllerByRow(int row)
	{
		return null;
	}

	[Token(Token = "0x600113B")]
	[Address(RVA = "0xA61F3C", Offset = "0xA61F3C", VA = "0xA61F3C", Slot = "6")]
	public override void CreateCells(int numberVisibleCells)
	{
	}

	[Token(Token = "0x600113C")]
	[Address(RVA = "0xA624CC", Offset = "0xA624CC", VA = "0xA624CC", Slot = "7")]
	public override void Refresh()
	{
	}

	[Token(Token = "0x600113D")]
	[Address(RVA = "0xA626CC", Offset = "0xA626CC", VA = "0xA626CC")]
	private int CellSorter(CellController x, CellController y)
	{
		return default;
	}

	[Token(Token = "0x600113E")]
	[Address(RVA = "0xA627A0", Offset = "0xA627A0", VA = "0xA627A0", Slot = "13")]
	public override void PostSpin()
	{
	}

	[Token(Token = "0x600113F")]
	[Address(RVA = "0xA627A4", Offset = "0xA627A4", VA = "0xA627A4")]
	private void Update()
	{
	}

	[Token(Token = "0x6001140")]
	[Address(RVA = "0xA627DC", Offset = "0xA627DC", VA = "0xA627DC")]
	private void ClearAll()
	{
	}

	[Token(Token = "0x6001141")]
	[Address(RVA = "0xA62ADC", Offset = "0xA62ADC", VA = "0xA62ADC")]
	private void ClearWon()
	{
	}

	[Token(Token = "0x6001142")]
	[Address(RVA = "0xA62C1C", Offset = "0xA62C1C", VA = "0xA62C1C")]
	private void Refill()
	{
	}

	[Token(Token = "0x6001143")]
	[Address(RVA = "0xA6319C", Offset = "0xA6319C", VA = "0xA6319C")]
	private void SetCellToPosition(CellController cell, float position)
	{
	}
}
