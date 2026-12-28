using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000248")]
public class UnfocusWheelHandler : MonoBehaviour, IStopSpinHandler, MinigameAnimSchedulerListener, ISpinHandler
{
	[Token(Token = "0x2000B6B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828B98", Offset = "0x828B98")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003892")]
		[FieldOffset(Offset = "0x10")]
		internal Routine _003CanimRoutine_003E__1;

		[Token(Token = "0x4003893")]
		[FieldOffset(Offset = "0x18")]
		internal UnfocusWheelHandler _0024this;

		[Token(Token = "0x4003894")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003895")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003896")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A2B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D90")]
			[Address(RVA = "0x8E95E0", Offset = "0x8E95E0", VA = "0x8E95E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A2C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D91")]
			[Address(RVA = "0x8E95E8", Offset = "0x8E95E8", VA = "0x8E95E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D8E")]
		[Address(RVA = "0x8E94B0", Offset = "0x8E94B0", VA = "0x8E94B0")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D8F")]
		[Address(RVA = "0x8E94C8", Offset = "0x8E94C8", VA = "0x8E94C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D92")]
		[Address(RVA = "0x8E95F0", Offset = "0x8E95F0", VA = "0x8E95F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D93")]
		[Address(RVA = "0x8E9604", Offset = "0x8E9604", VA = "0x8E9604", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000CED")]
	[FieldOffset(Offset = "0x18")]
	public bool WaitForUnfocus;

	[Token(Token = "0x4000CEE")]
	[FieldOffset(Offset = "0x20")]
	private string _unfocusWheelAnimEvent;

	[Token(Token = "0x4000CEF")]
	[FieldOffset(Offset = "0x28")]
	private MinigameAnimScheduler _animScheduler;

	[Token(Token = "0x4000CF0")]
	[FieldOffset(Offset = "0x30")]
	private SpinController _spinController;

	[Token(Token = "0x6000E5E")]
	[Address(RVA = "0x8E9394", Offset = "0x8E9394", VA = "0x8E9394")]
	public UnfocusWheelHandler()
	{
	}

	[Token(Token = "0x6000E5F")]
	[Address(RVA = "0x8E93EC", Offset = "0x8E93EC", VA = "0x8E93EC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000E60")]
	[Address(RVA = "0x8E9444", Offset = "0x8E9444", VA = "0x8E9444", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000E61")]
	[Address(RVA = "0x8E94B8", Offset = "0x8E94B8", VA = "0x8E94B8", Slot = "6")]
	public void ReceiveAnimationScheduler(MinigameAnimScheduler animScheduler)
	{
	}

	[Token(Token = "0x6000E62")]
	[Address(RVA = "0x8E94C0", Offset = "0x8E94C0", VA = "0x8E94C0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
