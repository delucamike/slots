using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using IGT.Gemini.LogicFramework.BetDataObjects;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20002FF")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x830110", Offset = "0x830110")]
public class SpinController : MonoBehaviour
{
	[Token(Token = "0x2000C24")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8303F8", Offset = "0x8303F8")]
	private sealed class _003CSpin_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CC6")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResults;

		[Token(Token = "0x4003CC7")]
		[FieldOffset(Offset = "0x18")]
		internal SpinController _0024this;

		[Token(Token = "0x4003CC8")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003CC9")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CCA")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B25")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005102")]
			[Address(RVA = "0xA96F8C", Offset = "0xA96F8C", VA = "0xA96F8C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B26")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005103")]
			[Address(RVA = "0xA96F94", Offset = "0xA96F94", VA = "0xA96F94", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005100")]
		[Address(RVA = "0xA94F28", Offset = "0xA94F28", VA = "0xA94F28")]
		[DebuggerHidden]
		public _003CSpin_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005101")]
		[Address(RVA = "0xA96E38", Offset = "0xA96E38", VA = "0xA96E38", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005104")]
		[Address(RVA = "0xA96F9C", Offset = "0xA96F9C", VA = "0xA96F9C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005105")]
		[Address(RVA = "0xA96FB0", Offset = "0xA96FB0", VA = "0xA96FB0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C25")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830458", Offset = "0x830458")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CCB")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResults;

		[Token(Token = "0x4003CCC")]
		[FieldOffset(Offset = "0x18")]
		internal IStartSpinHandler[] _0024locvar0;

		[Token(Token = "0x4003CCD")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4003CCE")]
		[FieldOffset(Offset = "0x28")]
		internal IStartSpinHandler _003CstartSpinHandler_003E__1;

		[Token(Token = "0x4003CCF")]
		[FieldOffset(Offset = "0x30")]
		internal SpinController _0024this;

		[Token(Token = "0x4003CD0")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003CD1")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CD2")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000B27")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005108")]
			[Address(RVA = "0xA965B4", Offset = "0xA965B4", VA = "0xA965B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B28")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005109")]
			[Address(RVA = "0xA965BC", Offset = "0xA965BC", VA = "0xA965BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005106")]
		[Address(RVA = "0xA95038", Offset = "0xA95038", VA = "0xA95038")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005107")]
		[Address(RVA = "0xA961B8", Offset = "0xA961B8", VA = "0xA961B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600510A")]
		[Address(RVA = "0xA965C4", Offset = "0xA965C4", VA = "0xA965C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600510B")]
		[Address(RVA = "0xA965D8", Offset = "0xA965D8", VA = "0xA965D8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C26")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8304B8", Offset = "0x8304B8")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000C2A")]
		private sealed class _003CHandleVirtualStops_003Ec__AnonStorey6
		{
			[Token(Token = "0x4003CF7")]
			[FieldOffset(Offset = "0x10")]
			internal SpinOutcome spinResults;

			[Token(Token = "0x4003CF8")]
			[FieldOffset(Offset = "0x18")]
			internal _003CHandleVirtualStops_003Ec__Iterator2 _003C_003Ef__ref_00242;

			[Token(Token = "0x6005124")]
			[Address(RVA = "0xA96D7C", Offset = "0xA96D7C", VA = "0xA96D7C")]
			public _003CHandleVirtualStops_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6005125")]
			[Address(RVA = "0xA96E0C", Offset = "0xA96E0C", VA = "0xA96E0C")]
			internal void _003C_003Em__0(List<int> virtualStops)
			{
			}
		}

		[Token(Token = "0x4003CD3")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResults;

		[Token(Token = "0x4003CD4")]
		[FieldOffset(Offset = "0x18")]
		internal IVirtualStopsHandler[] _0024locvar0;

		[Token(Token = "0x4003CD5")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4003CD6")]
		[FieldOffset(Offset = "0x28")]
		internal IVirtualStopsHandler _003CvirtualStopsHandler_003E__1;

		[Token(Token = "0x4003CD7")]
		[FieldOffset(Offset = "0x30")]
		internal SpinController _0024this;

		[Token(Token = "0x4003CD8")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003CD9")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CDA")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x4003CDB")]
		[FieldOffset(Offset = "0x48")]
		private _003CHandleVirtualStops_003Ec__AnonStorey6 _0024locvar2;

		[Token(Token = "0x17000B29")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600510E")]
			[Address(RVA = "0xA96D84", Offset = "0xA96D84", VA = "0xA96D84", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B2A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600510F")]
			[Address(RVA = "0xA96D8C", Offset = "0xA96D8C", VA = "0xA96D8C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600510C")]
		[Address(RVA = "0xA950CC", Offset = "0xA950CC", VA = "0xA950CC")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600510D")]
		[Address(RVA = "0xA969A0", Offset = "0xA969A0", VA = "0xA969A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005110")]
		[Address(RVA = "0xA96D94", Offset = "0xA96D94", VA = "0xA96D94", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005111")]
		[Address(RVA = "0xA96DA8", Offset = "0xA96DA8", VA = "0xA96DA8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C27")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830518", Offset = "0x830518")]
	private sealed class _003CHandlePopulationOutcome_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000C2B")]
		private sealed class _003CHandlePopulationOutcome_003Ec__AnonStorey7
		{
			[Token(Token = "0x4003CF9")]
			[FieldOffset(Offset = "0x10")]
			internal SpinOutcome spinResults;

			[Token(Token = "0x4003CFA")]
			[FieldOffset(Offset = "0x18")]
			internal _003CHandlePopulationOutcome_003Ec__Iterator3 _003C_003Ef__ref_00243;

			[Token(Token = "0x6005126")]
			[Address(RVA = "0xA960FC", Offset = "0xA960FC", VA = "0xA960FC")]
			public _003CHandlePopulationOutcome_003Ec__AnonStorey7()
			{
			}

			[Token(Token = "0x6005127")]
			[Address(RVA = "0xA9618C", Offset = "0xA9618C", VA = "0xA9618C")]
			internal void _003C_003Em__0(CellPopulationOutcome cellPopulationOutcome)
			{
			}
		}

		[Token(Token = "0x4003CDC")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResults;

		[Token(Token = "0x4003CDD")]
		[FieldOffset(Offset = "0x18")]
		internal ICellPopulationOutcomeHandler[] _0024locvar0;

		[Token(Token = "0x4003CDE")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4003CDF")]
		[FieldOffset(Offset = "0x28")]
		internal ICellPopulationOutcomeHandler _003CcellPopulationHandler_003E__1;

		[Token(Token = "0x4003CE0")]
		[FieldOffset(Offset = "0x30")]
		internal SpinController _0024this;

		[Token(Token = "0x4003CE1")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003CE2")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CE3")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x4003CE4")]
		[FieldOffset(Offset = "0x48")]
		private _003CHandlePopulationOutcome_003Ec__AnonStorey7 _0024locvar2;

		[Token(Token = "0x17000B2B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005114")]
			[Address(RVA = "0xA96104", Offset = "0xA96104", VA = "0xA96104", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B2C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005115")]
			[Address(RVA = "0xA9610C", Offset = "0xA9610C", VA = "0xA9610C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005112")]
		[Address(RVA = "0xA95160", Offset = "0xA95160", VA = "0xA95160")]
		[DebuggerHidden]
		public _003CHandlePopulationOutcome_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005113")]
		[Address(RVA = "0xA95D04", Offset = "0xA95D04", VA = "0xA95D04", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005116")]
		[Address(RVA = "0xA96114", Offset = "0xA96114", VA = "0xA96114", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005117")]
		[Address(RVA = "0xA96128", Offset = "0xA96128", VA = "0xA96128", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830578", Offset = "0x830578")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000C2C")]
		private sealed class _003CHandleEvaluationResult_003Ec__AnonStorey8
		{
			[Token(Token = "0x4003CFB")]
			[FieldOffset(Offset = "0x10")]
			internal SpinOutcome spinResults;

			[Token(Token = "0x4003CFC")]
			[FieldOffset(Offset = "0x18")]
			internal _003CHandleEvaluationResult_003Ec__Iterator4 _003C_003Ef__ref_00244;

			[Token(Token = "0x6005128")]
			[Address(RVA = "0xA95BF8", Offset = "0xA95BF8", VA = "0xA95BF8")]
			public _003CHandleEvaluationResult_003Ec__AnonStorey8()
			{
			}

			[Token(Token = "0x6005129")]
			[Address(RVA = "0xA95CD8", Offset = "0xA95CD8", VA = "0xA95CD8")]
			internal void _003C_003Em__0(EvaluationResult evaluationResult)
			{
			}
		}

		[Token(Token = "0x4003CE5")]
		[FieldOffset(Offset = "0x10")]
		internal SlotBetData _003CbetData_003E__1;

		[Token(Token = "0x4003CE6")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResults;

		[Token(Token = "0x4003CE7")]
		[FieldOffset(Offset = "0x20")]
		internal IEvaluationResultHandler[] _0024locvar0;

		[Token(Token = "0x4003CE8")]
		[FieldOffset(Offset = "0x28")]
		internal int _0024locvar1;

		[Token(Token = "0x4003CE9")]
		[FieldOffset(Offset = "0x30")]
		internal IEvaluationResultHandler _003CevaluationResultHandler_003E__2;

		[Token(Token = "0x4003CEA")]
		[FieldOffset(Offset = "0x38")]
		internal SpinController _0024this;

		[Token(Token = "0x4003CEB")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003CEC")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CED")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x4003CEE")]
		[FieldOffset(Offset = "0x50")]
		private _003CHandleEvaluationResult_003Ec__AnonStorey8 _0024locvar2;

		[Token(Token = "0x17000B2D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600511A")]
			[Address(RVA = "0xA95C50", Offset = "0xA95C50", VA = "0xA95C50", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B2E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600511B")]
			[Address(RVA = "0xA95C58", Offset = "0xA95C58", VA = "0xA95C58", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005118")]
		[Address(RVA = "0xA951F4", Offset = "0xA951F4", VA = "0xA951F4")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005119")]
		[Address(RVA = "0xA954E8", Offset = "0xA954E8", VA = "0xA954E8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600511C")]
		[Address(RVA = "0xA95C60", Offset = "0xA95C60", VA = "0xA95C60", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600511D")]
		[Address(RVA = "0xA95C74", Offset = "0xA95C74", VA = "0xA95C74", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C29")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8305D8", Offset = "0x8305D8")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CEF")]
		[FieldOffset(Offset = "0x10")]
		internal IStopSpinHandler[] _0024locvar0;

		[Token(Token = "0x4003CF0")]
		[FieldOffset(Offset = "0x18")]
		internal int _0024locvar1;

		[Token(Token = "0x4003CF1")]
		[FieldOffset(Offset = "0x20")]
		internal IStopSpinHandler _003CstopSpinHandler_003E__1;

		[Token(Token = "0x4003CF2")]
		[FieldOffset(Offset = "0x28")]
		internal SpinOutcome spinResults;

		[Token(Token = "0x4003CF3")]
		[FieldOffset(Offset = "0x30")]
		internal SpinController _0024this;

		[Token(Token = "0x4003CF4")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003CF5")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CF6")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000B2F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005120")]
			[Address(RVA = "0xA96918", Offset = "0xA96918", VA = "0xA96918", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B30")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005121")]
			[Address(RVA = "0xA96920", Offset = "0xA96920", VA = "0xA96920", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600511E")]
		[Address(RVA = "0xA95288", Offset = "0xA95288", VA = "0xA95288")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x600511F")]
		[Address(RVA = "0xA9663C", Offset = "0xA9663C", VA = "0xA9663C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005122")]
		[Address(RVA = "0xA96928", Offset = "0xA96928", VA = "0xA96928", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005123")]
		[Address(RVA = "0xA9693C", Offset = "0xA9693C", VA = "0xA9693C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011B7")]
	[FieldOffset(Offset = "0x0")]
	public static Bhvr.Debug.ToggleLogStyle SpinSequenceLog;

	[Token(Token = "0x40011B8")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private UnityEvent _onSpinStarted;

	[Token(Token = "0x40011B9")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private UnityEvent _onSpinEnded;

	[Token(Token = "0x40011BA")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830194", Offset = "0x830194")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830194", Offset = "0x830194")]
	private Action<SpinOutcome> m_OnSpinOutcome;

	[Token(Token = "0x40011BB")]
	[FieldOffset(Offset = "0x30")]
	public ReelsController ReelsController;

	[Token(Token = "0x40011BD")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string paytableSectionName;

	[Token(Token = "0x40011C0")]
	[FieldOffset(Offset = "0x58")]
	private SlotPaytableSection _paytableSection;

	[Token(Token = "0x40011C1")]
	[FieldOffset(Offset = "0x60")]
	private string[][] _originalStopsId;

	[Token(Token = "0x40011C2")]
	[FieldOffset(Offset = "0x68")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x40011C3")]
	[FieldOffset(Offset = "0x70")]
	private ReelsController.CellsState _savedState;

	[Token(Token = "0x40011C4")]
	[FieldOffset(Offset = "0x78")]
	private ChainLinker[] _chainLinkers;

	[Token(Token = "0x40011C5")]
	[FieldOffset(Offset = "0x80")]
	[ReadOnly]
	[SerializeField]
	private bool _hasEntered;

	[Token(Token = "0x40011C6")]
	[FieldOffset(Offset = "0x84")]
	[HideInInspector]
	public CurrencyLoggingCategory LoggingCategory;

	[Token(Token = "0x17000200")]
	[field: Token(Token = "0x40011BC")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8301D0", Offset = "0x8301D0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8301D0", Offset = "0x8301D0")]
	public SpinOutcome Results
	{
		[Token(Token = "0x6001291")]
		[Address(RVA = "0xA93C84", Offset = "0xA93C84", VA = "0xA93C84")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830318", Offset = "0x830318")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001292")]
		[Address(RVA = "0xA93C8C", Offset = "0xA93C8C", VA = "0xA93C8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830328", Offset = "0x830328")]
		private set
		{
		}
	}

	[Token(Token = "0x17000201")]
	public string PaytableSectionName
	{
		[Token(Token = "0x6001293")]
		[Address(RVA = "0xA93C94", Offset = "0xA93C94", VA = "0xA93C94")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001294")]
		[Address(RVA = "0xA80130", Offset = "0xA80130", VA = "0xA80130")]
		set
		{
		}
	}

	[Token(Token = "0x17000202")]
	[field: Token(Token = "0x40011BE")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83021C", Offset = "0x83021C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83021C", Offset = "0x83021C")]
	public List<int> LastStops
	{
		[Token(Token = "0x6001295")]
		[Address(RVA = "0xA94050", Offset = "0xA94050", VA = "0xA94050")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830338", Offset = "0x830338")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001296")]
		[Address(RVA = "0xA94058", Offset = "0xA94058", VA = "0xA94058")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830348", Offset = "0x830348")]
		private set
		{
		}
	}

	[Token(Token = "0x17000203")]
	[field: Token(Token = "0x40011BF")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830258", Offset = "0x830258")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830258", Offset = "0x830258")]
	public CellPopulationOutcome LastCellPopulationOutcome
	{
		[Token(Token = "0x6001297")]
		[Address(RVA = "0xA94060", Offset = "0xA94060", VA = "0xA94060")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830358", Offset = "0x830358")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001298")]
		[Address(RVA = "0xA94068", Offset = "0xA94068", VA = "0xA94068")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830368", Offset = "0x830368")]
		private set
		{
		}
	}

	[Token(Token = "0x17000204")]
	public SlotPaytableSection PaytableSection
	{
		[Token(Token = "0x6001299")]
		[Address(RVA = "0xA93F64", Offset = "0xA93F64", VA = "0xA93F64")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000205")]
	public SlotMachine SlotMachine
	{
		[Token(Token = "0x600129A")]
		[Address(RVA = "0xA7FF44", Offset = "0xA7FF44", VA = "0xA7FF44")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000206")]
	public bool HasEntered
	{
		[Token(Token = "0x600129B")]
		[Address(RVA = "0xA94070", Offset = "0xA94070", VA = "0xA94070")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000207")]
	[field: Token(Token = "0x40011C7")]
	[field: FieldOffset(Offset = "0x88")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8302DC", Offset = "0x8302DC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8302DC", Offset = "0x8302DC")]
	public bool HasUpdatedCellsOnEnter
	{
		[Token(Token = "0x60012A2")]
		[Address(RVA = "0xA94F14", Offset = "0xA94F14", VA = "0xA94F14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830378", Offset = "0x830378")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012A3")]
		[Address(RVA = "0xA94F1C", Offset = "0xA94F1C", VA = "0xA94F1C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830388", Offset = "0x830388")]
		private set
		{
		}
	}

	[Token(Token = "0x14000095")]
	public event Action<SpinOutcome> OnSpinOutcome
	{
		[Token(Token = "0x600128F")]
		[Address(RVA = "0xA93AB4", Offset = "0xA93AB4", VA = "0xA93AB4")]
		add
		{
		}
		[Token(Token = "0x6001290")]
		[Address(RVA = "0xA93B9C", Offset = "0xA93B9C", VA = "0xA93B9C")]
		remove
		{
		}
	}

	[Token(Token = "0x600128E")]
	[Address(RVA = "0xA93AAC", Offset = "0xA93AAC", VA = "0xA93AAC")]
	public SpinController()
	{
	}

	[Token(Token = "0x600129C")]
	[Address(RVA = "0xA94078", Offset = "0xA94078", VA = "0xA94078")]
	private void Awake()
	{
	}

	[Token(Token = "0x600129D")]
	[Address(RVA = "0xA940E0", Offset = "0xA940E0", VA = "0xA940E0")]
	private void Start()
	{
	}

	[Token(Token = "0x600129E")]
	[Address(RVA = "0xA942D8", Offset = "0xA942D8", VA = "0xA942D8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600129F")]
	[Address(RVA = "0xA93C9C", Offset = "0xA93C9C", VA = "0xA93C9C")]
	private void CopyStopsId(SlotPaytableSection paytableSection)
	{
	}

	[Token(Token = "0x60012A0")]
	[Address(RVA = "0xA943B4", Offset = "0xA943B4", VA = "0xA943B4")]
	public void ResetSavedState()
	{
	}

	[Token(Token = "0x60012A1")]
	[Address(RVA = "0xA943BC", Offset = "0xA943BC", VA = "0xA943BC")]
	private void OnPaytableChange()
	{
	}

	[Token(Token = "0x60012A4")]
	[Address(RVA = "0xA946D0", Offset = "0xA946D0", VA = "0xA946D0")]
	public void Enter(bool updateCells)
	{
	}

	[Token(Token = "0x60012A5")]
	[Address(RVA = "0xA944C8", Offset = "0xA944C8", VA = "0xA944C8")]
	public void Exit()
	{
	}

	[Token(Token = "0x60012A6")]
	[Address(RVA = "0xA930D8", Offset = "0xA930D8", VA = "0xA930D8")]
	[DebuggerHidden]
	public IEnumerator Spin(SpinOutcome spinResults)
	{
		return null;
	}

	[Token(Token = "0x60012A7")]
	[Address(RVA = "0xA94F30", Offset = "0xA94F30", VA = "0xA94F30")]
	public void CancelChainLinkers()
	{
	}

	[Token(Token = "0x60012A8")]
	[Address(RVA = "0xA94FAC", Offset = "0xA94FAC", VA = "0xA94FAC")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinResults)
	{
		return null;
	}

	[Token(Token = "0x60012A9")]
	[Address(RVA = "0xA95040", Offset = "0xA95040", VA = "0xA95040")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(SpinOutcome spinResults)
	{
		return null;
	}

	[Token(Token = "0x60012AA")]
	[Address(RVA = "0xA950D4", Offset = "0xA950D4", VA = "0xA950D4")]
	[DebuggerHidden]
	public IEnumerator HandlePopulationOutcome(SpinOutcome spinResults)
	{
		return null;
	}

	[Token(Token = "0x60012AB")]
	[Address(RVA = "0xA95168", Offset = "0xA95168", VA = "0xA95168")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(SpinOutcome spinResults)
	{
		return null;
	}

	[Token(Token = "0x60012AC")]
	[Address(RVA = "0xA951FC", Offset = "0xA951FC", VA = "0xA951FC")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResults)
	{
		return null;
	}

	[Token(Token = "0x60012AD")]
	[Address(RVA = "0xA95290", Offset = "0xA95290", VA = "0xA95290")]
	public void SlamStop()
	{
	}

	[Token(Token = "0x60012AE")]
	[Address(RVA = "0xA9533C", Offset = "0xA9533C", VA = "0xA9533C")]
	public void ForceStop()
	{
	}

	[Token(Token = "0x60012AF")]
	[Address(RVA = "0xA953D8", Offset = "0xA953D8", VA = "0xA953D8")]
	public string GetOriginalStopId(int reelId, int stopId)
	{
		return null;
	}
}
