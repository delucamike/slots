using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200023B")]
public class JackpotCollectionBonus : BonusGame, MinigameAnimSchedulerListener
{
	[Token(Token = "0x2000B5D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8283F4", Offset = "0x8283F4")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400384C")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x400384D")]
		[FieldOffset(Offset = "0x18")]
		internal JackpotCollectionBonus _0024this;

		[Token(Token = "0x400384E")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400384F")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003850")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A13")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D44")]
			[Address(RVA = "0x906908", Offset = "0x906908", VA = "0x906908", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A14")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D45")]
			[Address(RVA = "0x906910", Offset = "0x906910", VA = "0x906910", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D42")]
		[Address(RVA = "0x905FB0", Offset = "0x905FB0", VA = "0x905FB0")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D43")]
		[Address(RVA = "0x906820", Offset = "0x906820", VA = "0x906820", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D46")]
		[Address(RVA = "0x906918", Offset = "0x906918", VA = "0x906918", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D47")]
		[Address(RVA = "0x90692C", Offset = "0x90692C", VA = "0x90692C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B5E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828454", Offset = "0x828454")]
	private sealed class _003CCollectJackpotGem_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003851")]
		[FieldOffset(Offset = "0x10")]
		internal long _003CjackpotWin_003E__0;

		[Token(Token = "0x4003852")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CcurrentWin_003E__0;

		[Token(Token = "0x4003853")]
		[FieldOffset(Offset = "0x20")]
		internal SlotUpgradeHandler _003CupgradeHandler_003E__0;

		[Token(Token = "0x4003854")]
		[FieldOffset(Offset = "0x28")]
		internal JackpotCollectionBonus _0024this;

		[Token(Token = "0x4003855")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003856")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003857")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000A15")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D4A")]
			[Address(RVA = "0x906798", Offset = "0x906798", VA = "0x906798", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A16")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D4B")]
			[Address(RVA = "0x9067A0", Offset = "0x9067A0", VA = "0x9067A0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D48")]
		[Address(RVA = "0x906024", Offset = "0x906024", VA = "0x906024")]
		[DebuggerHidden]
		public _003CCollectJackpotGem_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004D49")]
		[Address(RVA = "0x9060C8", Offset = "0x9060C8", VA = "0x9060C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D4C")]
		[Address(RVA = "0x9067A8", Offset = "0x9067A8", VA = "0x9067A8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D4D")]
		[Address(RVA = "0x9067BC", Offset = "0x9067BC", VA = "0x9067BC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B5F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8284B4", Offset = "0x8284B4")]
	private sealed class _003CRollUpJackpot_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003858")]
		[FieldOffset(Offset = "0x10")]
		internal long jackpotWin;

		[Token(Token = "0x4003859")]
		[FieldOffset(Offset = "0x18")]
		internal JackpotCollectionBonus _0024this;

		[Token(Token = "0x400385A")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400385B")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400385C")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A17")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D50")]
			[Address(RVA = "0x906AC8", Offset = "0x906AC8", VA = "0x906AC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A18")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D51")]
			[Address(RVA = "0x906AD0", Offset = "0x906AD0", VA = "0x906AD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D4E")]
		[Address(RVA = "0x9060B8", Offset = "0x9060B8", VA = "0x9060B8")]
		[DebuggerHidden]
		public _003CRollUpJackpot_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004D4F")]
		[Address(RVA = "0x906990", Offset = "0x906990", VA = "0x906990", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D52")]
		[Address(RVA = "0x906AD8", Offset = "0x906AD8", VA = "0x906AD8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D53")]
		[Address(RVA = "0x906AEC", Offset = "0x906AEC", VA = "0x906AEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000CAD")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private GRWTSpinStatusSerializer _serializer;

	[Token(Token = "0x4000CAE")]
	[FieldOffset(Offset = "0x98")]
	private MinigameAnimScheduler _animScheduler;

	[Token(Token = "0x4000CAF")]
	[FieldOffset(Offset = "0xA0")]
	private bool _autoPlay;

	[Token(Token = "0x4000CB0")]
	[FieldOffset(Offset = "0xA8")]
	private SpinController _callerSpinController;

	[Token(Token = "0x4000CB1")]
	[FieldOffset(Offset = "0xB0")]
	private bool _hasAddedCallback;

	[Token(Token = "0x4000CB2")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private string _gemAnimEventRoot;

	[Token(Token = "0x4000CB3")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private string _jackpotAnimEvent;

	[Token(Token = "0x4000CB4")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private float _jackpotRollUpTime;

	[Token(Token = "0x4000CB5")]
	[FieldOffset(Offset = "0xCC")]
	[SerializeField]
	private float _jackpotRollUpStartDelay;

	[Token(Token = "0x6000E22")]
	[Address(RVA = "0x905E04", Offset = "0x905E04", VA = "0x905E04")]
	public JackpotCollectionBonus()
	{
	}

	[Token(Token = "0x6000E23")]
	[Address(RVA = "0x905E74", Offset = "0x905E74", VA = "0x905E74")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E24")]
	[Address(RVA = "0x905F24", Offset = "0x905F24", VA = "0x905F24", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E25")]
	[Address(RVA = "0x905FB8", Offset = "0x905FB8", VA = "0x905FB8")]
	[DebuggerHidden]
	public IEnumerator CollectJackpotGem()
	{
		return null;
	}

	[Token(Token = "0x6000E26")]
	[Address(RVA = "0x90602C", Offset = "0x90602C", VA = "0x90602C")]
	[DebuggerHidden]
	private IEnumerator RollUpJackpot(long jackpotWin)
	{
		return null;
	}

	[Token(Token = "0x6000E27")]
	[Address(RVA = "0x9060C0", Offset = "0x9060C0", VA = "0x9060C0", Slot = "8")]
	public void ReceiveAnimationScheduler(MinigameAnimScheduler animScheduler)
	{
	}
}
