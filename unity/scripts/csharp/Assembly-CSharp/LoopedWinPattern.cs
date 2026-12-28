using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000349")]
public class LoopedWinPattern : ChainLinker
{
	[Token(Token = "0x2000CB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834CF8", Offset = "0x834CF8")]
	private sealed class _003CExecuteChainLinker_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F41")]
		[FieldOffset(Offset = "0x10")]
		internal LoopedWinPattern _0024this;

		[Token(Token = "0x4003F42")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003F43")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F44")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000BD5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005390")]
			[Address(RVA = "0x1937438", Offset = "0x1937438", VA = "0x1937438", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BD6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005391")]
			[Address(RVA = "0x1937440", Offset = "0x1937440", VA = "0x1937440", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600538E")]
		[Address(RVA = "0x1937080", Offset = "0x1937080", VA = "0x1937080")]
		[DebuggerHidden]
		public _003CExecuteChainLinker_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600538F")]
		[Address(RVA = "0x1937124", Offset = "0x1937124", VA = "0x1937124", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005392")]
		[Address(RVA = "0x1937448", Offset = "0x1937448", VA = "0x1937448", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005393")]
		[Address(RVA = "0x193745C", Offset = "0x193745C", VA = "0x193745C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40013F8")]
	[FieldOffset(Offset = "0x39")]
	[SerializeField]
	private bool _skipInAutospin;

	[Token(Token = "0x40013F9")]
	[FieldOffset(Offset = "0x40")]
	private SpinController _spinController;

	[Token(Token = "0x40013FA")]
	[FieldOffset(Offset = "0x48")]
	private ReelsWinPattern _reelsWinLines;

	[Token(Token = "0x60014EA")]
	[Address(RVA = "0x1936F48", Offset = "0x1936F48", VA = "0x1936F48")]
	public LoopedWinPattern()
	{
	}

	[Token(Token = "0x60014EB")]
	[Address(RVA = "0x1936F58", Offset = "0x1936F58", VA = "0x1936F58")]
	private void Awake()
	{
	}

	[Token(Token = "0x60014EC")]
	[Address(RVA = "0x1937014", Offset = "0x1937014", VA = "0x1937014", Slot = "4")]
	[DebuggerHidden]
	public override IEnumerator ExecuteChainLinker()
	{
		return null;
	}

	[Token(Token = "0x60014ED")]
	[Address(RVA = "0x1937088", Offset = "0x1937088", VA = "0x1937088", Slot = "5")]
	public override void CancelChainLinker()
	{
	}
}
