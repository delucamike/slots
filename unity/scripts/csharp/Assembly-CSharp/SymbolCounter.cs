using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000316")]
public class SymbolCounter : MonoBehaviour
{
	[Token(Token = "0x2000C45")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831470", Offset = "0x831470")]
	private sealed class _003CTriggerSpecificAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D7B")]
		[FieldOffset(Offset = "0x10")]
		internal int value;

		[Token(Token = "0x4003D7C")]
		[FieldOffset(Offset = "0x18")]
		internal SymbolCounter _0024this;

		[Token(Token = "0x4003D7D")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D7E")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D7F")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B53")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051A0")]
			[Address(RVA = "0xA49764", Offset = "0xA49764", VA = "0xA49764", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B54")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051A1")]
			[Address(RVA = "0xA4976C", Offset = "0xA4976C", VA = "0xA4976C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600519E")]
		[Address(RVA = "0xA49094", Offset = "0xA49094", VA = "0xA49094")]
		[DebuggerHidden]
		public _003CTriggerSpecificAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600519F")]
		[Address(RVA = "0xA495B4", Offset = "0xA495B4", VA = "0xA495B4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051A2")]
		[Address(RVA = "0xA49774", Offset = "0xA49774", VA = "0xA49774", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051A3")]
		[Address(RVA = "0xA49788", Offset = "0xA49788", VA = "0xA49788", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60051A4")]
		[Address(RVA = "0xA497EC", Offset = "0xA497EC", VA = "0xA497EC")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C46")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8314D0", Offset = "0x8314D0")]
	private sealed class _003CChangeState_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D80")]
		[FieldOffset(Offset = "0x10")]
		internal int value;

		[Token(Token = "0x4003D81")]
		[FieldOffset(Offset = "0x18")]
		internal SymbolCounter _0024this;

		[Token(Token = "0x4003D82")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D83")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D84")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B55")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051A7")]
			[Address(RVA = "0xA49484", Offset = "0xA49484", VA = "0xA49484", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B56")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051A8")]
			[Address(RVA = "0xA4948C", Offset = "0xA4948C", VA = "0xA4948C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051A5")]
		[Address(RVA = "0xA491D0", Offset = "0xA491D0", VA = "0xA491D0")]
		[DebuggerHidden]
		public _003CChangeState_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60051A6")]
		[Address(RVA = "0xA491D8", Offset = "0xA491D8", VA = "0xA491D8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051A9")]
		[Address(RVA = "0xA49494", Offset = "0xA49494", VA = "0xA49494", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051AA")]
		[Address(RVA = "0xA494A8", Offset = "0xA494A8", VA = "0xA494A8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60051AB")]
		[Address(RVA = "0xA4950C", Offset = "0xA4950C", VA = "0xA4950C")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001216")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x4001217")]
	private const int _kMaxCount = 3;

	[Token(Token = "0x4001218")]
	private const string _kTriggerName = "Show";

	[Token(Token = "0x4001219")]
	private const string _kTriggerDefault = "TriggerDefault";

	[Token(Token = "0x400121A")]
	private const string _kTriggerOne = "TriggerOne";

	[Token(Token = "0x400121B")]
	private const string _kTriggerZero = "TriggerZero";

	[Token(Token = "0x400121C")]
	[FieldOffset(Offset = "0x20")]
	private SimpleRoutine _routine;

	[Token(Token = "0x6001319")]
	[Address(RVA = "0xA48F58", Offset = "0xA48F58", VA = "0xA48F58")]
	public SymbolCounter()
	{
	}

	[Token(Token = "0x600131A")]
	[Address(RVA = "0xA48F60", Offset = "0xA48F60", VA = "0xA48F60")]
	public void ShowIcon(int value)
	{
	}

	[Token(Token = "0x600131B")]
	[Address(RVA = "0xA49008", Offset = "0xA49008", VA = "0xA49008")]
	[DebuggerHidden]
	public IEnumerator TriggerSpecificAnimation(int value)
	{
		return null;
	}

	[Token(Token = "0x600131C")]
	[Address(RVA = "0xA4909C", Offset = "0xA4909C", VA = "0xA4909C")]
	public void ShowStateInstantly(int value)
	{
	}

	[Token(Token = "0x600131D")]
	[Address(RVA = "0xA49144", Offset = "0xA49144", VA = "0xA49144")]
	[DebuggerHidden]
	private IEnumerator ChangeState(int value)
	{
		return null;
	}
}
