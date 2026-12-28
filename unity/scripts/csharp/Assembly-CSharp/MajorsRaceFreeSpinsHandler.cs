using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200025F")]
public class MajorsRaceFreeSpinsHandler : MonoBehaviour, IEnterSectionHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000260")]
	public class MajorsRaceFreeSpinsOutcome : ExtraSpinOutcome
	{
		[Token(Token = "0x6000EE4")]
		[Address(RVA = "0x19414CC", Offset = "0x19414CC", VA = "0x19414CC")]
		public MajorsRaceFreeSpinsOutcome()
		{
		}
	}

	[Token(Token = "0x2000B81")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8298F4", Offset = "0x8298F4")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003918")]
		[FieldOffset(Offset = "0x10")]
		internal uint _003CmajorsCountInOutcome_003E__0;

		[Token(Token = "0x4003919")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x400391A")]
		[FieldOffset(Offset = "0x20")]
		internal CellPopulationOutcome _003Coutcome_003E__0;

		[Token(Token = "0x400391B")]
		[FieldOffset(Offset = "0x28")]
		internal uint _003CnewStepsCount_003E__0;

		[Token(Token = "0x400391C")]
		[FieldOffset(Offset = "0x2C")]
		internal uint _003ColdTotalSteps_003E__1;

		[Token(Token = "0x400391D")]
		[FieldOffset(Offset = "0x30")]
		internal MajorsRaceFreeSpinsHandler _0024this;

		[Token(Token = "0x400391E")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400391F")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003920")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000A53")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E0E")]
			[Address(RVA = "0x1941444", Offset = "0x1941444", VA = "0x1941444", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A54")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E0F")]
			[Address(RVA = "0x194144C", Offset = "0x194144C", VA = "0x194144C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E0C")]
		[Address(RVA = "0x1940968", Offset = "0x1940968", VA = "0x1940968")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E0D")]
		[Address(RVA = "0x1940BC8", Offset = "0x1940BC8", VA = "0x1940BC8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E10")]
		[Address(RVA = "0x1941454", Offset = "0x1941454", VA = "0x1941454", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E11")]
		[Address(RVA = "0x1941468", Offset = "0x1941468", VA = "0x1941468", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D79")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _thresholdPaytableSectionName;

	[Token(Token = "0x4000D7A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _prizePaytableSectionNamePrefix;

	[Token(Token = "0x4000D7B")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private MajorsRaceHandler _majorsRaceHandler;

	[Token(Token = "0x4000D7C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private MajorsRaceFreeSpinsController _uiController;

	[Token(Token = "0x4000D7D")]
	private const string _kCostToCoverPaytableSectionName = "CostToCover";

	[Token(Token = "0x4000D7E")]
	[FieldOffset(Offset = "0x38")]
	private uint _currentStep;

	[Token(Token = "0x4000D7F")]
	[FieldOffset(Offset = "0x3C")]
	private uint _totalSteps;

	[Token(Token = "0x4000D80")]
	[FieldOffset(Offset = "0x40")]
	private uint[] _thresholds;

	[Token(Token = "0x4000D81")]
	[FieldOffset(Offset = "0x48")]
	private int _currentThresholdIndex;

	[Token(Token = "0x4000D82")]
	[FieldOffset(Offset = "0x50")]
	private Reel[] _reels;

	[Token(Token = "0x4000D83")]
	[FieldOffset(Offset = "0x58")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000D84")]
	[FieldOffset(Offset = "0x60")]
	private SpinController _spinController;

	[Token(Token = "0x4000D85")]
	[FieldOffset(Offset = "0x68")]
	private bool _isOverFinalThreshold;

	[Token(Token = "0x6000EDE")]
	[Address(RVA = "0x19405B8", Offset = "0x19405B8", VA = "0x19405B8")]
	public MajorsRaceFreeSpinsHandler()
	{
	}

	[Token(Token = "0x6000EDF")]
	[Address(RVA = "0x1940620", Offset = "0x1940620", VA = "0x1940620")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EE0")]
	[Address(RVA = "0x194080C", Offset = "0x194080C", VA = "0x194080C", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000EE1")]
	[Address(RVA = "0x19408DC", Offset = "0x19408DC", VA = "0x19408DC", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000EE2")]
	[Address(RVA = "0x1940970", Offset = "0x1940970", VA = "0x1940970")]
	private void GiveReward(SpinOutcome spinResult)
	{
	}

	[Token(Token = "0x6000EE3")]
	[Address(RVA = "0x1940BC0", Offset = "0x1940BC0", VA = "0x1940BC0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
