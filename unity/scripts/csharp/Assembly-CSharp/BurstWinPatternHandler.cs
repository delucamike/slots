using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000348")]
public class BurstWinPatternHandler : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000CAF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834C78", Offset = "0x834C78")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F3C")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003F3D")]
		[FieldOffset(Offset = "0x18")]
		internal BurstWinPatternHandler _0024this;

		[Token(Token = "0x4003F3E")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003F3F")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F40")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000BD3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600538A")]
			[Address(RVA = "0xA5EE34", Offset = "0xA5EE34", VA = "0xA5EE34", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BD4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600538B")]
			[Address(RVA = "0xA5EE3C", Offset = "0xA5EE3C", VA = "0xA5EE3C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005388")]
		[Address(RVA = "0xA5EB88", Offset = "0xA5EB88", VA = "0xA5EB88")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005389")]
		[Address(RVA = "0xA5EB98", Offset = "0xA5EB98", VA = "0xA5EB98", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600538C")]
		[Address(RVA = "0xA5EE44", Offset = "0xA5EE44", VA = "0xA5EE44", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600538D")]
		[Address(RVA = "0xA5EE58", Offset = "0xA5EE58", VA = "0xA5EE58", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40013F4")]
	[FieldOffset(Offset = "0x18")]
	private SpinController _spinController;

	[Token(Token = "0x40013F5")]
	[FieldOffset(Offset = "0x20")]
	private ReelsWinPattern _reelsWinLines;

	[Token(Token = "0x40013F6")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private UnityEvent _onBurstWinStart;

	[Token(Token = "0x40013F7")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private UnityEvent _onBurstWinStop;

	[Token(Token = "0x60014E5")]
	[Address(RVA = "0xA5E968", Offset = "0xA5E968", VA = "0xA5E968")]
	public BurstWinPatternHandler()
	{
	}

	[Token(Token = "0x60014E6")]
	[Address(RVA = "0xA5E970", Offset = "0xA5E970", VA = "0xA5E970")]
	private void Awake()
	{
	}

	[Token(Token = "0x60014E7")]
	[Address(RVA = "0xA5EA2C", Offset = "0xA5EA2C", VA = "0xA5EA2C", Slot = "4")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x60014E8")]
	[Address(RVA = "0xA5EAFC", Offset = "0xA5EAFC", VA = "0xA5EAFC", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60014E9")]
	[Address(RVA = "0xA5EB90", Offset = "0xA5EB90", VA = "0xA5EB90", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
