using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000282")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82ACE8", Offset = "0x82ACE8")]
public class MultiWayController : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000BA3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82ADDC", Offset = "0x82ADDC")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A14")]
		[FieldOffset(Offset = "0x10")]
		internal List<PatternListPattern>.Enumerator _0024locvar0;

		[Token(Token = "0x4003A15")]
		[FieldOffset(Offset = "0x28")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003A16")]
		[FieldOffset(Offset = "0x30")]
		internal MultiWayController _0024this;

		[Token(Token = "0x4003A17")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003A18")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A19")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000A8B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EC6")]
			[Address(RVA = "0xAE3CF0", Offset = "0xAE3CF0", VA = "0xAE3CF0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A8C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EC7")]
			[Address(RVA = "0xAE3CF8", Offset = "0xAE3CF8", VA = "0xAE3CF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EC4")]
		[Address(RVA = "0xAE30A8", Offset = "0xAE30A8", VA = "0xAE30A8")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004EC5")]
		[Address(RVA = "0xAE39F0", Offset = "0xAE39F0", VA = "0xAE39F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EC8")]
		[Address(RVA = "0xAE3D00", Offset = "0xAE3D00", VA = "0xAE3D00", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EC9")]
		[Address(RVA = "0xAE3D14", Offset = "0xAE3D14", VA = "0xAE3D14", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BA4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AE3C", Offset = "0x82AE3C")]
	private sealed class _003CAnimateMultiwayPatterns_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A1A")]
		[FieldOffset(Offset = "0x10")]
		internal WinOutcome winOutcome;

		[Token(Token = "0x4003A1B")]
		[FieldOffset(Offset = "0x18")]
		internal List<WinOutcomeItem>.Enumerator _0024locvar0;

		[Token(Token = "0x4003A1C")]
		[FieldOffset(Offset = "0x30")]
		internal WinOutcomeItem _003CwinItem_003E__1;

		[Token(Token = "0x4003A1D")]
		[FieldOffset(Offset = "0x38")]
		internal PatternListPattern _003CpatternList_003E__2;

		[Token(Token = "0x4003A1E")]
		[FieldOffset(Offset = "0x40")]
		internal List<Cell>.Enumerator _0024locvar1;

		[Token(Token = "0x4003A1F")]
		[FieldOffset(Offset = "0x58")]
		internal List<Cell>.Enumerator _0024locvar2;

		[Token(Token = "0x4003A20")]
		[FieldOffset(Offset = "0x70")]
		internal MultiWayController _0024this;

		[Token(Token = "0x4003A21")]
		[FieldOffset(Offset = "0x78")]
		internal object _0024current;

		[Token(Token = "0x4003A22")]
		[FieldOffset(Offset = "0x80")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A23")]
		[FieldOffset(Offset = "0x84")]
		internal int _0024PC;

		[Token(Token = "0x17000A8D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004ECC")]
			[Address(RVA = "0xAE3904", Offset = "0xAE3904", VA = "0xAE3904", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A8E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004ECD")]
			[Address(RVA = "0xAE390C", Offset = "0xAE390C", VA = "0xAE390C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004ECA")]
		[Address(RVA = "0xAE313C", Offset = "0xAE313C", VA = "0xAE313C")]
		[DebuggerHidden]
		public _003CAnimateMultiwayPatterns_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004ECB")]
		[Address(RVA = "0xAE324C", Offset = "0xAE324C", VA = "0xAE324C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004ECE")]
		[Address(RVA = "0xAE3914", Offset = "0xAE3914", VA = "0xAE3914", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004ECF")]
		[Address(RVA = "0xAE398C", Offset = "0xAE398C", VA = "0xAE398C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E43")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82AD4C", Offset = "0x82AD4C")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82AD4C", Offset = "0x82AD4C")]
	public float DelayBetweenPatterns;

	[Token(Token = "0x4000E44")]
	[FieldOffset(Offset = "0x20")]
	public string HitTrigger;

	[Token(Token = "0x4000E45")]
	[FieldOffset(Offset = "0x28")]
	public ReelMaskController ReelMaskElement;

	[Token(Token = "0x4000E46")]
	[FieldOffset(Offset = "0x30")]
	[SortingLayer]
	public int OverMaskLayer;

	[Token(Token = "0x4000E47")]
	[FieldOffset(Offset = "0x38")]
	protected Hashtable _winPatternHashtable;

	[Token(Token = "0x4000E48")]
	[FieldOffset(Offset = "0x40")]
	private SpinController _spinController;

	[Token(Token = "0x6000FAB")]
	[Address(RVA = "0xAE2F44", Offset = "0xAE2F44", VA = "0xAE2F44")]
	public MultiWayController()
	{
	}

	[Token(Token = "0x6000FAC")]
	[Address(RVA = "0xAE2FA4", Offset = "0xAE2FA4", VA = "0xAE2FA4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000FAD")]
	[Address(RVA = "0xAE301C", Offset = "0xAE301C", VA = "0xAE301C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000FAE")]
	[Address(RVA = "0xAE30B0", Offset = "0xAE30B0", VA = "0xAE30B0")]
	[DebuggerHidden]
	private IEnumerator AnimateMultiwayPatterns(WinOutcome winOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000FAF")]
	[Address(RVA = "0xAE3144", Offset = "0xAE3144", VA = "0xAE3144")]
	private void AnimateCellInMultiWayPattern(uint column, uint row, bool animate)
	{
	}

	[Token(Token = "0x6000FB0")]
	[Address(RVA = "0xAE3244", Offset = "0xAE3244", VA = "0xAE3244", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
