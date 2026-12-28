using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x20002B2")]
public class RandomPaytableSectionBonus : BonusGame, IPickSelector
{
	[Token(Token = "0x2000BEA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DB10", Offset = "0x82DB10")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BB6")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003BB7")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CpickIndex_003E__1;

		[Token(Token = "0x4003BB8")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003BB9")]
		[FieldOffset(Offset = "0x28")]
		internal RandomPaytableSectionBonus _0024this;

		[Token(Token = "0x4003BBA")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003BBB")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BBC")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000AE3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005006")]
			[Address(RVA = "0x99EB04", Offset = "0x99EB04", VA = "0x99EB04", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AE4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005007")]
			[Address(RVA = "0x99EB0C", Offset = "0x99EB0C", VA = "0x99EB0C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005004")]
		[Address(RVA = "0x99E7D8", Offset = "0x99E7D8", VA = "0x99E7D8")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005005")]
		[Address(RVA = "0x99E810", Offset = "0x99E810", VA = "0x99E810", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005008")]
		[Address(RVA = "0x99EB14", Offset = "0x99EB14", VA = "0x99EB14", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005009")]
		[Address(RVA = "0x99EB28", Offset = "0x99EB28", VA = "0x99EB28", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001031")]
	[FieldOffset(Offset = "0x90")]
	public string PickSection;

	[Token(Token = "0x4001032")]
	[FieldOffset(Offset = "0x98")]
	public FreeSpinBonus FreeSpinBonus;

	[Token(Token = "0x4001033")]
	[FieldOffset(Offset = "0xA0")]
	public BonusGame Bonus;

	[Token(Token = "0x4001035")]
	[FieldOffset(Offset = "0xB0")]
	private Pick _pick;

	[Token(Token = "0x170001CF")]
	[field: Token(Token = "0x4001034")]
	[field: FieldOffset(Offset = "0xA8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DAA4", Offset = "0x82DAA4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82DAA4", Offset = "0x82DAA4")]
	public Func<Pick, bool, IEnumerator> OnSelected
	{
		[Token(Token = "0x60010C4")]
		[Address(RVA = "0x99E720", Offset = "0x99E720", VA = "0x99E720")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DAE0", Offset = "0x82DAE0")]
		private get
		{
			return null;
		}
		[Token(Token = "0x60010C5")]
		[Address(RVA = "0x99E728", Offset = "0x99E728", VA = "0x99E728", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DAF0", Offset = "0x82DAF0")]
		set
		{
		}
	}

	[Token(Token = "0x60010C3")]
	[Address(RVA = "0x99E718", Offset = "0x99E718", VA = "0x99E718")]
	public RandomPaytableSectionBonus()
	{
	}

	[Token(Token = "0x60010C6")]
	[Address(RVA = "0x99E730", Offset = "0x99E730", VA = "0x99E730", Slot = "9")]
	public void SetPick(Pick pick)
	{
	}

	[Token(Token = "0x60010C7")]
	[Address(RVA = "0x99E738", Offset = "0x99E738", VA = "0x99E738", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010C8")]
	[Address(RVA = "0x99E7E0", Offset = "0x99E7E0", VA = "0x99E7E0", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
