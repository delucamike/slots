using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200027E")]
public class MultiplyWinBonus : BonusGame, IPickSelector
{
	[Token(Token = "0x2000B9C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A8F8", Offset = "0x82A8F8")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039DA")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40039DB")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CpickIndex_003E__1;

		[Token(Token = "0x40039DC")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x40039DD")]
		[FieldOffset(Offset = "0x28")]
		internal MultiplyWinBonus _0024this;

		[Token(Token = "0x40039DE")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40039DF")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40039E0")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000A7D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E9C")]
			[Address(RVA = "0xADE544", Offset = "0xADE544", VA = "0xADE544", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A7E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E9D")]
			[Address(RVA = "0xADE54C", Offset = "0xADE54C", VA = "0xADE54C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E9A")]
		[Address(RVA = "0xADDE18", Offset = "0xADDE18", VA = "0xADDE18")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E9B")]
		[Address(RVA = "0xADE138", Offset = "0xADE138", VA = "0xADE138", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E9E")]
		[Address(RVA = "0xADE554", Offset = "0xADE554", VA = "0xADE554", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E9F")]
		[Address(RVA = "0xADE568", Offset = "0xADE568", VA = "0xADE568", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B9D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A958", Offset = "0x82A958")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039E1")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x40039E2")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CtotalAmount_003E__0;

		[Token(Token = "0x40039E3")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40039E4")]
		[FieldOffset(Offset = "0x28")]
		internal SlotMachine _003CslotMachine_003E__1;

		[Token(Token = "0x40039E5")]
		[FieldOffset(Offset = "0x30")]
		internal MultiplyWinBonus _0024this;

		[Token(Token = "0x40039E6")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40039E7")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40039E8")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000A7F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EA2")]
			[Address(RVA = "0xADE0B0", Offset = "0xADE0B0", VA = "0xADE0B0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A80")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EA3")]
			[Address(RVA = "0xADE0B8", Offset = "0xADE0B8", VA = "0xADE0B8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EA0")]
		[Address(RVA = "0xADDEC0", Offset = "0xADDEC0", VA = "0xADDEC0")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004EA1")]
		[Address(RVA = "0xADDED0", Offset = "0xADDED0", VA = "0xADDED0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EA4")]
		[Address(RVA = "0xADE0C0", Offset = "0xADE0C0", VA = "0xADE0C0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EA5")]
		[Address(RVA = "0xADE0D4", Offset = "0xADE0D4", VA = "0xADE0D4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E2E")]
	[FieldOffset(Offset = "0x90")]
	public CurrencyLoggingCategory LoggingCategory;

	[Token(Token = "0x4000E2F")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private string _pickSection;

	[Token(Token = "0x4000E30")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private float _waitTimeBefore;

	[Token(Token = "0x4000E31")]
	[FieldOffset(Offset = "0xA4")]
	[SerializeField]
	private float _waitTimeAfter;

	[Token(Token = "0x4000E32")]
	[FieldOffset(Offset = "0xA8")]
	private bool _isAutoplay;

	[Token(Token = "0x4000E34")]
	[FieldOffset(Offset = "0xB8")]
	private Pick _pick;

	[Token(Token = "0x170001B2")]
	[field: Token(Token = "0x4000E33")]
	[field: FieldOffset(Offset = "0xB0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A87C", Offset = "0x82A87C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82A87C", Offset = "0x82A87C")]
	public Func<Pick, bool, IEnumerator> OnSelected
	{
		[Token(Token = "0x6000F8B")]
		[Address(RVA = "0xADDD60", Offset = "0xADDD60", VA = "0xADDD60")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A8B8", Offset = "0x82A8B8")]
		private get
		{
			return null;
		}
		[Token(Token = "0x6000F8C")]
		[Address(RVA = "0xADDD68", Offset = "0xADDD68", VA = "0xADDD68", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A8C8", Offset = "0x82A8C8")]
		set
		{
		}
	}

	[Token(Token = "0x6000F8A")]
	[Address(RVA = "0xADDD58", Offset = "0xADDD58", VA = "0xADDD58")]
	public MultiplyWinBonus()
	{
	}

	[Token(Token = "0x6000F8D")]
	[Address(RVA = "0xADDD70", Offset = "0xADDD70", VA = "0xADDD70", Slot = "9")]
	public void SetPick(Pick pick)
	{
	}

	[Token(Token = "0x6000F8E")]
	[Address(RVA = "0xADDD78", Offset = "0xADDD78", VA = "0xADDD78", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F8F")]
	[Address(RVA = "0xADDE20", Offset = "0xADDE20", VA = "0xADDE20", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F90")]
	[Address(RVA = "0xADDEC8", Offset = "0xADDEC8", VA = "0xADDEC8", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
