using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005DB")]
public sealed class IterativeRoutine : Routine
{
	[Token(Token = "0x2000DC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844A9C", Offset = "0x844A9C")]
	private sealed class _003CExecute_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044D8")]
		[FieldOffset(Offset = "0x10")]
		internal IEnumerator[] ienumerators;

		[Token(Token = "0x40044D9")]
		[FieldOffset(Offset = "0x18")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x40044DA")]
		[FieldOffset(Offset = "0x1C")]
		internal int _003Cicount_003E__1;

		[Token(Token = "0x40044DB")]
		[FieldOffset(Offset = "0x20")]
		internal IterativeRoutine _0024this;

		[Token(Token = "0x40044DC")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40044DD")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40044DE")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D5D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058EE")]
			[Address(RVA = "0x1924688", Offset = "0x1924688", VA = "0x1924688", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D5E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058EF")]
			[Address(RVA = "0x1924690", Offset = "0x1924690", VA = "0x1924690", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058EC")]
		[Address(RVA = "0x1924268", Offset = "0x1924268", VA = "0x1924268")]
		[DebuggerHidden]
		public _003CExecute_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058ED")]
		[Address(RVA = "0x1924584", Offset = "0x1924584", VA = "0x1924584", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058F0")]
		[Address(RVA = "0x1924698", Offset = "0x1924698", VA = "0x1924698", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058F1")]
		[Address(RVA = "0x19246AC", Offset = "0x19246AC", VA = "0x19246AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40021E6")]
	[FieldOffset(Offset = "0x40")]
	private SimpleRoutine _simpleRoutine;

	[Token(Token = "0x40021E7")]
	[FieldOffset(Offset = "0x48")]
	private MonoBehaviour _monoBehaviour;

	[Token(Token = "0x40021E8")]
	[FieldOffset(Offset = "0x50")]
	private IEnumerator[] _ienumerators;

	[Token(Token = "0x60021AA")]
	[Address(RVA = "0x19240D8", Offset = "0x19240D8", VA = "0x19240D8")]
	public IterativeRoutine(MonoBehaviour monoBehaviour, params IEnumerator[] ienumerators)
	{
	}

	[Token(Token = "0x60021AB")]
	[Address(RVA = "0x1924114", Offset = "0x1924114", VA = "0x1924114")]
	public IterativeRoutine(MonoBehaviour monoBehaviour, string name, params IEnumerator[] ienumerators)
	{
	}

	[Token(Token = "0x60021AC")]
	[Address(RVA = "0x1924154", Offset = "0x1924154", VA = "0x1924154", Slot = "10")]
	public override void Start()
	{
	}

	[Token(Token = "0x60021AD")]
	[Address(RVA = "0x19241DC", Offset = "0x19241DC", VA = "0x19241DC")]
	[DebuggerHidden]
	private IEnumerator Execute(IEnumerator[] ienumerators)
	{
		return null;
	}

	[Token(Token = "0x60021AE")]
	[Address(RVA = "0x1924270", Offset = "0x1924270", VA = "0x1924270", Slot = "8")]
	public override void Pause(bool pause = true)
	{
	}

	[Token(Token = "0x60021AF")]
	[Address(RVA = "0x19242D4", Offset = "0x19242D4", VA = "0x19242D4", Slot = "9")]
	public override void Cancel()
	{
	}

	[Token(Token = "0x60021B0")]
	[Address(RVA = "0x192433C", Offset = "0x192433C", VA = "0x192433C")]
	public static IterativeRoutine StartRoutine(params IEnumerator[] ienumerators)
	{
		return null;
	}

	[Token(Token = "0x60021B1")]
	[Address(RVA = "0x19243D8", Offset = "0x19243D8", VA = "0x19243D8")]
	public static IterativeRoutine StartRoutine(string name, params IEnumerator[] ienumerators)
	{
		return null;
	}

	[Token(Token = "0x60021B2")]
	[Address(RVA = "0x1924478", Offset = "0x1924478", VA = "0x1924478")]
	public static IterativeRoutine CreateRoutine(params IEnumerator[] ienumerators)
	{
		return null;
	}

	[Token(Token = "0x60021B3")]
	[Address(RVA = "0x19244FC", Offset = "0x19244FC", VA = "0x19244FC")]
	public static IterativeRoutine CreateRoutine(string name, params IEnumerator[] ienumerators)
	{
		return null;
	}
}
