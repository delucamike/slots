using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000321")]
public class TopCreditsBlocker : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C53")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831B50", Offset = "0x831B50")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DB3")]
		[FieldOffset(Offset = "0x10")]
		internal TopCreditsBlocker _0024this;

		[Token(Token = "0x4003DB4")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003DB5")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DB6")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B65")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051E3")]
			[Address(RVA = "0xAEB1A4", Offset = "0xAEB1A4", VA = "0xAEB1A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B66")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051E4")]
			[Address(RVA = "0xAEB1AC", Offset = "0xAEB1AC", VA = "0xAEB1AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051E1")]
		[Address(RVA = "0xAEB004", Offset = "0xAEB004", VA = "0xAEB004")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60051E2")]
		[Address(RVA = "0xAEB088", Offset = "0xAEB088", VA = "0xAEB088", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051E5")]
		[Address(RVA = "0xAEB1B4", Offset = "0xAEB1B4", VA = "0xAEB1B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051E6")]
		[Address(RVA = "0xAEB1C8", Offset = "0xAEB1C8", VA = "0xAEB1C8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C54")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831BB0", Offset = "0x831BB0")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DB7")]
		[FieldOffset(Offset = "0x10")]
		internal TopCreditsBlocker _0024this;

		[Token(Token = "0x4003DB8")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003DB9")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DBA")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B67")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051E9")]
			[Address(RVA = "0xAEB348", Offset = "0xAEB348", VA = "0xAEB348", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B68")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051EA")]
			[Address(RVA = "0xAEB350", Offset = "0xAEB350", VA = "0xAEB350", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051E7")]
		[Address(RVA = "0xAEB078", Offset = "0xAEB078", VA = "0xAEB078")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60051E8")]
		[Address(RVA = "0xAEB22C", Offset = "0xAEB22C", VA = "0xAEB22C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051EB")]
		[Address(RVA = "0xAEB358", Offset = "0xAEB358", VA = "0xAEB358", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051EC")]
		[Address(RVA = "0xAEB36C", Offset = "0xAEB36C", VA = "0xAEB36C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001250")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private bool _blockAtStart;

	[Token(Token = "0x4001251")]
	[FieldOffset(Offset = "0x19")]
	[SerializeField]
	private bool _blockAtStop;

	[Token(Token = "0x6001356")]
	[Address(RVA = "0xAEAF90", Offset = "0xAEAF90", VA = "0xAEAF90")]
	public TopCreditsBlocker()
	{
	}

	[Token(Token = "0x6001357")]
	[Address(RVA = "0xAEAF98", Offset = "0xAEAF98", VA = "0xAEAF98", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6001358")]
	[Address(RVA = "0xAEB00C", Offset = "0xAEB00C", VA = "0xAEB00C", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001359")]
	[Address(RVA = "0xAEB080", Offset = "0xAEB080", VA = "0xAEB080", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
