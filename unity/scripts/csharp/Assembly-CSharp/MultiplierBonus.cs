using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200023D")]
public class MultiplierBonus : BonusGame, MinigameAnimSchedulerListener
{
	[Token(Token = "0x2000B60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828544", Offset = "0x828544")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400385D")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x400385E")]
		[FieldOffset(Offset = "0x18")]
		internal SlotMachine _003CslotMachine_003E__0;

		[Token(Token = "0x400385F")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CcurrentAmount_003E__0;

		[Token(Token = "0x4003860")]
		[FieldOffset(Offset = "0x28")]
		internal MultiplierBonus _0024this;

		[Token(Token = "0x4003861")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003862")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003863")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000A19")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D56")]
			[Address(RVA = "0xADBF64", Offset = "0xADBF64", VA = "0xADBF64", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A1A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D57")]
			[Address(RVA = "0xADBF6C", Offset = "0xADBF6C", VA = "0xADBF6C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D54")]
		[Address(RVA = "0xADBC78", Offset = "0xADBC78", VA = "0xADBC78")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D55")]
		[Address(RVA = "0xADBC88", Offset = "0xADBC88", VA = "0xADBC88", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D58")]
		[Address(RVA = "0xADBF74", Offset = "0xADBF74", VA = "0xADBF74", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D59")]
		[Address(RVA = "0xADBF88", Offset = "0xADBF88", VA = "0xADBF88", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000CB7")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private GRWTSpinStatusSerializer _serializer;

	[Token(Token = "0x4000CB8")]
	[FieldOffset(Offset = "0x98")]
	private MinigameAnimScheduler _scheduler;

	[Token(Token = "0x4000CB9")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private string _multiplierAnimEventRoot;

	[Token(Token = "0x6000E2B")]
	[Address(RVA = "0xADBB94", Offset = "0xADBB94", VA = "0xADBB94")]
	public MultiplierBonus()
	{
	}

	[Token(Token = "0x6000E2C")]
	[Address(RVA = "0xADBBEC", Offset = "0xADBBEC", VA = "0xADBBEC", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E2D")]
	[Address(RVA = "0xADBC80", Offset = "0xADBC80", VA = "0xADBC80", Slot = "8")]
	public void ReceiveAnimationScheduler(MinigameAnimScheduler animScheduler)
	{
	}
}
