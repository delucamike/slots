using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002FA")]
public class SkyboxFreeSpinIntroWaitingHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEnterSectionHandler, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x2000C1B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FB68", Offset = "0x82FB68")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CA5")]
		[FieldOffset(Offset = "0x10")]
		internal Reel[] _0024locvar0;

		[Token(Token = "0x4003CA6")]
		[FieldOffset(Offset = "0x18")]
		internal int _0024locvar1;

		[Token(Token = "0x4003CA7")]
		[FieldOffset(Offset = "0x20")]
		internal SkyboxFreeSpinIntroWaitingHandler _0024this;

		[Token(Token = "0x4003CA8")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003CA9")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CAA")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000B1B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050DC")]
			[Address(RVA = "0x1884814", Offset = "0x1884814", VA = "0x1884814", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B1C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050DD")]
			[Address(RVA = "0x188481C", Offset = "0x188481C", VA = "0x188481C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050DA")]
		[Address(RVA = "0x1884434", Offset = "0x1884434", VA = "0x1884434")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60050DB")]
		[Address(RVA = "0x18844B8", Offset = "0x18844B8", VA = "0x18844B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050DE")]
		[Address(RVA = "0x1884824", Offset = "0x1884824", VA = "0x1884824", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050DF")]
		[Address(RVA = "0x1884838", Offset = "0x1884838", VA = "0x1884838", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C1C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FBC8", Offset = "0x82FBC8")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CAB")]
		[FieldOffset(Offset = "0x10")]
		internal SkyboxFreeSpinIntroWaitingHandler _0024this;

		[Token(Token = "0x4003CAC")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003CAD")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CAE")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B1D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050E2")]
			[Address(RVA = "0x1884A78", Offset = "0x1884A78", VA = "0x1884A78", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B1E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050E3")]
			[Address(RVA = "0x1884A80", Offset = "0x1884A80", VA = "0x1884A80", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050E0")]
		[Address(RVA = "0x18844A8", Offset = "0x18844A8", VA = "0x18844A8")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60050E1")]
		[Address(RVA = "0x188489C", Offset = "0x188489C", VA = "0x188489C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050E4")]
		[Address(RVA = "0x1884A88", Offset = "0x1884A88", VA = "0x1884A88", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050E5")]
		[Address(RVA = "0x1884A8C", Offset = "0x1884A8C", VA = "0x1884A8C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001189")]
	[FieldOffset(Offset = "0x18")]
	public float AnimationDuration;

	[Token(Token = "0x400118A")]
	[FieldOffset(Offset = "0x1C")]
	public float SpeedMultiplier;

	[Token(Token = "0x400118B")]
	[FieldOffset(Offset = "0x20")]
	public bool OnlyActivateonEnteringSection;

	[Token(Token = "0x400118C")]
	[FieldOffset(Offset = "0x28")]
	public Action OnAnimationFinished;

	[Token(Token = "0x400118D")]
	[FieldOffset(Offset = "0x30")]
	private float[] _reelsMultipliers;

	[Token(Token = "0x400118E")]
	[FieldOffset(Offset = "0x38")]
	private SpinController _spinController;

	[Token(Token = "0x400118F")]
	[FieldOffset(Offset = "0x40")]
	private Reel[] _reels;

	[Token(Token = "0x4001190")]
	[FieldOffset(Offset = "0x48")]
	private bool _hasAlreadyPlayed;

	[Token(Token = "0x6001258")]
	[Address(RVA = "0x1884284", Offset = "0x1884284", VA = "0x1884284")]
	public SkyboxFreeSpinIntroWaitingHandler()
	{
	}

	[Token(Token = "0x6001259")]
	[Address(RVA = "0x18842A0", Offset = "0x18842A0", VA = "0x18842A0")]
	private void Awake()
	{
	}

	[Token(Token = "0x600125A")]
	[Address(RVA = "0x18842F8", Offset = "0x18842F8", VA = "0x18842F8", Slot = "6")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x600125B")]
	[Address(RVA = "0x18843C8", Offset = "0x18843C8", VA = "0x18843C8", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600125C")]
	[Address(RVA = "0x188443C", Offset = "0x188443C", VA = "0x188443C", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x600125D")]
	[Address(RVA = "0x18844B0", Offset = "0x18844B0", VA = "0x18844B0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
