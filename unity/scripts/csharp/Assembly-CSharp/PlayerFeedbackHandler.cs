using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002BC")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82E250", Offset = "0x82E250")]
public class PlayerFeedbackHandler : MonoBehaviour
{
	[Token(Token = "0x2000BF2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E2C4", Offset = "0x82E2C4")]
	private sealed class _003CHandlePlayerFeedback_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BF4")]
		[FieldOffset(Offset = "0x10")]
		internal PlayerFeedbackHandler _0024this;

		[Token(Token = "0x4003BF5")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003BF6")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BF7")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000AF1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005035")]
			[Address(RVA = "0x187AD54", Offset = "0x187AD54", VA = "0x187AD54", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AF2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005036")]
			[Address(RVA = "0x187AD5C", Offset = "0x187AD5C", VA = "0x187AD5C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005033")]
		[Address(RVA = "0x187ABC4", Offset = "0x187ABC4", VA = "0x187ABC4")]
		[DebuggerHidden]
		public _003CHandlePlayerFeedback_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005034")]
		[Address(RVA = "0x187ABCC", Offset = "0x187ABCC", VA = "0x187ABCC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005037")]
		[Address(RVA = "0x187AD64", Offset = "0x187AD64", VA = "0x187AD64", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005038")]
		[Address(RVA = "0x187AD78", Offset = "0x187AD78", VA = "0x187AD78", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001074")]
	[FieldOffset(Offset = "0x18")]
	private SlotMachine _slotMachineRef;

	[Token(Token = "0x60010EE")]
	[Address(RVA = "0x187A964", Offset = "0x187A964", VA = "0x187A964")]
	public PlayerFeedbackHandler()
	{
	}

	[Token(Token = "0x60010EF")]
	[Address(RVA = "0x187A96C", Offset = "0x187A96C", VA = "0x187A96C")]
	private void Start()
	{
	}

	[Token(Token = "0x60010F0")]
	[Address(RVA = "0x187AA50", Offset = "0x187AA50", VA = "0x187AA50")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60010F1")]
	[Address(RVA = "0x187AB58", Offset = "0x187AB58", VA = "0x187AB58")]
	[DebuggerHidden]
	private IEnumerator HandlePlayerFeedback(SpinSequenceOutcome outcome)
	{
		return null;
	}
}
