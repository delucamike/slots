using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x2000251")]
public class HoldNSpinLauncherBonus : BonusGame
{
	[Token(Token = "0x2000B71")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828E9C", Offset = "0x828E9C")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038BC")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40038BD")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x40038BE")]
		[FieldOffset(Offset = "0x20")]
		internal HoldNSpinLauncherBonus _0024this;

		[Token(Token = "0x40038BF")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40038C0")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40038C1")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A35")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DB2")]
			[Address(RVA = "0x9C301C", Offset = "0x9C301C", VA = "0x9C301C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A36")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DB3")]
			[Address(RVA = "0x9C3024", Offset = "0x9C3024", VA = "0x9C3024", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DB0")]
		[Address(RVA = "0x9C2E64", Offset = "0x9C2E64", VA = "0x9C2E64")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004DB1")]
		[Address(RVA = "0x9C2E6C", Offset = "0x9C2E6C", VA = "0x9C2E6C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DB4")]
		[Address(RVA = "0x9C302C", Offset = "0x9C302C", VA = "0x9C302C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DB5")]
		[Address(RVA = "0x9C3040", Offset = "0x9C3040", VA = "0x9C3040", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D31")]
	[FieldOffset(Offset = "0x90")]
	public HoldNSpinBonus HoldNSpin;

	[Token(Token = "0x4000D32")]
	[FieldOffset(Offset = "0x98")]
	public string StartAnimName;

	[Token(Token = "0x4000D33")]
	[FieldOffset(Offset = "0xA0")]
	public string EndAnimName;

	[Token(Token = "0x4000D34")]
	[FieldOffset(Offset = "0xA8")]
	public string GrandPrizeAnimName;

	[Token(Token = "0x4000D35")]
	[FieldOffset(Offset = "0xB0")]
	public StickySymbolHandler StickyHandler;

	[Token(Token = "0x4000D36")]
	[FieldOffset(Offset = "0xB8")]
	public CurrencyLoggingCategory LogCategory;

	[Token(Token = "0x6000E8A")]
	[Address(RVA = "0x9C2DB8", Offset = "0x9C2DB8", VA = "0x9C2DB8")]
	public HoldNSpinLauncherBonus()
	{
	}

	[Token(Token = "0x6000E8B")]
	[Address(RVA = "0x9C2DC8", Offset = "0x9C2DC8", VA = "0x9C2DC8", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}
}
