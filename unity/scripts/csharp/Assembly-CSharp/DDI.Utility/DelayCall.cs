using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

namespace DDI.Utility;

[Token(Token = "0x2000502")]
public class DelayCall : MonoBehaviour
{
	[Token(Token = "0x2000503")]
	public delegate void DelayCallDelegate();

	[Token(Token = "0x2000DAB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8428D4", Offset = "0x8428D4")]
	private sealed class _003CMethodCoroutineWrapper_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004491")]
		[FieldOffset(Offset = "0x10")]
		internal float delay;

		[Token(Token = "0x4004492")]
		[FieldOffset(Offset = "0x18")]
		internal DelayCallDelegate callMe;

		[Token(Token = "0x4004493")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004494")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004495")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D4D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058A4")]
			[Address(RVA = "0x95AAB4", Offset = "0x95AAB4", VA = "0x95AAB4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D4E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058A5")]
			[Address(RVA = "0x95AABC", Offset = "0x95AABC", VA = "0x95AABC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058A2")]
		[Address(RVA = "0x95A7D0", Offset = "0x95A7D0", VA = "0x95A7D0")]
		[DebuggerHidden]
		public _003CMethodCoroutineWrapper_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058A3")]
		[Address(RVA = "0x95A7DC", Offset = "0x95A7DC", VA = "0x95A7DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058A6")]
		[Address(RVA = "0x95AAC4", Offset = "0x95AAC4", VA = "0x95AAC4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058A7")]
		[Address(RVA = "0x95AAD8", Offset = "0x95AAD8", VA = "0x95AAD8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001E2A")]
	[FieldOffset(Offset = "0x0")]
	private static DelayCall _sInstance;

	[Token(Token = "0x6001F0D")]
	[Address(RVA = "0x95A570", Offset = "0x95A570", VA = "0x95A570")]
	public DelayCall()
	{
	}

	[Token(Token = "0x6001F0E")]
	[Address(RVA = "0x95A578", Offset = "0x95A578", VA = "0x95A578")]
	public static DelayCall Instance()
	{
		return null;
	}

	[Token(Token = "0x6001F0F")]
	[Address(RVA = "0x95A6A0", Offset = "0x95A6A0", VA = "0x95A6A0")]
	public static void Run(DelayCallDelegate method, float delay)
	{
	}

	[Token(Token = "0x6001F10")]
	[Address(RVA = "0x95A744", Offset = "0x95A744", VA = "0x95A744")]
	[DebuggerHidden]
	private IEnumerator MethodCoroutineWrapper(DelayCallDelegate callMe, float delay)
	{
		return null;
	}
}
