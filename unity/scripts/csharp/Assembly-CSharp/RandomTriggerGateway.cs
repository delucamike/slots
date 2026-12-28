using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002C0")]
public class RandomTriggerGateway : BonusGame, IPickSelector
{
	[Serializable]
	[Token(Token = "0x20002C1")]
	public class BonusData
	{
		[Token(Token = "0x4001081")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4001082")]
		[FieldOffset(Offset = "0x18")]
		public BonusGame Bonus;

		[Token(Token = "0x6001105")]
		[Address(RVA = "0x99FEA8", Offset = "0x99FEA8", VA = "0x99FEA8")]
		public BonusData()
		{
		}
	}

	[Token(Token = "0x2000BF5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E5DC", Offset = "0x82E5DC")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C06")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003C07")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CpickIndex_003E__1;

		[Token(Token = "0x4003C08")]
		[FieldOffset(Offset = "0x20")]
		internal Trigger _003Ctrigger_003E__2;

		[Token(Token = "0x4003C09")]
		[FieldOffset(Offset = "0x28")]
		internal BonusData[] _0024locvar0;

		[Token(Token = "0x4003C0A")]
		[FieldOffset(Offset = "0x30")]
		internal int _0024locvar1;

		[Token(Token = "0x4003C0B")]
		[FieldOffset(Offset = "0x38")]
		internal BonusData _003Cpossibility_003E__3;

		[Token(Token = "0x4003C0C")]
		[FieldOffset(Offset = "0x40")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003C0D")]
		[FieldOffset(Offset = "0x48")]
		internal RandomTriggerGateway _0024this;

		[Token(Token = "0x4003C0E")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003C0F")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C10")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000AF7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005047")]
			[Address(RVA = "0x99FE20", Offset = "0x99FE20", VA = "0x99FE20", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AF8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005048")]
			[Address(RVA = "0x99FE28", Offset = "0x99FE28", VA = "0x99FE28", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005045")]
		[Address(RVA = "0x99F8A4", Offset = "0x99F8A4", VA = "0x99F8A4")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005046")]
		[Address(RVA = "0x99F8B4", Offset = "0x99F8B4", VA = "0x99F8B4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005049")]
		[Address(RVA = "0x99FE30", Offset = "0x99FE30", VA = "0x99FE30", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600504A")]
		[Address(RVA = "0x99FE44", Offset = "0x99FE44", VA = "0x99FE44", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400107C")]
	[FieldOffset(Offset = "0x90")]
	public string RandomSectionName;

	[Token(Token = "0x400107D")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private BonusData[] Possibilities;

	[Token(Token = "0x400107F")]
	[FieldOffset(Offset = "0xA8")]
	private Pick _pick;

	[Token(Token = "0x4001080")]
	[FieldOffset(Offset = "0xB0")]
	private CurrencyLoggingCategory _lastChosenCategory;

	[Token(Token = "0x170001D3")]
	[field: Token(Token = "0x400107E")]
	[field: FieldOffset(Offset = "0xA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E570", Offset = "0x82E570")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82E570", Offset = "0x82E570")]
	public Func<Pick, bool, IEnumerator> OnSelected
	{
		[Token(Token = "0x60010FE")]
		[Address(RVA = "0x99F7E4", Offset = "0x99F7E4", VA = "0x99F7E4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E5AC", Offset = "0x82E5AC")]
		private get
		{
			return null;
		}
		[Token(Token = "0x60010FF")]
		[Address(RVA = "0x99F7EC", Offset = "0x99F7EC", VA = "0x99F7EC", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E5BC", Offset = "0x82E5BC")]
		set
		{
		}
	}

	[Token(Token = "0x60010FD")]
	[Address(RVA = "0x99F7DC", Offset = "0x99F7DC", VA = "0x99F7DC")]
	public RandomTriggerGateway()
	{
	}

	[Token(Token = "0x6001100")]
	[Address(RVA = "0x99F7F4", Offset = "0x99F7F4", VA = "0x99F7F4", Slot = "9")]
	public void SetPick(Pick pick)
	{
	}

	[Token(Token = "0x6001101")]
	[Address(RVA = "0x99F7FC", Offset = "0x99F7FC", VA = "0x99F7FC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001102")]
	[Address(RVA = "0x99F800", Offset = "0x99F800", VA = "0x99F800")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001103")]
	[Address(RVA = "0x99F804", Offset = "0x99F804", VA = "0x99F804", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001104")]
	[Address(RVA = "0x99F8AC", Offset = "0x99F8AC", VA = "0x99F8AC", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
