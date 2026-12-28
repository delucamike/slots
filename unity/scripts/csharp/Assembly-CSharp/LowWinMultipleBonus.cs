using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x200025D")]
public class LowWinMultipleBonus : BonusGame
{
	[Token(Token = "0x2000B80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8297E4", Offset = "0x8297E4")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003910")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003911")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003912")]
		[FieldOffset(Offset = "0x20")]
		internal BigWinController _003CbigWinController_003E__0;

		[Token(Token = "0x4003913")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CminSplashWin_003E__1;

		[Token(Token = "0x4003914")]
		[FieldOffset(Offset = "0x30")]
		internal LowWinMultipleBonus _0024this;

		[Token(Token = "0x4003915")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003916")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003917")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000A51")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E08")]
			[Address(RVA = "0x1937FD8", Offset = "0x1937FD8", VA = "0x1937FD8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A52")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E09")]
			[Address(RVA = "0x1937FE0", Offset = "0x1937FE0", VA = "0x1937FE0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E06")]
		[Address(RVA = "0x1937CBC", Offset = "0x1937CBC", VA = "0x1937CBC")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E07")]
		[Address(RVA = "0x1937CF4", Offset = "0x1937CF4", VA = "0x1937CF4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E0A")]
		[Address(RVA = "0x1937FE8", Offset = "0x1937FE8", VA = "0x1937FE8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E0B")]
		[Address(RVA = "0x1937FFC", Offset = "0x1937FFC", VA = "0x1937FFC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D74")]
	[FieldOffset(Offset = "0x90")]
	public SchedulerEvent OnLowerThanMin;

	[Token(Token = "0x4000D75")]
	[FieldOffset(Offset = "0x98")]
	public BonusGame BonusGame;

	[Token(Token = "0x6000ED4")]
	[Address(RVA = "0x1937C18", Offset = "0x1937C18", VA = "0x1937C18")]
	public LowWinMultipleBonus()
	{
	}

	[Token(Token = "0x6000ED5")]
	[Address(RVA = "0x1937C20", Offset = "0x1937C20", VA = "0x1937C20", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000ED6")]
	[Address(RVA = "0x1937CC4", Offset = "0x1937CC4", VA = "0x1937CC4", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
