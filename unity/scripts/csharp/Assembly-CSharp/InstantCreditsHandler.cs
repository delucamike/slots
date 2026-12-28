using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000254")]
public class InstantCreditsHandler : MonoBehaviour, IStartSpinHandler, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x2000255")]
	public class InstantCreditsOutcome : BaseOutcome
	{
		[Token(Token = "0x6000EA0")]
		[Address(RVA = "0x8FF004", Offset = "0x8FF004", VA = "0x8FF004")]
		public InstantCreditsOutcome()
		{
		}
	}

	[Token(Token = "0x2000B74")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8291A4", Offset = "0x8291A4")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038D2")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinOutcome;

		[Token(Token = "0x40038D3")]
		[FieldOffset(Offset = "0x18")]
		internal InstantCreditsHandler _0024this;

		[Token(Token = "0x40038D4")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40038D5")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40038D6")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A3B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DC4")]
			[Address(RVA = "0x8FEF8C", Offset = "0x8FEF8C", VA = "0x8FEF8C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A3C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DC5")]
			[Address(RVA = "0x8FEF94", Offset = "0x8FEF94", VA = "0x8FEF94", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DC2")]
		[Address(RVA = "0x8FEA78", Offset = "0x8FEA78", VA = "0x8FEA78")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004DC3")]
		[Address(RVA = "0x8FEE74", Offset = "0x8FEE74", VA = "0x8FEE74", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DC6")]
		[Address(RVA = "0x8FEF9C", Offset = "0x8FEF9C", VA = "0x8FEF9C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DC7")]
		[Address(RVA = "0x8FEFA0", Offset = "0x8FEFA0", VA = "0x8FEFA0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B75")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829204", Offset = "0x829204")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038D7")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome _003CcurrentSpinOutcome_003E__1;

		[Token(Token = "0x40038D8")]
		[FieldOffset(Offset = "0x18")]
		internal InstantCreditsOutcome _003Coutcome_003E__1;

		[Token(Token = "0x40038D9")]
		[FieldOffset(Offset = "0x20")]
		internal InstantCreditsHandler _0024this;

		[Token(Token = "0x40038DA")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40038DB")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40038DC")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A3D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DCA")]
			[Address(RVA = "0x8FEDEC", Offset = "0x8FEDEC", VA = "0x8FEDEC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A3E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DCB")]
			[Address(RVA = "0x8FEDF4", Offset = "0x8FEDF4", VA = "0x8FEDF4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DC8")]
		[Address(RVA = "0x8FEAEC", Offset = "0x8FEAEC", VA = "0x8FEAEC")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004DC9")]
		[Address(RVA = "0x8FEAFC", Offset = "0x8FEAFC", VA = "0x8FEAFC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DCC")]
		[Address(RVA = "0x8FEDFC", Offset = "0x8FEDFC", VA = "0x8FEDFC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DCD")]
		[Address(RVA = "0x8FEE10", Offset = "0x8FEE10", VA = "0x8FEE10", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D44")]
	[FieldOffset(Offset = "0x18")]
	public Animator CreditsAwardedAnimator;

	[Token(Token = "0x4000D45")]
	[FieldOffset(Offset = "0x20")]
	public string CreditsAwardedTrigger;

	[Token(Token = "0x4000D46")]
	[FieldOffset(Offset = "0x28")]
	public UnityEventLong OnCreditsAwarded;

	[Token(Token = "0x4000D48")]
	[FieldOffset(Offset = "0x38")]
	private SpinController _spinController;

	[Token(Token = "0x4000D49")]
	[FieldOffset(Offset = "0x40")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000D4A")]
	[FieldOffset(Offset = "0x48")]
	private Stack _spinOutcomes;

	[Token(Token = "0x1700019F")]
	[field: Token(Token = "0x4000D47")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829128", Offset = "0x829128")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x829128", Offset = "0x829128")]
	public long CreditAmount
	{
		[Token(Token = "0x6000E9B")]
		[Address(RVA = "0x8FE9DC", Offset = "0x8FE9DC", VA = "0x8FE9DC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829164", Offset = "0x829164")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E9C")]
		[Address(RVA = "0x8FE9E4", Offset = "0x8FE9E4", VA = "0x8FE9E4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829174", Offset = "0x829174")]
		set
		{
		}
	}

	[Token(Token = "0x6000E9A")]
	[Address(RVA = "0x8FE974", Offset = "0x8FE974", VA = "0x8FE974")]
	public InstantCreditsHandler()
	{
	}

	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0x8FE9EC", Offset = "0x8FE9EC", VA = "0x8FE9EC", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000E9E")]
	[Address(RVA = "0x8FEA80", Offset = "0x8FEA80", VA = "0x8FEA80", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x6000E9F")]
	[Address(RVA = "0x8FEAF4", Offset = "0x8FEAF4", VA = "0x8FEAF4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
