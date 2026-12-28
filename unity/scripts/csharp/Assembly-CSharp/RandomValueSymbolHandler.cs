using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002C4")]
public class RandomValueSymbolHandler : MonoBehaviour, IEnterSectionHandler, IStartSpinHandler, ICellPopulationOutcomeHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x20002C5")]
	private struct Coord
	{
		[Token(Token = "0x4001090")]
		[FieldOffset(Offset = "0x0")]
		public readonly int StripIdx;

		[Token(Token = "0x4001091")]
		[FieldOffset(Offset = "0x4")]
		public readonly int StopIdx;

		[Token(Token = "0x600111B")]
		[Address(RVA = "0x9A1F84", Offset = "0x9A1F84", VA = "0x9A1F84")]
		public Coord(int stripIdx, int stopIdx)
		{
		}

		[Token(Token = "0x600111C")]
		[Address(RVA = "0x9A2040", Offset = "0x9A2040", VA = "0x9A2040", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default;
		}

		[Token(Token = "0x600111D")]
		[Address(RVA = "0x9A209C", Offset = "0x9A209C", VA = "0x9A209C", Slot = "2")]
		public override int GetHashCode()
		{
			return default;
		}

		[Token(Token = "0x600111E")]
		[Address(RVA = "0x9A2020", Offset = "0x9A2020", VA = "0x9A2020")]
		public static bool operator ==(Coord x, Coord y)
		{
			return default;
		}

		[Token(Token = "0x600111F")]
		[Address(RVA = "0x9A20F0", Offset = "0x9A20F0", VA = "0x9A20F0")]
		public static bool operator !=(Coord x, Coord y)
		{
			return default;
		}
	}

	[Serializable]
	[Token(Token = "0x20002C6")]
	public class RandomValues
	{
		[Token(Token = "0x4001092")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolId;

		[Token(Token = "0x4001093")]
		[FieldOffset(Offset = "0x18")]
		public string PickPaytableSection;

		[Token(Token = "0x6001120")]
		[Address(RVA = "0x9A2110", Offset = "0x9A2110", VA = "0x9A2110")]
		public RandomValues()
		{
		}
	}

	[Token(Token = "0x20002C7")]
	public struct SymbolValue
	{
		[Token(Token = "0x170001D4")]
		[field: Token(Token = "0x4001094")]
		[field: FieldOffset(Offset = "0x0")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E70C", Offset = "0x82E70C")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82E70C", Offset = "0x82E70C")]
		public string Name
		{
			[Token(Token = "0x6001122")]
			[Address(RVA = "0x9A21B0", Offset = "0x9A21B0", VA = "0x9A21B0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E784", Offset = "0x82E784")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001123")]
			[Address(RVA = "0x9A21B8", Offset = "0x9A21B8", VA = "0x9A21B8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E794", Offset = "0x82E794")]
			private set
			{
			}
		}

		[Token(Token = "0x170001D5")]
		[field: Token(Token = "0x4001095")]
		[field: FieldOffset(Offset = "0x8")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E748", Offset = "0x82E748")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82E748", Offset = "0x82E748")]
		public long Value
		{
			[Token(Token = "0x6001124")]
			[Address(RVA = "0x9A21C0", Offset = "0x9A21C0", VA = "0x9A21C0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E7A4", Offset = "0x82E7A4")]
			get
			{
				return default;
			}
			[Token(Token = "0x6001125")]
			[Address(RVA = "0x9A21C8", Offset = "0x9A21C8", VA = "0x9A21C8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E7B4", Offset = "0x82E7B4")]
			private set
			{
			}
		}

		[Token(Token = "0x6001121")]
		[Address(RVA = "0x9A21A8", Offset = "0x9A21A8", VA = "0x9A21A8")]
		public SymbolValue(string name, long value)
		{
		}
	}

	[Token(Token = "0x20002C8")]
	public enum ValueModifier
	{
		[Token(Token = "0x4001097")]
		None,
		[Token(Token = "0x4001098")]
		AdjustedBet,
		[Token(Token = "0x4001099")]
		TotalBet
	}

	[Token(Token = "0x2000BF6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E7C4", Offset = "0x82E7C4")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C11")]
		[FieldOffset(Offset = "0x10")]
		internal RandomValueSymbolHandler _0024this;

		[Token(Token = "0x4003C12")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003C13")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C14")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000AF9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600504D")]
			[Address(RVA = "0x9A1F0C", Offset = "0x9A1F0C", VA = "0x9A1F0C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AFA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600504E")]
			[Address(RVA = "0x9A1F14", Offset = "0x9A1F14", VA = "0x9A1F14", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600504B")]
		[Address(RVA = "0x9A122C", Offset = "0x9A122C", VA = "0x9A122C")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600504C")]
		[Address(RVA = "0x9A1ECC", Offset = "0x9A1ECC", VA = "0x9A1ECC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600504F")]
		[Address(RVA = "0x9A1F1C", Offset = "0x9A1F1C", VA = "0x9A1F1C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005050")]
		[Address(RVA = "0x9A1F20", Offset = "0x9A1F20", VA = "0x9A1F20", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BF7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E824", Offset = "0x82E824")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C15")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003C16")]
		[FieldOffset(Offset = "0x18")]
		internal RandomValueSymbolHandler _0024this;

		[Token(Token = "0x4003C17")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003C18")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C19")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000AFB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005053")]
			[Address(RVA = "0x9A1E54", Offset = "0x9A1E54", VA = "0x9A1E54", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AFC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005054")]
			[Address(RVA = "0x9A1E5C", Offset = "0x9A1E5C", VA = "0x9A1E5C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005051")]
		[Address(RVA = "0x9A12C0", Offset = "0x9A12C0", VA = "0x9A12C0")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005052")]
		[Address(RVA = "0x9A19D0", Offset = "0x9A19D0", VA = "0x9A19D0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005055")]
		[Address(RVA = "0x9A1E64", Offset = "0x9A1E64", VA = "0x9A1E64", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005056")]
		[Address(RVA = "0x9A1E68", Offset = "0x9A1E68", VA = "0x9A1E68", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400108A")]
	[FieldOffset(Offset = "0x18")]
	public ValueModifier Modifier;

	[Token(Token = "0x400108B")]
	[FieldOffset(Offset = "0x20")]
	public List<RandomValues> RandomValueSymbols;

	[Token(Token = "0x400108C")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E6B0", Offset = "0x82E6B0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82E6B0", Offset = "0x82E6B0")]
	private Action m_OnValuesUpdated;

	[Token(Token = "0x400108D")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<Coord, Pick> _symbolValues;

	[Token(Token = "0x400108E")]
	[FieldOffset(Offset = "0x38")]
	private SpinController _spinController;

	[Token(Token = "0x400108F")]
	[FieldOffset(Offset = "0x40")]
	private bool _isInitialized;

	[Token(Token = "0x1400008D")]
	public event Action OnValuesUpdated
	{
		[Token(Token = "0x600110F")]
		[Address(RVA = "0x9A0BE8", Offset = "0x9A0BE8", VA = "0x9A0BE8")]
		add
		{
		}
		[Token(Token = "0x6001110")]
		[Address(RVA = "0x9A0CD0", Offset = "0x9A0CD0", VA = "0x9A0CD0")]
		remove
		{
		}
	}

	[Token(Token = "0x600110E")]
	[Address(RVA = "0x9A0BE0", Offset = "0x9A0BE0", VA = "0x9A0BE0")]
	public RandomValueSymbolHandler()
	{
	}

	[Token(Token = "0x6001111")]
	[Address(RVA = "0x9A0DB8", Offset = "0x9A0DB8", VA = "0x9A0DB8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001112")]
	[Address(RVA = "0x9A0E38", Offset = "0x9A0E38", VA = "0x9A0E38", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001113")]
	[Address(RVA = "0x9A11BC", Offset = "0x9A11BC", VA = "0x9A11BC", Slot = "8")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001114")]
	[Address(RVA = "0x9A0A0C", Offset = "0x9A0A0C", VA = "0x9A0A0C")]
	public bool TryGetSymbolValue(int strip, int stop, out SymbolValue symbolValue)
	{
		return default;
	}

	[Token(Token = "0x6001115")]
	[Address(RVA = "0x9A11C0", Offset = "0x9A11C0", VA = "0x9A11C0", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6001116")]
	[Address(RVA = "0x9A1234", Offset = "0x9A1234", VA = "0x9A1234", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001117")]
	[Address(RVA = "0x9A0E50", Offset = "0x9A0E50", VA = "0x9A0E50")]
	private void RandomizeValues()
	{
	}

	[Token(Token = "0x6001118")]
	[Address(RVA = "0x9A12C8", Offset = "0x9A12C8", VA = "0x9A12C8")]
	private void AddSymbolValue(Coord coord, string paytableSection, string fixedValue = "")
	{
	}

	[Token(Token = "0x6001119")]
	[Address(RVA = "0x9A15E4", Offset = "0x9A15E4", VA = "0x9A15E4")]
	public long GetSymbolValues(string symbolId, string pickName)
	{
		return default;
	}

	[Token(Token = "0x600111A")]
	[Address(RVA = "0x9A193C", Offset = "0x9A193C", VA = "0x9A193C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
