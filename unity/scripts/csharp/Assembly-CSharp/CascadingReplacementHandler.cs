using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000210")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82653C", Offset = "0x82653C")]
public class CascadingReplacementHandler : MonoBehaviour, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x2000B2A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8265B0", Offset = "0x8265B0")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400373F")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003740")]
		[FieldOffset(Offset = "0x18")]
		internal CascadingReplacementHandler _0024this;

		[Token(Token = "0x4003741")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003742")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003743")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009C3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C3A")]
			[Address(RVA = "0xA634A0", Offset = "0xA634A0", VA = "0xA634A0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009C4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C3B")]
			[Address(RVA = "0xA634A8", Offset = "0xA634A8", VA = "0xA634A8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C38")]
		[Address(RVA = "0xA633EC", Offset = "0xA633EC", VA = "0xA633EC")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C39")]
		[Address(RVA = "0xA633FC", Offset = "0xA633FC", VA = "0xA633FC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C3C")]
		[Address(RVA = "0xA634B0", Offset = "0xA634B0", VA = "0xA634B0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C3D")]
		[Address(RVA = "0xA634C4", Offset = "0xA634C4", VA = "0xA634C4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000B8E")]
	[FieldOffset(Offset = "0x18")]
	private CascadingHandler _cascadingHandler;

	[Token(Token = "0x6000D32")]
	[Address(RVA = "0xA63300", Offset = "0xA63300", VA = "0xA63300")]
	public CascadingReplacementHandler()
	{
	}

	[Token(Token = "0x6000D33")]
	[Address(RVA = "0xA63308", Offset = "0xA63308", VA = "0xA63308")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D34")]
	[Address(RVA = "0xA63360", Offset = "0xA63360", VA = "0xA63360", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D35")]
	[Address(RVA = "0xA633F4", Offset = "0xA633F4", VA = "0xA633F4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
