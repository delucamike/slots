using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005DD")]
public sealed class ParallelRoutine : Routine
{
	[Token(Token = "0x2000DC1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844BFC", Offset = "0x844BFC")]
	private sealed class _003CExecute_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044DF")]
		[FieldOffset(Offset = "0x10")]
		internal IEnumerator ienumerator;

		[Token(Token = "0x40044E0")]
		[FieldOffset(Offset = "0x18")]
		internal ParallelRoutine _0024this;

		[Token(Token = "0x40044E1")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40044E2")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40044E3")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D5F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058F4")]
			[Address(RVA = "0x1925FD0", Offset = "0x1925FD0", VA = "0x1925FD0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D60")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058F5")]
			[Address(RVA = "0x1925FD8", Offset = "0x1925FD8", VA = "0x1925FD8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058F2")]
		[Address(RVA = "0x1925AF8", Offset = "0x1925AF8", VA = "0x1925AF8")]
		[DebuggerHidden]
		public _003CExecute_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058F3")]
		[Address(RVA = "0x1925ED4", Offset = "0x1925ED4", VA = "0x1925ED4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058F6")]
		[Address(RVA = "0x1925FE0", Offset = "0x1925FE0", VA = "0x1925FE0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058F7")]
		[Address(RVA = "0x1925FF4", Offset = "0x1925FF4", VA = "0x1925FF4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40021E9")]
	[FieldOffset(Offset = "0x3C")]
	private int _doneCount;

	[Token(Token = "0x40021EA")]
	[FieldOffset(Offset = "0x40")]
	private SimpleRoutine[] _simpleRoutines;

	[Token(Token = "0x40021EB")]
	[FieldOffset(Offset = "0x48")]
	private MonoBehaviour _monoBehaviour;

	[Token(Token = "0x40021EC")]
	[FieldOffset(Offset = "0x50")]
	private IEnumerator[] _ienumerators;

	[Token(Token = "0x60021B8")]
	[Address(RVA = "0x192583C", Offset = "0x192583C", VA = "0x192583C")]
	public ParallelRoutine(MonoBehaviour monoBehaviour, params IEnumerator[] ienumerators)
	{
	}

	[Token(Token = "0x60021B9")]
	[Address(RVA = "0x1925878", Offset = "0x1925878", VA = "0x1925878")]
	public ParallelRoutine(MonoBehaviour monoBehaviour, string name, params IEnumerator[] ienumerators)
	{
	}

	[Token(Token = "0x60021BA")]
	[Address(RVA = "0x19258B8", Offset = "0x19258B8", VA = "0x19258B8", Slot = "10")]
	public override void Start()
	{
	}

	[Token(Token = "0x60021BB")]
	[Address(RVA = "0x1925A6C", Offset = "0x1925A6C", VA = "0x1925A6C")]
	[DebuggerHidden]
	private IEnumerator Execute(IEnumerator ienumerator)
	{
		return null;
	}

	[Token(Token = "0x60021BC")]
	[Address(RVA = "0x1925B00", Offset = "0x1925B00", VA = "0x1925B00", Slot = "8")]
	public override void Pause(bool pause = true)
	{
	}

	[Token(Token = "0x60021BD")]
	[Address(RVA = "0x1925BC0", Offset = "0x1925BC0", VA = "0x1925BC0", Slot = "9")]
	public override void Cancel()
	{
	}

	[Token(Token = "0x60021BE")]
	[Address(RVA = "0x1925C8C", Offset = "0x1925C8C", VA = "0x1925C8C")]
	public static ParallelRoutine StartRoutine(params IEnumerator[] ienumerators)
	{
		return null;
	}

	[Token(Token = "0x60021BF")]
	[Address(RVA = "0x1925D28", Offset = "0x1925D28", VA = "0x1925D28")]
	public static ParallelRoutine StartRoutine(string name, params IEnumerator[] ienumerators)
	{
		return null;
	}

	[Token(Token = "0x60021C0")]
	[Address(RVA = "0x1925DC8", Offset = "0x1925DC8", VA = "0x1925DC8")]
	public static ParallelRoutine CreateRoutine(params IEnumerator[] ienumerators)
	{
		return null;
	}

	[Token(Token = "0x60021C1")]
	[Address(RVA = "0x1925E4C", Offset = "0x1925E4C", VA = "0x1925E4C")]
	public static ParallelRoutine CreateRoutine(string name, params IEnumerator[] ienumerators)
	{
		return null;
	}
}
