using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002B7")]
public class VIPSeatsMultiStagePicker : MultiStagePicker
{
	[Token(Token = "0x2000BEE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DEA8", Offset = "0x82DEA8")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BD3")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003BD4")]
		[FieldOffset(Offset = "0x18")]
		internal BasePickerStage[] _0024locvar0;

		[Token(Token = "0x4003BD5")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4003BD6")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003BD7")]
		[FieldOffset(Offset = "0x30")]
		internal BasePickerStage[] _0024locvar2;

		[Token(Token = "0x4003BD8")]
		[FieldOffset(Offset = "0x38")]
		internal int _0024locvar3;

		[Token(Token = "0x4003BD9")]
		[FieldOffset(Offset = "0x40")]
		internal VIPSeatsMultiStagePicker _0024this;

		[Token(Token = "0x4003BDA")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003BDB")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BDC")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000AEB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600501F")]
			[Address(RVA = "0x9D5EB8", Offset = "0x9D5EB8", VA = "0x9D5EB8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AEC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005020")]
			[Address(RVA = "0x9D5EC0", Offset = "0x9D5EC0", VA = "0x9D5EC0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600501D")]
		[Address(RVA = "0x9D55B4", Offset = "0x9D55B4", VA = "0x9D55B4")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600501E")]
		[Address(RVA = "0x9D5784", Offset = "0x9D5784", VA = "0x9D5784", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005021")]
		[Address(RVA = "0x9D5EC8", Offset = "0x9D5EC8", VA = "0x9D5EC8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005022")]
		[Address(RVA = "0x9D5EDC", Offset = "0x9D5EDC", VA = "0x9D5EDC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001046")]
	[FieldOffset(Offset = "0xC8")]
	[ReadOnly]
	[SerializeField]
	protected string _totalPicksLocalizationKey;

	[Token(Token = "0x4001047")]
	[FieldOffset(Offset = "0xD0")]
	private int _picksDone;

	[Token(Token = "0x4001048")]
	[FieldOffset(Offset = "0xD4")]
	private int _totalPicks;

	[Token(Token = "0x4001049")]
	[FieldOffset(Offset = "0xD8")]
	private bool _autoplay;

	[Token(Token = "0x60010D9")]
	[Address(RVA = "0x9D54BC", Offset = "0x9D54BC", VA = "0x9D54BC")]
	public VIPSeatsMultiStagePicker()
	{
	}

	[Token(Token = "0x60010DA")]
	[Address(RVA = "0x9D5514", Offset = "0x9D5514", VA = "0x9D5514", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010DB")]
	[Address(RVA = "0x9D55BC", Offset = "0x9D55BC", VA = "0x9D55BC", Slot = "8")]
	protected override void UpdateInformationsVisibility(BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x60010DC")]
	[Address(RVA = "0x9D5608", Offset = "0x9D5608", VA = "0x9D5608")]
	private void OnPickDone()
	{
	}

	[Token(Token = "0x60010DD")]
	[Address(RVA = "0x9D577C", Offset = "0x9D577C", VA = "0x9D577C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DE70", Offset = "0x82DE70")]
	[DebuggerHidden]
	private IEnumerator _003CHandleBonusGame_003E__BaseCallProxy0(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}
}
