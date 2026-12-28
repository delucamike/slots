using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005E2")]
public sealed class SimpleRoutine : Routine
{
	[Token(Token = "0x2000DC2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x844F8C", Offset = "0x844F8C")]
	private sealed class _003CExecute_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044E4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Stack<IEnumerator> _003CparentIEnumerators_003E__0;

		[Token(Token = "0x40044E5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _003CcurrentObject_003E__0;

		[Token(Token = "0x40044E6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal IEnumerator routine;

		[Token(Token = "0x40044E7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal IEnumerator _003Cienumerator_003E__1;

		[Token(Token = "0x40044E8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal SimpleRoutine _0024this;

		[Token(Token = "0x40044E9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40044EA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40044EB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000D61")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058FA")]
			[Address(RVA = "0x195F5E4", Offset = "0x195F5E4", VA = "0x195F5E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D62")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058FB")]
			[Address(RVA = "0x195F5EC", Offset = "0x195F5EC", VA = "0x195F5EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058F8")]
		[Address(RVA = "0x195EA7C", Offset = "0x195EA7C", VA = "0x195EA7C")]
		[DebuggerHidden]
		public _003CExecute_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058F9")]
		[Address(RVA = "0x195EF28", Offset = "0x195EF28", VA = "0x195EF28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058FC")]
		[Address(RVA = "0x195F5F4", Offset = "0x195F5F4", VA = "0x195F5F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058FD")]
		[Address(RVA = "0x195F608", Offset = "0x195F608", VA = "0x195F608", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40021F8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static Dictionary<MonoBehaviour, HashSet<SimpleRoutine>> sMonoBehaviourToSimpleRoutines;

	[Token(Token = "0x40021F9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private Coroutine _coroutine;

	[Token(Token = "0x40021FA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private IEnumerator _currentIEnumerator;

	[Token(Token = "0x40021FB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private bool _monoBehaviourInactive;

	[Token(Token = "0x40021FC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private MonoBehaviour _monoBehaviour;

	[Token(Token = "0x40021FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private IEnumerator _ienumerator;

	[Token(Token = "0x60021ED")]
	[Address(RVA = "0x195E248", Offset = "0x195E248", VA = "0x195E248")]
	public SimpleRoutine(MonoBehaviour monoBehaviour, IEnumerator ienumerator, [Optional] string name)
	{
	}

	[Token(Token = "0x60021EE")]
	[Address(RVA = "0x195E288", Offset = "0x195E288", VA = "0x195E288", Slot = "10")]
	public override void Start()
	{
	}

	[Token(Token = "0x60021EF")]
	[Address(RVA = "0x195E7A0", Offset = "0x195E7A0", VA = "0x195E7A0", Slot = "8")]
	public override void Pause(bool pause = true)
	{
	}

	[Token(Token = "0x60021F0")]
	[Address(RVA = "0x195E860", Offset = "0x195E860", VA = "0x195E860", Slot = "9")]
	public override void Cancel()
	{
	}

	[Token(Token = "0x60021F1")]
	[Address(RVA = "0x195E908", Offset = "0x195E908", VA = "0x195E908")]
	private void Update()
	{
	}

	[Token(Token = "0x60021F2")]
	[Address(RVA = "0x195E714", Offset = "0x195E714", VA = "0x195E714")]
	[DebuggerHidden]
	private IEnumerator Execute(IEnumerator routine)
	{
		return null;
	}

	[Token(Token = "0x60021F3")]
	[Address(RVA = "0x195EA84", Offset = "0x195EA84", VA = "0x195EA84")]
	private void StartIEnumerator(IEnumerator ienumerator, int depth)
	{
	}

	[Token(Token = "0x60021F4")]
	[Address(RVA = "0x195EB14", Offset = "0x195EB14", VA = "0x195EB14")]
	private void EndIEnumerator(IEnumerator ienumerator, int depth)
	{
	}

	[Token(Token = "0x60021F5")]
	[Address(RVA = "0x195EB10", Offset = "0x195EB10", VA = "0x195EB10")]
	private void DebugRoutineStart(object current, int depth)
	{
	}

	[Token(Token = "0x60021F6")]
	[Address(RVA = "0x195EB18", Offset = "0x195EB18", VA = "0x195EB18")]
	private void DebugRoutineEnd(object current, int depth)
	{
	}

	[Token(Token = "0x60021F7")]
	[Address(RVA = "0x195EB1C", Offset = "0x195EB1C", VA = "0x195EB1C")]
	private bool TryGetIEnumeratorFromCurrent(object o, out IEnumerator ienumerator)
	{
		return default;
	}

	[Token(Token = "0x60021F8")]
	[Address(RVA = "0x195EC30", Offset = "0x195EC30", VA = "0x195EC30", Slot = "13")]
	protected override void OnFinished()
	{
	}

	[Token(Token = "0x60021F9")]
	[Address(RVA = "0x19516E4", Offset = "0x19516E4", VA = "0x19516E4")]
	public static SimpleRoutine StartRoutine(IEnumerator ienumerator, [Optional] string name)
	{
		return null;
	}

	[Token(Token = "0x60021FA")]
	[Address(RVA = "0x195EE34", Offset = "0x195EE34", VA = "0x195EE34")]
	public static SimpleRoutine CreateRoutine(IEnumerator ienumerator, [Optional] string name)
	{
		return null;
	}

	[Token(Token = "0x60021FB")]
	private static T GetOrCreateValue<U, T>(Dictionary<U, T> dictionnary, U key) where T : new()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}
}
