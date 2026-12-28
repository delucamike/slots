using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200030C")]
public class StackedSymbolHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C32")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8308C4", Offset = "0x8308C4")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D24")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003ChasStackedSymbol_003E__0;

		[Token(Token = "0x4003D25")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003D26")]
		[FieldOffset(Offset = "0x20")]
		internal List<PopulationEntry> _003CresultReels_003E__0;

		[Token(Token = "0x4003D27")]
		[FieldOffset(Offset = "0x28")]
		internal StackedSymbolHandler _0024this;

		[Token(Token = "0x4003D28")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003D29")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D2A")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000B39")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005146")]
			[Address(RVA = "0xA3B658", Offset = "0xA3B658", VA = "0xA3B658", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B3A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005147")]
			[Address(RVA = "0xA3B660", Offset = "0xA3B660", VA = "0xA3B660", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005144")]
		[Address(RVA = "0xA3B2E8", Offset = "0xA3B2E8", VA = "0xA3B2E8")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005145")]
		[Address(RVA = "0xA3B2F8", Offset = "0xA3B2F8", VA = "0xA3B2F8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005148")]
		[Address(RVA = "0xA3B668", Offset = "0xA3B668", VA = "0xA3B668", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005149")]
		[Address(RVA = "0xA3B67C", Offset = "0xA3B67C", VA = "0xA3B67C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011D3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _stackedSymbol;

	[Token(Token = "0x40011D4")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private StackedSymbolController stackedSymbolController;

	[Token(Token = "0x40011D5")]
	[FieldOffset(Offset = "0x28")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x40011D6")]
	[FieldOffset(Offset = "0x30")]
	private SpinController _spinController;

	[Token(Token = "0x40011D7")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent OnStackStart;

	[Token(Token = "0x60012CC")]
	[Address(RVA = "0xA3B190", Offset = "0xA3B190", VA = "0xA3B190")]
	public StackedSymbolHandler()
	{
	}

	[Token(Token = "0x60012CD")]
	[Address(RVA = "0xA3B1E8", Offset = "0xA3B1E8", VA = "0xA3B1E8")]
	private void Awake()
	{
	}

	[Token(Token = "0x60012CE")]
	[Address(RVA = "0xA3B25C", Offset = "0xA3B25C", VA = "0xA3B25C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60012CF")]
	[Address(RVA = "0xA3B2F0", Offset = "0xA3B2F0", VA = "0xA3B2F0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
