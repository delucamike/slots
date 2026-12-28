using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x20002B3")]
public class RandomPlayCountBonus : BonusGame, IPickSelector
{
	[Token(Token = "0x2000BEB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DBDC", Offset = "0x82DBDC")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BBD")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003BBE")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CpickIndex_003E__1;

		[Token(Token = "0x4003BBF")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003BC0")]
		[FieldOffset(Offset = "0x28")]
		internal RandomPlayCountBonus _0024this;

		[Token(Token = "0x4003BC1")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003BC2")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BC3")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000AE5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600500C")]
			[Address(RVA = "0x99F42C", Offset = "0x99F42C", VA = "0x99F42C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AE6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600500D")]
			[Address(RVA = "0x99F434", Offset = "0x99F434", VA = "0x99F434", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600500A")]
		[Address(RVA = "0x99F10C", Offset = "0x99F10C", VA = "0x99F10C")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600500B")]
		[Address(RVA = "0x99F144", Offset = "0x99F144", VA = "0x99F144", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600500E")]
		[Address(RVA = "0x99F43C", Offset = "0x99F43C", VA = "0x99F43C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600500F")]
		[Address(RVA = "0x99F450", Offset = "0x99F450", VA = "0x99F450", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001036")]
	[FieldOffset(Offset = "0x90")]
	public string PickSection;

	[Token(Token = "0x4001037")]
	[FieldOffset(Offset = "0x98")]
	public BonusGame Bonus;

	[Token(Token = "0x4001039")]
	[FieldOffset(Offset = "0xA8")]
	private Pick _pick;

	[Token(Token = "0x170001D0")]
	[field: Token(Token = "0x4001038")]
	[field: FieldOffset(Offset = "0xA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DB70", Offset = "0x82DB70")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82DB70", Offset = "0x82DB70")]
	public Func<Pick, bool, IEnumerator> OnSelected
	{
		[Token(Token = "0x60010CA")]
		[Address(RVA = "0x99F054", Offset = "0x99F054", VA = "0x99F054")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DBAC", Offset = "0x82DBAC")]
		private get
		{
			return null;
		}
		[Token(Token = "0x60010CB")]
		[Address(RVA = "0x99F05C", Offset = "0x99F05C", VA = "0x99F05C", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DBBC", Offset = "0x82DBBC")]
		set
		{
		}
	}

	[Token(Token = "0x60010C9")]
	[Address(RVA = "0x99F04C", Offset = "0x99F04C", VA = "0x99F04C")]
	public RandomPlayCountBonus()
	{
	}

	[Token(Token = "0x60010CC")]
	[Address(RVA = "0x99F064", Offset = "0x99F064", VA = "0x99F064", Slot = "9")]
	public void SetPick(Pick pick)
	{
	}

	[Token(Token = "0x60010CD")]
	[Address(RVA = "0x99F06C", Offset = "0x99F06C", VA = "0x99F06C", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010CE")]
	[Address(RVA = "0x99F114", Offset = "0x99F114", VA = "0x99F114", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
