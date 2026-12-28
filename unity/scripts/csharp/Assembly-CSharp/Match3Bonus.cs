using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000293")]
public class Match3Bonus : BonusGame
{
	[Token(Token = "0x2000BB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82BDF8", Offset = "0x82BDF8")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A8F")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A90")]
		[FieldOffset(Offset = "0x18")]
		internal Match3Bonus _0024this;

		[Token(Token = "0x4003A91")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003A92")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A93")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000AA7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F28")]
			[Address(RVA = "0x1947188", Offset = "0x1947188", VA = "0x1947188", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AA8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F29")]
			[Address(RVA = "0x1947190", Offset = "0x1947190", VA = "0x1947190", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F26")]
		[Address(RVA = "0x19460F4", Offset = "0x19460F4", VA = "0x19460F4")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F27")]
		[Address(RVA = "0x1946F6C", Offset = "0x1946F6C", VA = "0x1946F6C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F2A")]
		[Address(RVA = "0x1947198", Offset = "0x1947198", VA = "0x1947198", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F2B")]
		[Address(RVA = "0x194719C", Offset = "0x194719C", VA = "0x194719C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BB9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82BE58", Offset = "0x82BE58")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A94")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A95")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CcreditsWon_003E__0;

		[Token(Token = "0x4003A96")]
		[FieldOffset(Offset = "0x20")]
		internal Match3Bonus _0024this;

		[Token(Token = "0x4003A97")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003A98")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A99")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000AA9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F2E")]
			[Address(RVA = "0x1946EE4", Offset = "0x1946EE4", VA = "0x1946EE4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AAA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F2F")]
			[Address(RVA = "0x1946EEC", Offset = "0x1946EEC", VA = "0x1946EEC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F2C")]
		[Address(RVA = "0x1946188", Offset = "0x1946188", VA = "0x1946188")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F2D")]
		[Address(RVA = "0x1946AC0", Offset = "0x1946AC0", VA = "0x1946AC0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F30")]
		[Address(RVA = "0x1946EF4", Offset = "0x1946EF4", VA = "0x1946EF4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F31")]
		[Address(RVA = "0x1946F08", Offset = "0x1946F08", VA = "0x1946F08", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000ED3")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4000ED4")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private Match3BonusController _bonusController;

	[Token(Token = "0x4000ED5")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private string _mlpPicksSectionName;

	[Token(Token = "0x4000ED6")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private string _picksPayoutSectionName;

	[Token(Token = "0x4000ED7")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private string _skipString;

	[Token(Token = "0x4000ED8")]
	private const int _kRequiredMatchedItems = 3;

	[Token(Token = "0x4000ED9")]
	[FieldOffset(Offset = "0xB8")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000EDA")]
	[FieldOffset(Offset = "0xC0")]
	private SpinController _spinController;

	[Token(Token = "0x4000EDB")]
	[FieldOffset(Offset = "0xC8")]
	private BonusGameParameters _bonusParameters;

	[Token(Token = "0x4000EDC")]
	[FieldOffset(Offset = "0xD0")]
	private int _currentPickCount;

	[Token(Token = "0x4000EDD")]
	[FieldOffset(Offset = "0xD8")]
	private Pick _winningPick;

	[Token(Token = "0x4000EDE")]
	[FieldOffset(Offset = "0xE0")]
	private List<Pick> _gamePicks;

	[Token(Token = "0x4000EDF")]
	[FieldOffset(Offset = "0xE8")]
	private Dictionary<string, Pick> _symbolPicks;

	[Token(Token = "0x4000EE0")]
	[FieldOffset(Offset = "0xF0")]
	private Dictionary<string, int> _symbolIndexes;

	[Token(Token = "0x6001011")]
	[Address(RVA = "0x1945F40", Offset = "0x1945F40", VA = "0x1945F40")]
	public Match3Bonus()
	{
	}

	[Token(Token = "0x6001012")]
	[Address(RVA = "0x1946060", Offset = "0x1946060", VA = "0x1946060")]
	private void Start()
	{
	}

	[Token(Token = "0x6001013")]
	[Address(RVA = "0x1946064", Offset = "0x1946064", VA = "0x1946064")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001014")]
	[Address(RVA = "0x1946068", Offset = "0x1946068", VA = "0x1946068", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001015")]
	[Address(RVA = "0x19460FC", Offset = "0x19460FC", VA = "0x19460FC", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001016")]
	[Address(RVA = "0x1946190", Offset = "0x1946190", VA = "0x1946190", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x6001017")]
	[Address(RVA = "0x1946398", Offset = "0x1946398", VA = "0x1946398")]
	private void InitializeJackpotPrizes()
	{
	}

	[Token(Token = "0x6001018")]
	[Address(RVA = "0x194682C", Offset = "0x194682C", VA = "0x194682C")]
	private void InitializeBonusGame()
	{
	}

	[Token(Token = "0x6001019")]
	[Address(RVA = "0x19466A8", Offset = "0x19466A8", VA = "0x19466A8")]
	private long GetAdjustedPickWinValue(PickWin pickWin)
	{
		return default;
	}
}
