using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20002CD")]
public class ClassicReel : Reel
{
	[Token(Token = "0x20002CE")]
	public enum ReelState
	{
		[Token(Token = "0x40010C7")]
		Idle,
		[Token(Token = "0x40010C8")]
		CrankUp,
		[Token(Token = "0x40010C9")]
		Spinning,
		[Token(Token = "0x40010CA")]
		Resolving,
		[Token(Token = "0x40010CB")]
		Bouncing,
		[Token(Token = "0x40010CC")]
		Slaming,
		[Token(Token = "0x40010CD")]
		Nudging
	}

	[Token(Token = "0x40010B3")]
	[FieldOffset(Offset = "0xF0")]
	public UnityEventInt OnNudgeStart;

	[Token(Token = "0x40010B4")]
	[FieldOffset(Offset = "0xF8")]
	public UnityEvent OnNudgeEnd;

	[Token(Token = "0x40010B5")]
	[FieldOffset(Offset = "0x100")]
	public bool SkipOnStop;

	[Token(Token = "0x40010B6")]
	[FieldOffset(Offset = "0x101")]
	public bool ReplaceSymbolsOnSlam;

	[Token(Token = "0x40010B7")]
	[FieldOffset(Offset = "0x104")]
	public float SpeedMultiplier;

	[Token(Token = "0x40010B8")]
	[FieldOffset(Offset = "0x108")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82EA70", Offset = "0x82EA70")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82EA70", Offset = "0x82EA70")]
	public int NumberCellsBefore;

	[Token(Token = "0x40010B9")]
	[FieldOffset(Offset = "0x10C")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82EAD0", Offset = "0x82EAD0")]
	public int NumberCellsAfter;

	[Token(Token = "0x40010BA")]
	[FieldOffset(Offset = "0x110")]
	public ClassicReelParameters Param;

	[Token(Token = "0x40010BB")]
	[FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EB08", Offset = "0x82EB08")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82EB08", Offset = "0x82EB08")]
	private Action<ClassicReel> m_OnSkipRequest;

	[Token(Token = "0x40010BC")]
	[FieldOffset(Offset = "0x120")]
	private int _spinCellIndex;

	[Token(Token = "0x40010BF")]
	[FieldOffset(Offset = "0x12C")]
	[SerializeField]
	[ReadOnly]
	private int _nudge;

	[Token(Token = "0x40010C0")]
	[FieldOffset(Offset = "0x130")]
	private float _spinTimer;

	[Token(Token = "0x40010C1")]
	[FieldOffset(Offset = "0x134")]
	private bool _waitingForSkip;

	[Token(Token = "0x40010C2")]
	[FieldOffset(Offset = "0x138")]
	private float _speed;

	[Token(Token = "0x40010C3")]
	[FieldOffset(Offset = "0x13C")]
	private float _movedDistanceAccumulator;

	[Token(Token = "0x40010C4")]
	[FieldOffset(Offset = "0x140")]
	private AnimationCurve _spinCurve;

	[Token(Token = "0x40010C5")]
	[FieldOffset(Offset = "0x148")]
	private int _minimumResolveMove;

	[Token(Token = "0x170001D9")]
	[field: Token(Token = "0x40010B2")]
	[field: FieldOffset(Offset = "0xE8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EA34", Offset = "0x82EA34")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82EA34", Offset = "0x82EA34")]
	public ReelState CurrentReelState
	{
		[Token(Token = "0x6001145")]
		[Address(RVA = "0xA6DEA4", Offset = "0xA6DEA4", VA = "0xA6DEA4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EBF4", Offset = "0x82EBF4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001146")]
		[Address(RVA = "0xA6DEAC", Offset = "0xA6DEAC", VA = "0xA6DEAC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EC04", Offset = "0x82EC04")]
		private set
		{
		}
	}

	[Token(Token = "0x170001DA")]
	[field: Token(Token = "0x40010BD")]
	[field: FieldOffset(Offset = "0x124")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EB44", Offset = "0x82EB44")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82EB44", Offset = "0x82EB44")]
	public int SkipFromIndex
	{
		[Token(Token = "0x6001149")]
		[Address(RVA = "0xA6E08C", Offset = "0xA6E08C", VA = "0xA6E08C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EC14", Offset = "0x82EC14")]
		get
		{
			return default;
		}
		[Token(Token = "0x600114A")]
		[Address(RVA = "0xA6E094", Offset = "0xA6E094", VA = "0xA6E094")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EC24", Offset = "0x82EC24")]
		set
		{
		}
	}

	[Token(Token = "0x170001DB")]
	[field: Token(Token = "0x40010BE")]
	[field: FieldOffset(Offset = "0x128")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EB80", Offset = "0x82EB80")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82EB80", Offset = "0x82EB80")]
	public int SkipToIndex
	{
		[Token(Token = "0x600114B")]
		[Address(RVA = "0xA6E09C", Offset = "0xA6E09C", VA = "0xA6E09C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EC34", Offset = "0x82EC34")]
		get
		{
			return default;
		}
		[Token(Token = "0x600114C")]
		[Address(RVA = "0xA6E0A4", Offset = "0xA6E0A4", VA = "0xA6E0A4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EC44", Offset = "0x82EC44")]
		set
		{
		}
	}

	[Token(Token = "0x170001DC")]
	public int Nudge
	{
		[Token(Token = "0x600114D")]
		[Address(RVA = "0xA6E0AC", Offset = "0xA6E0AC", VA = "0xA6E0AC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600114E")]
		[Address(RVA = "0xA6E0B4", Offset = "0xA6E0B4", VA = "0xA6E0B4")]
		set
		{
		}
	}

	[Token(Token = "0x170001DD")]
	public override bool IsIdle
	{
		[Token(Token = "0x600114F")]
		[Address(RVA = "0xA6E0BC", Offset = "0xA6E0BC", VA = "0xA6E0BC", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001DE")]
	public override bool IsStopped
	{
		[Token(Token = "0x6001150")]
		[Address(RVA = "0xA6E0CC", Offset = "0xA6E0CC", VA = "0xA6E0CC", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1400008E")]
	public event Action<ClassicReel> OnSkipRequest
	{
		[Token(Token = "0x6001147")]
		[Address(RVA = "0xA6DEB4", Offset = "0xA6DEB4", VA = "0xA6DEB4")]
		add
		{
		}
		[Token(Token = "0x6001148")]
		[Address(RVA = "0xA6DFA0", Offset = "0xA6DFA0", VA = "0xA6DFA0")]
		remove
		{
		}
	}

	[Token(Token = "0x6001144")]
	[Address(RVA = "0xA6DE80", Offset = "0xA6DE80", VA = "0xA6DE80")]
	public ClassicReel()
	{
	}

	[Token(Token = "0x6001151")]
	[Address(RVA = "0xA6E0F4", Offset = "0xA6E0F4", VA = "0xA6E0F4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001152")]
	[Address(RVA = "0xA6E170", Offset = "0xA6E170", VA = "0xA6E170", Slot = "6")]
	public override void CreateCells(int numberVisibleCells)
	{
	}

	[Token(Token = "0x6001153")]
	[Address(RVA = "0xA6E6B8", Offset = "0xA6E6B8", VA = "0xA6E6B8", Slot = "7")]
	public override void Refresh()
	{
	}

	[Token(Token = "0x6001154")]
	[Address(RVA = "0xA6E84C", Offset = "0xA6E84C", VA = "0xA6E84C", Slot = "9")]
	public override void StartSpin()
	{
	}

	[Token(Token = "0x6001155")]
	[Address(RVA = "0xA6E934", Offset = "0xA6E934", VA = "0xA6E934", Slot = "10")]
	public override void StopSpin(List<OutcomeCell> outcomeCellList)
	{
	}

	[Token(Token = "0x6001156")]
	[Address(RVA = "0xA6EDF4", Offset = "0xA6EDF4", VA = "0xA6EDF4", Slot = "11")]
	public override void SlamStop()
	{
	}

	[Token(Token = "0x6001157")]
	[Address(RVA = "0xA6EF18", Offset = "0xA6EF18", VA = "0xA6EF18", Slot = "12")]
	public override void ForceStop()
	{
	}

	[Token(Token = "0x6001158")]
	[Address(RVA = "0xA6EBBC", Offset = "0xA6EBBC", VA = "0xA6EBBC")]
	private void Skip()
	{
	}

	[Token(Token = "0x6001159")]
	[Address(RVA = "0xA6EF20", Offset = "0xA6EF20", VA = "0xA6EF20")]
	private void Update()
	{
	}

	[Token(Token = "0x600115A")]
	[Address(RVA = "0xA6EFF0", Offset = "0xA6EFF0", VA = "0xA6EFF0")]
	private void Idle()
	{
	}

	[Token(Token = "0x600115B")]
	[Address(RVA = "0xA703F0", Offset = "0xA703F0", VA = "0xA703F0", Slot = "8")]
	public override void PreSpin()
	{
	}

	[Token(Token = "0x600115C")]
	[Address(RVA = "0xA6F030", Offset = "0xA6F030", VA = "0xA6F030")]
	protected void CrankUp()
	{
	}

	[Token(Token = "0x600115D")]
	[Address(RVA = "0xA6F190", Offset = "0xA6F190", VA = "0xA6F190")]
	protected void Spin()
	{
	}

	[Token(Token = "0x600115E")]
	[Address(RVA = "0xA6F218", Offset = "0xA6F218", VA = "0xA6F218")]
	protected void ResolveSpin()
	{
	}

	[Token(Token = "0x600115F")]
	[Address(RVA = "0xA6F5A0", Offset = "0xA6F5A0", VA = "0xA6F5A0")]
	protected void NudgingSpin()
	{
	}

	[Token(Token = "0x6001160")]
	[Address(RVA = "0xA6F3E4", Offset = "0xA6F3E4", VA = "0xA6F3E4")]
	protected void Bounce()
	{
	}

	[Token(Token = "0x6001161")]
	[Address(RVA = "0xA6F7F4", Offset = "0xA6F7F4", VA = "0xA6F7F4")]
	protected void Slam()
	{
	}

	[Token(Token = "0x6001162")]
	[Address(RVA = "0xA705D4", Offset = "0xA705D4", VA = "0xA705D4", Slot = "13")]
	public override void PostSpin()
	{
	}

	[Token(Token = "0x6001163")]
	[Address(RVA = "0xA6F9B0", Offset = "0xA6F9B0", VA = "0xA6F9B0")]
	private int MoveReel(float move, int forceStopIndex = -1, int maxMoves = -1)
	{
		return default;
	}

	[Token(Token = "0x6001164")]
	[Address(RVA = "0xA70424", Offset = "0xA70424", VA = "0xA70424")]
	private void RepositionCells()
	{
	}

	[Token(Token = "0x6001165")]
	[Address(RVA = "0xA7072C", Offset = "0xA7072C", VA = "0xA7072C", Slot = "14")]
	public override CellController GetCellControllerByRow(int row)
	{
		return null;
	}
}
