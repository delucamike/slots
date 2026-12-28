using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x2000337")]
public class WheelSetterBonus : BonusGame
{
	[Token(Token = "0x2000C89")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833228", Offset = "0x833228")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E6E")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003E6F")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003E70")]
		[FieldOffset(Offset = "0x20")]
		internal WheelSetterBonus _0024this;

		[Token(Token = "0x4003E71")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003E72")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E73")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000B9B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052CC")]
			[Address(RVA = "0x9DFB98", Offset = "0x9DFB98", VA = "0x9DFB98", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B9C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052CD")]
			[Address(RVA = "0x9DFBA0", Offset = "0x9DFBA0", VA = "0x9DFBA0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052CA")]
		[Address(RVA = "0x9DF964", Offset = "0x9DF964", VA = "0x9DF964")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60052CB")]
		[Address(RVA = "0x9DF99C", Offset = "0x9DF99C", VA = "0x9DF99C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052CE")]
		[Address(RVA = "0x9DFBA8", Offset = "0x9DFBA8", VA = "0x9DFBA8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052CF")]
		[Address(RVA = "0x9DFBBC", Offset = "0x9DFBBC", VA = "0x9DFBBC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400132E")]
	[FieldOffset(Offset = "0x90")]
	public string WheelTrigger;

	[Token(Token = "0x400132F")]
	[FieldOffset(Offset = "0x98")]
	public List<WheelController> WheelsToSet;

	[Token(Token = "0x4001330")]
	[FieldOffset(Offset = "0xA0")]
	public BonusGame Bonus;

	[Token(Token = "0x600143A")]
	[Address(RVA = "0x9DF8C0", Offset = "0x9DF8C0", VA = "0x9DF8C0")]
	public WheelSetterBonus()
	{
	}

	[Token(Token = "0x600143B")]
	[Address(RVA = "0x9DF8C8", Offset = "0x9DF8C8", VA = "0x9DF8C8", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600143C")]
	[Address(RVA = "0x9DF96C", Offset = "0x9DF96C", VA = "0x9DF96C", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
