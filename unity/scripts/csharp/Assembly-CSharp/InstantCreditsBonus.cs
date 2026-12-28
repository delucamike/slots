using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000253")]
public class InstantCreditsBonus : BonusGame, IPickSelector
{
	[Token(Token = "0x2000B72")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829068", Offset = "0x829068")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038C2")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40038C3")]
		[FieldOffset(Offset = "0x18")]
		internal SpinController _003CspinController_003E__0;

		[Token(Token = "0x40038C4")]
		[FieldOffset(Offset = "0x20")]
		internal bool _003CisAutoPlay_003E__0;

		[Token(Token = "0x40038C5")]
		[FieldOffset(Offset = "0x28")]
		internal BigWinController _003CbigWinController_003E__0;

		[Token(Token = "0x40038C6")]
		[FieldOffset(Offset = "0x30")]
		internal PickPaytableSection _003CinstantCreditsPickerSection_003E__0;

		[Token(Token = "0x40038C7")]
		[FieldOffset(Offset = "0x38")]
		internal int _003Cmultiplier_003E__0;

		[Token(Token = "0x40038C8")]
		[FieldOffset(Offset = "0x40")]
		internal InstantCreditsBonus _0024this;

		[Token(Token = "0x40038C9")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x40038CA")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x40038CB")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000A37")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DB8")]
			[Address(RVA = "0x8FE8EC", Offset = "0x8FE8EC", VA = "0x8FE8EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A38")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DB9")]
			[Address(RVA = "0x8FE8F4", Offset = "0x8FE8F4", VA = "0x8FE8F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DB6")]
		[Address(RVA = "0x8FD998", Offset = "0x8FD998", VA = "0x8FD998")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004DB7")]
		[Address(RVA = "0x8FDE9C", Offset = "0x8FDE9C", VA = "0x8FDE9C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DBA")]
		[Address(RVA = "0x8FE8FC", Offset = "0x8FE8FC", VA = "0x8FE8FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DBB")]
		[Address(RVA = "0x8FE910", Offset = "0x8FE910", VA = "0x8FE910", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B73")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8290C8", Offset = "0x8290C8")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038CC")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40038CD")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x40038CE")]
		[FieldOffset(Offset = "0x20")]
		internal InstantCreditsBonus _0024this;

		[Token(Token = "0x40038CF")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40038D0")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40038D1")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A39")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DBE")]
			[Address(RVA = "0x8FDE24", Offset = "0x8FDE24", VA = "0x8FDE24", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A3A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DBF")]
			[Address(RVA = "0x8FDE2C", Offset = "0x8FDE2C", VA = "0x8FDE2C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DBC")]
		[Address(RVA = "0x8FDA3C", Offset = "0x8FDA3C", VA = "0x8FDA3C")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004DBD")]
		[Address(RVA = "0x8FDB6C", Offset = "0x8FDB6C", VA = "0x8FDB6C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DC0")]
		[Address(RVA = "0x8FDE34", Offset = "0x8FDE34", VA = "0x8FDE34", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DC1")]
		[Address(RVA = "0x8FDE38", Offset = "0x8FDE38", VA = "0x8FDE38", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D3B")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x828F60", Offset = "0x828F60")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x828F60", Offset = "0x828F60")]
	[SerializeField]
	private string _instantCreditsSectionName;

	[Token(Token = "0x4000D3C")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private Text _paydayGiveawayCreditsText;

	[Token(Token = "0x4000D3D")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private GameObject _fakePaydayGiveawayCreditsTextGroup;

	[Token(Token = "0x4000D3E")]
	[FieldOffset(Offset = "0xA8")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000D3F")]
	[FieldOffset(Offset = "0xB0")]
	private bool _isBigWinControllerEnabled;

	[Token(Token = "0x4000D40")]
	[FieldOffset(Offset = "0xB1")]
	[SerializeField]
	private bool _useAdjustedBet;

	[Token(Token = "0x4000D41")]
	[FieldOffset(Offset = "0xB8")]
	private long _totalAmount;

	[Token(Token = "0x4000D43")]
	[FieldOffset(Offset = "0xC8")]
	private Pick _pick;

	[Token(Token = "0x1700019E")]
	[field: Token(Token = "0x4000D42")]
	[field: FieldOffset(Offset = "0xC0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828FEC", Offset = "0x828FEC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x828FEC", Offset = "0x828FEC")]
	public Func<Pick, bool, IEnumerator> OnSelected
	{
		[Token(Token = "0x6000E94")]
		[Address(RVA = "0x8FD8F4", Offset = "0x8FD8F4", VA = "0x8FD8F4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829028", Offset = "0x829028")]
		private get
		{
			return null;
		}
		[Token(Token = "0x6000E95")]
		[Address(RVA = "0x8FD8FC", Offset = "0x8FD8FC", VA = "0x8FD8FC", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829038", Offset = "0x829038")]
		set
		{
		}
	}

	[Token(Token = "0x6000E93")]
	[Address(RVA = "0x8FD8E4", Offset = "0x8FD8E4", VA = "0x8FD8E4")]
	public InstantCreditsBonus()
	{
	}

	[Token(Token = "0x6000E96")]
	[Address(RVA = "0x8FD904", Offset = "0x8FD904", VA = "0x8FD904", Slot = "9")]
	public void SetPick(Pick pick)
	{
	}

	[Token(Token = "0x6000E97")]
	[Address(RVA = "0x8FD90C", Offset = "0x8FD90C", VA = "0x8FD90C", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E98")]
	[Address(RVA = "0x8FD9A0", Offset = "0x8FD9A0", VA = "0x8FD9A0", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E99")]
	[Address(RVA = "0x8FDA44", Offset = "0x8FDA44", VA = "0x8FDA44", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}
}
