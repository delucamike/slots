using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200027B")]
public abstract class MultipleWinHandlerBase : MonoBehaviour, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000B9A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A78C", Offset = "0x82A78C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039CC")]
		[FieldOffset(Offset = "0x10")]
		internal long _003CcurrentBet_003E__0;

		[Token(Token = "0x40039CD")]
		[FieldOffset(Offset = "0x18")]
		internal EvaluationResult evalResult;

		[Token(Token = "0x40039CE")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CresultMultiple_003E__0;

		[Token(Token = "0x40039CF")]
		[FieldOffset(Offset = "0x28")]
		internal Pick _003CdoubleWinTriggerResult_003E__0;

		[Token(Token = "0x40039D0")]
		[FieldOffset(Offset = "0x30")]
		internal MultipleWinHandlerBase _0024this;

		[Token(Token = "0x40039D1")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40039D2")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40039D3")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000A79")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E90")]
			[Address(RVA = "0xADB950", Offset = "0xADB950", VA = "0xADB950", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A7A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E91")]
			[Address(RVA = "0xADB958", Offset = "0xADB958", VA = "0xADB958", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E8E")]
		[Address(RVA = "0xADB5D8", Offset = "0xADB5D8", VA = "0xADB5D8")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E8F")]
		[Address(RVA = "0xADB67C", Offset = "0xADB67C", VA = "0xADB67C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E92")]
		[Address(RVA = "0xADB960", Offset = "0xADB960", VA = "0xADB960", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E93")]
		[Address(RVA = "0xADB974", Offset = "0xADB974", VA = "0xADB974", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B9B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A7EC", Offset = "0x82A7EC")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039D4")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x40039D5")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CtotalWin_003E__0;

		[Token(Token = "0x40039D6")]
		[FieldOffset(Offset = "0x20")]
		internal MultipleWinHandlerBase _0024this;

		[Token(Token = "0x40039D7")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40039D8")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40039D9")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A7B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E96")]
			[Address(RVA = "0xADBB0C", Offset = "0xADBB0C", VA = "0xADBB0C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A7C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E97")]
			[Address(RVA = "0xADBB14", Offset = "0xADBB14", VA = "0xADBB14", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E94")]
		[Address(RVA = "0xADB66C", Offset = "0xADB66C", VA = "0xADB66C")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004E95")]
		[Address(RVA = "0xADB9D8", Offset = "0xADB9D8", VA = "0xADB9D8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E98")]
		[Address(RVA = "0xADBB1C", Offset = "0xADBB1C", VA = "0xADBB1C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E99")]
		[Address(RVA = "0xADBB30", Offset = "0xADBB30", VA = "0xADBB30", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E1C")]
	[FieldOffset(Offset = "0x18")]
	public float MultiplieWinAnimationDurationInSeconds;

	[Token(Token = "0x4000E1D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected string _multiplieWinAnimationOutTrigger;

	[Token(Token = "0x4000E1E")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected string _multiplieWinAnimationEndState;

	[Token(Token = "0x4000E1F")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	protected string _multiplieWinTriggerSectionName;

	[Token(Token = "0x4000E20")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	protected string _validPickName;

	[Token(Token = "0x4000E21")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	protected int _winMultiplierValue;

	[Token(Token = "0x4000E22")]
	[FieldOffset(Offset = "0x44")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82A6D4", Offset = "0x82A6D4")]
	[SerializeField]
	protected int _smallestWinThreshold;

	[Token(Token = "0x4000E23")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82A720", Offset = "0x82A720")]
	[SerializeField]
	protected int _largestWinThreshold;

	[Token(Token = "0x4000E24")]
	[FieldOffset(Offset = "0x50")]
	protected string _multiplierTextLocalizationKey;

	[Token(Token = "0x4000E25")]
	[FieldOffset(Offset = "0x58")]
	protected SpinController _spinController;

	[Token(Token = "0x4000E26")]
	[FieldOffset(Offset = "0x60")]
	protected SlotMachine _slotMachine;

	[Token(Token = "0x4000E27")]
	[FieldOffset(Offset = "0x68")]
	protected bool _isAutoPlay;

	[Token(Token = "0x4000E28")]
	[FieldOffset(Offset = "0x69")]
	protected bool _isMultipleWin;

	[Token(Token = "0x6000F79")]
	[Address(RVA = "0xADB41C", Offset = "0xADB41C", VA = "0xADB41C")]
	protected MultipleWinHandlerBase()
	{
	}

	[Token(Token = "0x6000F7A")]
	[Address(RVA = "0xADB4CC", Offset = "0xADB4CC", VA = "0xADB4CC")]
	protected void Awake()
	{
	}

	[Token(Token = "0x6000F7B")]
	[Address(RVA = "0xADB4D8", Offset = "0xADB4D8", VA = "0xADB4D8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000F7C")]
	[Address(RVA = "0xADB54C", Offset = "0xADB54C", VA = "0xADB54C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x6000F7D")]
	[Address(RVA = "0xADB5E0", Offset = "0xADB5E0", VA = "0xADB5E0", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000F7E")]
	protected abstract void OnAwake();

	[Token(Token = "0x6000F7F")]
	protected abstract IEnumerator DisplayMultipleWinPanel(SpinOutcome spinResult);

	[Token(Token = "0x6000F80")]
	protected abstract int GetLargestWinThrehold();

	[Token(Token = "0x6000F81")]
	protected abstract int GetSmallestWinThrehold();

	[Token(Token = "0x6000F82")]
	[Address(RVA = "0xADB674", Offset = "0xADB674", VA = "0xADB674", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
