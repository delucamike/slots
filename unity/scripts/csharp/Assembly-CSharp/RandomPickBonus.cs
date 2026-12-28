using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x20002BE")]
public class RandomPickBonus : BonusGame, IPickSelector
{
	[Token(Token = "0x2000BF4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E500", Offset = "0x82E500")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C00")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003C01")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003C02")]
		[FieldOffset(Offset = "0x20")]
		internal RandomPickBonus _0024this;

		[Token(Token = "0x4003C03")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003C04")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C05")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000AF5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005041")]
			[Address(RVA = "0x99EFC4", Offset = "0x99EFC4", VA = "0x99EFC4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AF6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005042")]
			[Address(RVA = "0x99EFCC", Offset = "0x99EFCC", VA = "0x99EFCC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600503F")]
		[Address(RVA = "0x99EC48", Offset = "0x99EC48", VA = "0x99EC48")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005040")]
		[Address(RVA = "0x99EC80", Offset = "0x99EC80", VA = "0x99EC80", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005043")]
		[Address(RVA = "0x99EFD4", Offset = "0x99EFD4", VA = "0x99EFD4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005044")]
		[Address(RVA = "0x99EFE8", Offset = "0x99EFE8", VA = "0x99EFE8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001078")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "RequireInterfaceAttribute", RVA = "0x82E430", Offset = "0x82E430")]
	public BonusGame BonusGame;

	[Token(Token = "0x4001079")]
	[FieldOffset(Offset = "0x98")]
	public string PickSection;

	[Token(Token = "0x400107B")]
	[FieldOffset(Offset = "0xA8")]
	private Pick _pick;

	[Token(Token = "0x170001D1")]
	[field: Token(Token = "0x400107A")]
	[field: FieldOffset(Offset = "0xA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E494", Offset = "0x82E494")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82E494", Offset = "0x82E494")]
	public Func<Pick, bool, IEnumerator> OnSelected
	{
		[Token(Token = "0x60010F6")]
		[Address(RVA = "0x99EB94", Offset = "0x99EB94", VA = "0x99EB94")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E4D0", Offset = "0x82E4D0")]
		private get
		{
			return null;
		}
		[Token(Token = "0x60010F7")]
		[Address(RVA = "0x99EB9C", Offset = "0x99EB9C", VA = "0x99EB9C", Slot = "8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E4E0", Offset = "0x82E4E0")]
		set
		{
		}
	}

	[Token(Token = "0x60010F5")]
	[Address(RVA = "0x99EB8C", Offset = "0x99EB8C", VA = "0x99EB8C")]
	public RandomPickBonus()
	{
	}

	[Token(Token = "0x60010F8")]
	[Address(RVA = "0x99EBA4", Offset = "0x99EBA4", VA = "0x99EBA4", Slot = "9")]
	public void SetPick(Pick pick)
	{
	}

	[Token(Token = "0x60010F9")]
	[Address(RVA = "0x99EBAC", Offset = "0x99EBAC", VA = "0x99EBAC", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010FA")]
	[Address(RVA = "0x99EC50", Offset = "0x99EC50", VA = "0x99EC50", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
