using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000345")]
public class WildReelVFXController : MonoBehaviour, IStartSpinHandler, IEnterSectionHandler, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x2000346")]
	public class WildReel
	{
		[Token(Token = "0x40013EF")]
		[FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x834960", Offset = "0x834960")]
		public int ReelIndex;

		[Token(Token = "0x40013F0")]
		[FieldOffset(Offset = "0x18")]
		public GameObject VFXToActivate;

		[Token(Token = "0x60014E3")]
		[Address(RVA = "0x9E9B58", Offset = "0x9E9B58", VA = "0x9E9B58")]
		public WildReel()
		{
		}
	}

	[Token(Token = "0x2000347")]
	private class BasicCell
	{
		[Token(Token = "0x40013F1")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolId;

		[Token(Token = "0x40013F2")]
		[FieldOffset(Offset = "0x18")]
		public uint RowIndex;

		[Token(Token = "0x40013F3")]
		[FieldOffset(Offset = "0x1C")]
		public uint ColumnIndex;

		[Token(Token = "0x60014E4")]
		[Address(RVA = "0x9E8524", Offset = "0x9E8524", VA = "0x9E8524")]
		public BasicCell(string symbol, uint row, uint column)
		{
		}
	}

	[Token(Token = "0x2000CA5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834998", Offset = "0x834998")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F0A")]
		[FieldOffset(Offset = "0x10")]
		internal WildReelVFXController _0024this;

		[Token(Token = "0x4003F0B")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003F0C")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F0D")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000BC5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005359")]
			[Address(RVA = "0x9E8D08", Offset = "0x9E8D08", VA = "0x9E8D08", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BC6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600535A")]
			[Address(RVA = "0x9E8D10", Offset = "0x9E8D10", VA = "0x9E8D10", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005357")]
		[Address(RVA = "0x9E731C", Offset = "0x9E731C", VA = "0x9E731C")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005358")]
		[Address(RVA = "0x9E8C84", Offset = "0x9E8C84", VA = "0x9E8C84", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600535B")]
		[Address(RVA = "0x9E8D18", Offset = "0x9E8D18", VA = "0x9E8D18", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600535C")]
		[Address(RVA = "0x9E8D1C", Offset = "0x9E8D1C", VA = "0x9E8D1C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CA6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8349F8", Offset = "0x8349F8")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F0E")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003F0F")]
		[FieldOffset(Offset = "0x18")]
		internal WildReelVFXController _0024this;

		[Token(Token = "0x4003F10")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003F11")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F12")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000BC7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600535F")]
			[Address(RVA = "0x9E8564", Offset = "0x9E8564", VA = "0x9E8564", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BC8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005360")]
			[Address(RVA = "0x9E856C", Offset = "0x9E856C", VA = "0x9E856C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600535D")]
		[Address(RVA = "0x9E74A8", Offset = "0x9E74A8", VA = "0x9E74A8")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600535E")]
		[Address(RVA = "0x9E8198", Offset = "0x9E8198", VA = "0x9E8198", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005361")]
		[Address(RVA = "0x9E8574", Offset = "0x9E8574", VA = "0x9E8574", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005362")]
		[Address(RVA = "0x9E8578", Offset = "0x9E8578", VA = "0x9E8578", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CA7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834A58", Offset = "0x834A58")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F13")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult evalResult;

		[Token(Token = "0x4003F14")]
		[FieldOffset(Offset = "0x18")]
		internal WildReelVFXController _0024this;

		[Token(Token = "0x4003F15")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003F16")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F17")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000BC9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005365")]
			[Address(RVA = "0x9E8B54", Offset = "0x9E8B54", VA = "0x9E8B54", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BCA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005366")]
			[Address(RVA = "0x9E8B5C", Offset = "0x9E8B5C", VA = "0x9E8B5C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005363")]
		[Address(RVA = "0x9E753C", Offset = "0x9E753C", VA = "0x9E753C")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005364")]
		[Address(RVA = "0x9E85DC", Offset = "0x9E85DC", VA = "0x9E85DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005367")]
		[Address(RVA = "0x9E8B64", Offset = "0x9E8B64", VA = "0x9E8B64", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005368")]
		[Address(RVA = "0x9E8B68", Offset = "0x9E8B68", VA = "0x9E8B68", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834AB8", Offset = "0x834AB8")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F18")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003F19")]
		[FieldOffset(Offset = "0x18")]
		internal CellPopulationOutcome _003Coutcome_003E__0;

		[Token(Token = "0x4003F1A")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CreelId_003E__1;

		[Token(Token = "0x4003F1B")]
		[FieldOffset(Offset = "0x24")]
		internal int _003CvolcanoRowIndex_003E__2;

		[Token(Token = "0x4003F1C")]
		[FieldOffset(Offset = "0x28")]
		internal WildReelVFXController _0024this;

		[Token(Token = "0x4003F1D")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003F1E")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F1F")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000BCB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600536B")]
			[Address(RVA = "0x9E909C", Offset = "0x9E909C", VA = "0x9E909C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BCC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600536C")]
			[Address(RVA = "0x9E90A4", Offset = "0x9E90A4", VA = "0x9E90A4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005369")]
		[Address(RVA = "0x9E75D0", Offset = "0x9E75D0", VA = "0x9E75D0")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x600536A")]
		[Address(RVA = "0x9E8D80", Offset = "0x9E8D80", VA = "0x9E8D80", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600536D")]
		[Address(RVA = "0x9E90AC", Offset = "0x9E90AC", VA = "0x9E90AC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600536E")]
		[Address(RVA = "0x9E90C0", Offset = "0x9E90C0", VA = "0x9E90C0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600536F")]
		[Address(RVA = "0x9E9124", Offset = "0x9E9124", VA = "0x9E9124")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000CAA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834B28", Offset = "0x834B28")]
	private sealed class _003CStartVolcanoTrailVFX_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F22")]
		[FieldOffset(Offset = "0x10")]
		internal int volcanoRowIndex;

		[Token(Token = "0x4003F23")]
		[FieldOffset(Offset = "0x18")]
		internal CellController _003CcellController_003E__0;

		[Token(Token = "0x4003F24")]
		[FieldOffset(Offset = "0x20")]
		internal Animator _003CcellAnimator_003E__0;

		[Token(Token = "0x4003F25")]
		[FieldOffset(Offset = "0x28")]
		internal WildReelVFXController _0024this;

		[Token(Token = "0x4003F26")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003F27")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F28")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000BCD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005374")]
			[Address(RVA = "0x9E9AD0", Offset = "0x9E9AD0", VA = "0x9E9AD0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BCE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005375")]
			[Address(RVA = "0x9E9AD8", Offset = "0x9E9AD8", VA = "0x9E9AD8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005372")]
		[Address(RVA = "0x9E786C", Offset = "0x9E786C", VA = "0x9E786C")]
		[DebuggerHidden]
		public _003CStartVolcanoTrailVFX_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005373")]
		[Address(RVA = "0x9E9728", Offset = "0x9E9728", VA = "0x9E9728", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005376")]
		[Address(RVA = "0x9E9AE0", Offset = "0x9E9AE0", VA = "0x9E9AE0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005377")]
		[Address(RVA = "0x9E9AF4", Offset = "0x9E9AF4", VA = "0x9E9AF4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CAB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834B88", Offset = "0x834B88")]
	private sealed class _003CStartAnimationAndVFX_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000CAE")]
		private sealed class _003CStartAnimationAndVFX_003Ec__AnonStorey9
		{
			[Token(Token = "0x4003F3A")]
			[FieldOffset(Offset = "0x10")]
			internal int reelId;

			[Token(Token = "0x4003F3B")]
			[FieldOffset(Offset = "0x18")]
			internal _003CStartAnimationAndVFX_003Ec__Iterator5 _003C_003Ef__ref_00245;

			[Token(Token = "0x6005386")]
			[Address(RVA = "0x9E9660", Offset = "0x9E9660", VA = "0x9E9660")]
			public _003CStartAnimationAndVFX_003Ec__AnonStorey9()
			{
			}

			[Token(Token = "0x6005387")]
			[Address(RVA = "0x9E96F0", Offset = "0x9E96F0", VA = "0x9E96F0")]
			internal bool _003C_003Em__0(WildReel x)
			{
				return default;
			}
		}

		[Token(Token = "0x4003F29")]
		[FieldOffset(Offset = "0x10")]
		internal int reelId;

		[Token(Token = "0x4003F2A")]
		[FieldOffset(Offset = "0x18")]
		internal WildReel _003CwildReelFound_003E__0;

		[Token(Token = "0x4003F2B")]
		[FieldOffset(Offset = "0x20")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003F2C")]
		[FieldOffset(Offset = "0x28")]
		internal List<OutcomeCell>.Enumerator _0024locvar0;

		[Token(Token = "0x4003F2D")]
		[FieldOffset(Offset = "0x40")]
		internal WildReelVFXController _0024this;

		[Token(Token = "0x4003F2E")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003F2F")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F30")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x4003F31")]
		[FieldOffset(Offset = "0x58")]
		private _003CStartAnimationAndVFX_003Ec__AnonStorey9 _0024locvar1;

		[Token(Token = "0x17000BCF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600537A")]
			[Address(RVA = "0x9E9668", Offset = "0x9E9668", VA = "0x9E9668", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BD0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600537B")]
			[Address(RVA = "0x9E9670", Offset = "0x9E9670", VA = "0x9E9670", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005378")]
		[Address(RVA = "0x9E7944", Offset = "0x9E7944", VA = "0x9E7944")]
		[DebuggerHidden]
		public _003CStartAnimationAndVFX_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x6005379")]
		[Address(RVA = "0x9E91A0", Offset = "0x9E91A0", VA = "0x9E91A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600537C")]
		[Address(RVA = "0x9E9678", Offset = "0x9E9678", VA = "0x9E9678", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600537D")]
		[Address(RVA = "0x9E968C", Offset = "0x9E968C", VA = "0x9E968C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CAC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834BE8", Offset = "0x834BE8")]
	private sealed class _003CEndAnimationAndVFX_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F32")]
		[FieldOffset(Offset = "0x10")]
		internal WildReel wildReelFound;

		[Token(Token = "0x4003F33")]
		[FieldOffset(Offset = "0x18")]
		internal Animator _003CwildReelAnimator_003E__0;

		[Token(Token = "0x4003F34")]
		[FieldOffset(Offset = "0x20")]
		internal WildReelVFXController _0024this;

		[Token(Token = "0x4003F35")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003F36")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F37")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000BD1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005380")]
			[Address(RVA = "0x9E7FF0", Offset = "0x9E7FF0", VA = "0x9E7FF0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BD2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005381")]
			[Address(RVA = "0x9E7FF8", Offset = "0x9E7FF8", VA = "0x9E7FF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600537E")]
		[Address(RVA = "0x9E794C", Offset = "0x9E794C", VA = "0x9E794C")]
		[DebuggerHidden]
		public _003CEndAnimationAndVFX_003Ec__Iterator6()
		{
		}

		[Token(Token = "0x600537F")]
		[Address(RVA = "0x9E7E10", Offset = "0x9E7E10", VA = "0x9E7E10", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005382")]
		[Address(RVA = "0x9E8000", Offset = "0x9E8000", VA = "0x9E8000", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005383")]
		[Address(RVA = "0x9E8014", Offset = "0x9E8014", VA = "0x9E8014", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40013D4")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<WildReel> _wildReelObjects;

	[Token(Token = "0x40013D5")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<string> _wildSymbolIds;

	[Token(Token = "0x40013D6")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<string> _minorSymbolIds;

	[Token(Token = "0x40013D7")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private List<string> _majorSymbolIds;

	[Token(Token = "0x40013D8")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _convertedToWildVolcanoSymbolId;

	[Token(Token = "0x40013D9")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _volcanoSymbolId;

	[Token(Token = "0x40013DA")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _scatterSymbolId;

	[Token(Token = "0x40013DB")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private string _wildAnimTriggerName;

	[Token(Token = "0x40013DC")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private string _wildAnimEndTriggerName;

	[Token(Token = "0x40013DD")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private string _wildAnimEndState;

	[Token(Token = "0x40013DE")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private string _volcanoHitAnimTriggerName;

	[Token(Token = "0x40013DF")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _volcanoAnimDefaultState;

	[Token(Token = "0x40013E0")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _scatterAnimDefaultState;

	[Token(Token = "0x40013E1")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _minorAnimDefaultState;

	[Token(Token = "0x40013E2")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private string _majorAnimDefaultState;

	[Token(Token = "0x40013E3")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private float _vfxDurationInSeconds;

	[Token(Token = "0x40013E4")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private VfxTrailsController _vfxTrailsController;

	[Token(Token = "0x40013E5")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private Transform[] _volcanoSourcePositions;

	[Token(Token = "0x40013E6")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private UnityEvent _onVolcanoErupt;

	[Token(Token = "0x40013E7")]
	[FieldOffset(Offset = "0xB0")]
	private int _numberOfReels;

	[Token(Token = "0x40013E8")]
	[FieldOffset(Offset = "0xB8")]
	private List<BasicCell> _originalReelSymbols;

	[Token(Token = "0x40013E9")]
	[FieldOffset(Offset = "0xC0")]
	private List<BasicCell> _reelSymbolsAfterWildAnims;

	[Token(Token = "0x40013EA")]
	[FieldOffset(Offset = "0xC8")]
	private List<int> _vfxTargetsIndexes;

	[Token(Token = "0x40013EB")]
	[FieldOffset(Offset = "0xD0")]
	private List<SimpleRoutine> _animationRoutines;

	[Token(Token = "0x40013EC")]
	[FieldOffset(Offset = "0xD8")]
	private SpinController _spinController;

	[Token(Token = "0x40013ED")]
	[FieldOffset(Offset = "0xE0")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x40013EE")]
	[FieldOffset(Offset = "0xE8")]
	private RetainingWildsHandler _retainingWildsHandler;

	[Token(Token = "0x60014CE")]
	[Address(RVA = "0x9E6D04", Offset = "0x9E6D04", VA = "0x9E6D04")]
	public WildReelVFXController()
	{
	}

	[Token(Token = "0x60014CF")]
	[Address(RVA = "0x9E6F1C", Offset = "0x9E6F1C", VA = "0x9E6F1C")]
	private void Start()
	{
	}

	[Token(Token = "0x60014D0")]
	[Address(RVA = "0x9E6FA8", Offset = "0x9E6FA8", VA = "0x9E6FA8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60014D1")]
	[Address(RVA = "0x9E7128", Offset = "0x9E7128", VA = "0x9E7128", Slot = "6")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x60014D2")]
	[Address(RVA = "0x9E72B0", Offset = "0x9E72B0", VA = "0x9E72B0", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60014D3")]
	[Address(RVA = "0x9E712C", Offset = "0x9E712C", VA = "0x9E712C")]
	private void RemoveReelVFXs()
	{
	}

	[Token(Token = "0x60014D4")]
	[Address(RVA = "0x9E6FAC", Offset = "0x9E6FAC", VA = "0x9E6FAC")]
	private void ClearData()
	{
	}

	[Token(Token = "0x60014D5")]
	[Address(RVA = "0x9E73B0", Offset = "0x9E73B0", VA = "0x9E73B0")]
	public void AddIndexToTargetList(int newIndex)
	{
	}

	[Token(Token = "0x60014D6")]
	[Address(RVA = "0x9E741C", Offset = "0x9E741C", VA = "0x9E741C", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60014D7")]
	[Address(RVA = "0x9E74B0", Offset = "0x9E74B0", VA = "0x9E74B0", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x60014D8")]
	[Address(RVA = "0x9E7544", Offset = "0x9E7544", VA = "0x9E7544", Slot = "9")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60014D9")]
	[Address(RVA = "0x9E75D8", Offset = "0x9E75D8", VA = "0x9E75D8")]
	private int GetVolcanoSymbolRowIndex(List<BasicCell> basicCellList, int reelIndex)
	{
		return default;
	}

	[Token(Token = "0x60014DA")]
	[Address(RVA = "0x9E76D4", Offset = "0x9E76D4", VA = "0x9E76D4")]
	private bool CheckIfReelContainsOnlyWilds(List<OutcomeCell> outcomeCellList)
	{
		return default;
	}

	[Token(Token = "0x60014DB")]
	[Address(RVA = "0x9E7774", Offset = "0x9E7774", VA = "0x9E7774")]
	private bool CheckReelWildRocksReserveIsFull(int reelIndex)
	{
		return default;
	}

	[Token(Token = "0x60014DC")]
	[Address(RVA = "0x9E77E0", Offset = "0x9E77E0", VA = "0x9E77E0")]
	[DebuggerHidden]
	private IEnumerator StartVolcanoTrailVFX(int volcanoRowIndex)
	{
		return null;
	}

	[Token(Token = "0x60014DD")]
	[Address(RVA = "0x9E7874", Offset = "0x9E7874", VA = "0x9E7874")]
	public void ActivateTrailTargetObject(int targetIndex)
	{
	}

	[Token(Token = "0x60014DE")]
	[Address(RVA = "0x9E78A4", Offset = "0x9E78A4", VA = "0x9E78A4")]
	[DebuggerHidden]
	private IEnumerator StartAnimationAndVFX(int reelId, CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60014DF")]
	[Address(RVA = "0x9E7324", Offset = "0x9E7324", VA = "0x9E7324")]
	[DebuggerHidden]
	private IEnumerator EndAnimationAndVFX(WildReel wildReelFound)
	{
		return null;
	}

	[Token(Token = "0x60014E0")]
	[Address(RVA = "0x9E7954", Offset = "0x9E7954", VA = "0x9E7954")]
	private void ResetSymbolAnimators(int reelId, CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x60014E1")]
	[Address(RVA = "0x9E7D84", Offset = "0x9E7D84", VA = "0x9E7D84")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834950", Offset = "0x834950")]
	private bool _003CCheckIfReelContainsOnlyWilds_003Em__0(OutcomeCell cell)
	{
		return default;
	}

	[Token(Token = "0x60014E2")]
	[Address(RVA = "0x9E7E08", Offset = "0x9E7E08", VA = "0x9E7E08", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
