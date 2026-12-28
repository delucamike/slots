using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x20002DF")]
public class RetriggerFreeSpinBonus : BonusGame
{
	[Token(Token = "0x2000C07")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F40C", Offset = "0x82F40C")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C7A")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003C7B")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003C7C")]
		[FieldOffset(Offset = "0x20")]
		internal RetriggerFreeSpinBonus _0024this;

		[Token(Token = "0x4003C7D")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003C7E")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C7F")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000B13")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050A4")]
			[Address(RVA = "0xA26880", Offset = "0xA26880", VA = "0xA26880", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B14")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050A5")]
			[Address(RVA = "0xA26888", Offset = "0xA26888", VA = "0xA26888", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050A2")]
		[Address(RVA = "0xA267CC", Offset = "0xA267CC", VA = "0xA267CC")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60050A3")]
		[Address(RVA = "0xA267D4", Offset = "0xA267D4", VA = "0xA267D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050A6")]
		[Address(RVA = "0xA26890", Offset = "0xA26890", VA = "0xA26890", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050A7")]
		[Address(RVA = "0xA268A4", Offset = "0xA268A4", VA = "0xA268A4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001125")]
	[FieldOffset(Offset = "0x90")]
	public FreeSpinBonus RetriggeredBonus;

	[Token(Token = "0x60011E8")]
	[Address(RVA = "0xA26728", Offset = "0xA26728", VA = "0xA26728")]
	public RetriggerFreeSpinBonus()
	{
	}

	[Token(Token = "0x60011E9")]
	[Address(RVA = "0xA26730", Offset = "0xA26730", VA = "0xA26730", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}
}
