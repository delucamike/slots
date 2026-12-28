using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000220")]
public class CheatOutcomeHandler : MonoBehaviour, IVirtualStopsHandler, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x2000B3E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8271CC", Offset = "0x8271CC")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037A0")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x40037A1")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x40037A2")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x170009E3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CA4")]
			[Address(RVA = "0xA6DB0C", Offset = "0xA6DB0C", VA = "0xA6DB0C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009E4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CA5")]
			[Address(RVA = "0xA6DB14", Offset = "0xA6DB14", VA = "0xA6DB14", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CA2")]
		[Address(RVA = "0xA6D950", Offset = "0xA6D950", VA = "0xA6D950")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004CA3")]
		[Address(RVA = "0xA6DAAC", Offset = "0xA6DAAC", VA = "0xA6DAAC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CA6")]
		[Address(RVA = "0xA6DB1C", Offset = "0xA6DB1C", VA = "0xA6DB1C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CA7")]
		[Address(RVA = "0xA6DB30", Offset = "0xA6DB30", VA = "0xA6DB30", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B3F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82722C", Offset = "0x82722C")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037A3")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x40037A4")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x40037A5")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x170009E5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CAA")]
			[Address(RVA = "0xA6DA24", Offset = "0xA6DA24", VA = "0xA6DA24", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009E6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CAB")]
			[Address(RVA = "0xA6DA2C", Offset = "0xA6DA2C", VA = "0xA6DA2C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CA8")]
		[Address(RVA = "0xA6D9B4", Offset = "0xA6D9B4", VA = "0xA6D9B4")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004CA9")]
		[Address(RVA = "0xA6D9C4", Offset = "0xA6D9C4", VA = "0xA6D9C4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CAC")]
		[Address(RVA = "0xA6DA34", Offset = "0xA6DA34", VA = "0xA6DA34", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CAD")]
		[Address(RVA = "0xA6DA48", Offset = "0xA6DA48", VA = "0xA6DA48", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x6000D98")]
	[Address(RVA = "0xA6D8EC", Offset = "0xA6D8EC", VA = "0xA6D8EC")]
	public CheatOutcomeHandler()
	{
	}

	[Token(Token = "0x6000D99")]
	[Address(RVA = "0xA6D8F4", Offset = "0xA6D8F4", VA = "0xA6D8F4", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000D9A")]
	[Address(RVA = "0xA6D958", Offset = "0xA6D958", VA = "0xA6D958", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D9B")]
	[Address(RVA = "0xA6D9BC", Offset = "0xA6D9BC", VA = "0xA6D9BC", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
