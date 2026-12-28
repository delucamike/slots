using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000320")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8319CC", Offset = "0x8319CC")]
public class TopCreditBlockerTask : MonoBehaviour
{
	[Token(Token = "0x2000C51")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831A50", Offset = "0x831A50")]
	private sealed class _003CBlockTopCredits_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DAD")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x4003DAE")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DAF")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000B61")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051D7")]
			[Address(RVA = "0xAEADB4", Offset = "0xAEADB4", VA = "0xAEADB4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B62")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051D8")]
			[Address(RVA = "0xAEADBC", Offset = "0xAEADBC", VA = "0xAEADBC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051D5")]
		[Address(RVA = "0xAEAC84", Offset = "0xAEAC84", VA = "0xAEAC84")]
		[DebuggerHidden]
		public _003CBlockTopCredits_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60051D6")]
		[Address(RVA = "0xAEACF0", Offset = "0xAEACF0", VA = "0xAEACF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051D9")]
		[Address(RVA = "0xAEADC4", Offset = "0xAEADC4", VA = "0xAEADC4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051DA")]
		[Address(RVA = "0xAEADC8", Offset = "0xAEADC8", VA = "0xAEADC8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C52")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831AB0", Offset = "0x831AB0")]
	private sealed class _003CUnblockTopCredits_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DB0")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x4003DB1")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DB2")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000B63")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051DD")]
			[Address(RVA = "0xAEAF18", Offset = "0xAEAF18", VA = "0xAEAF18", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B64")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051DE")]
			[Address(RVA = "0xAEAF20", Offset = "0xAEAF20", VA = "0xAEAF20", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051DB")]
		[Address(RVA = "0xAEACE8", Offset = "0xAEACE8", VA = "0xAEACE8")]
		[DebuggerHidden]
		public _003CUnblockTopCredits_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60051DC")]
		[Address(RVA = "0xAEAE2C", Offset = "0xAEAE2C", VA = "0xAEAE2C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051DF")]
		[Address(RVA = "0xAEAF28", Offset = "0xAEAF28", VA = "0xAEAF28", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051E0")]
		[Address(RVA = "0xAEAF2C", Offset = "0xAEAF2C", VA = "0xAEAF2C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400124E")]
	[FieldOffset(Offset = "0x18")]
	public int BlockPriority;

	[Token(Token = "0x400124F")]
	[FieldOffset(Offset = "0x20")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x6001351")]
	[Address(RVA = "0xAEAAD0", Offset = "0xAEAAD0", VA = "0xAEAAD0")]
	public TopCreditBlockerTask()
	{
	}

	[Token(Token = "0x6001352")]
	[Address(RVA = "0xAEAAE0", Offset = "0xAEAAE0", VA = "0xAEAAE0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001353")]
	[Address(RVA = "0xAEAB38", Offset = "0xAEAB38", VA = "0xAEAB38")]
	private void Start()
	{
	}

	[Token(Token = "0x6001354")]
	[Address(RVA = "0xAEAC28", Offset = "0xAEAC28", VA = "0xAEAC28")]
	[DebuggerHidden]
	private IEnumerator BlockTopCredits(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001355")]
	[Address(RVA = "0xAEAC8C", Offset = "0xAEAC8C", VA = "0xAEAC8C")]
	[DebuggerHidden]
	private IEnumerator UnblockTopCredits(SpinSequenceOutcome outcome)
	{
		return null;
	}
}
