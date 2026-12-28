using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200030B")]
public class StackedSymbol : Symbol
{
	[Token(Token = "0x2000C31")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830834", Offset = "0x830834")]
	private sealed class _003CWaitForAnimationToFinish_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D20")]
		[FieldOffset(Offset = "0x10")]
		internal StackedSymbol _0024this;

		[Token(Token = "0x4003D21")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003D22")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D23")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B37")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005140")]
			[Address(RVA = "0xAA04D4", Offset = "0xAA04D4", VA = "0xAA04D4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B38")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005141")]
			[Address(RVA = "0xAA04DC", Offset = "0xAA04DC", VA = "0xAA04DC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600513E")]
		[Address(RVA = "0xA9FF90", Offset = "0xA9FF90", VA = "0xA9FF90")]
		[DebuggerHidden]
		public _003CWaitForAnimationToFinish_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600513F")]
		[Address(RVA = "0xAA03D8", Offset = "0xAA03D8", VA = "0xAA03D8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005142")]
		[Address(RVA = "0xAA04E4", Offset = "0xAA04E4", VA = "0xAA04E4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005143")]
		[Address(RVA = "0xAA04F8", Offset = "0xAA04F8", VA = "0xAA04F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011CE")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private string _integerTrigger;

	[Token(Token = "0x40011CF")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _animatorEndState;

	[Token(Token = "0x40011D0")]
	[FieldOffset(Offset = "0x78")]
	private Animator _animator;

	[Token(Token = "0x40011D1")]
	[FieldOffset(Offset = "0x80")]
	private int _hitCount;

	[Token(Token = "0x40011D2")]
	[FieldOffset(Offset = "0x88")]
	public List<Symbol> PartSymbols;

	[Token(Token = "0x60012C1")]
	[Address(RVA = "0xA9F9B4", Offset = "0xA9F9B4", VA = "0xA9F9B4")]
	public StackedSymbol()
	{
	}

	[Token(Token = "0x60012C2")]
	[Address(RVA = "0xA9FA44", Offset = "0xA9FA44", VA = "0xA9FA44", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60012C3")]
	[Address(RVA = "0xA9FAA8", Offset = "0xA9FAA8", VA = "0xA9FAA8", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60012C4")]
	[Address(RVA = "0xA9FB10", Offset = "0xA9FB10", VA = "0xA9FB10")]
	private void OnPartHit(string hitTrigger, int hitLayer)
	{
	}

	[Token(Token = "0x60012C5")]
	[Address(RVA = "0xA9FB4C", Offset = "0xA9FB4C", VA = "0xA9FB4C")]
	private void OnPartReverted()
	{
	}

	[Token(Token = "0x60012C6")]
	[Address(RVA = "0xA9FB68", Offset = "0xA9FB68", VA = "0xA9FB68")]
	public bool TryRemove(CellController cell)
	{
		return default;
	}

	[Token(Token = "0x60012C7")]
	[Address(RVA = "0xA9FE20", Offset = "0xA9FE20", VA = "0xA9FE20")]
	public void SetActive(bool active)
	{
	}

	[Token(Token = "0x60012C8")]
	[Address(RVA = "0xA9FE5C", Offset = "0xA9FE5C", VA = "0xA9FE5C")]
	public void SetIntegerTrigger(int trigger)
	{
	}

	[Token(Token = "0x60012C9")]
	[Address(RVA = "0xA9FF24", Offset = "0xA9FF24", VA = "0xA9FF24")]
	[DebuggerHidden]
	public IEnumerator WaitForAnimationToFinish()
	{
		return null;
	}

	[Token(Token = "0x60012CA")]
	[Address(RVA = "0xA9FF98", Offset = "0xA9FF98", VA = "0xA9FF98")]
	public void StartListenToPartOnHit()
	{
	}

	[Token(Token = "0x60012CB")]
	[Address(RVA = "0xAA0224", Offset = "0xAA0224", VA = "0xAA0224")]
	public void DeactivatePartSymbols()
	{
	}
}
