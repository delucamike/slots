using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200027F")]
public class MultiSpinControllerHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, IStartSpinHandler, IVirtualStopsHandler, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x2000280")]
	public class SpinControllerSetup
	{
		[Token(Token = "0x4000E3E")]
		[FieldOffset(Offset = "0x10")]
		public List<string> Conditions;

		[Token(Token = "0x4000E3F")]
		[FieldOffset(Offset = "0x18")]
		public List<SpinController> SpinControllers;

		[NonSerialized]
		[Token(Token = "0x4000E40")]
		[FieldOffset(Offset = "0x20")]
		public List<SpinOutcome> results;

		[Token(Token = "0x6000FA2")]
		[Address(RVA = "0xAE208C", Offset = "0xAE208C", VA = "0xAE208C")]
		public SpinControllerSetup()
		{
		}
	}

	[Token(Token = "0x2000B9E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AA90", Offset = "0x82AA90")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039E9")]
		[FieldOffset(Offset = "0x10")]
		internal List<string>.Enumerator _0024locvar1;

		[Token(Token = "0x40039EA")]
		[FieldOffset(Offset = "0x28")]
		internal List<SpinControllerSetup>.Enumerator _0024locvar2;

		[Token(Token = "0x40039EB")]
		[FieldOffset(Offset = "0x40")]
		internal SpinOutcome spinOutcome;

		[Token(Token = "0x40039EC")]
		[FieldOffset(Offset = "0x48")]
		internal List<SimpleRoutine>.Enumerator _0024locvar4;

		[Token(Token = "0x40039ED")]
		[FieldOffset(Offset = "0x60")]
		internal SimpleRoutine _003Croutine_003E__1;

		[Token(Token = "0x40039EE")]
		[FieldOffset(Offset = "0x68")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x40039EF")]
		[FieldOffset(Offset = "0x70")]
		internal MultiSpinControllerHandler _0024this;

		[Token(Token = "0x40039F0")]
		[FieldOffset(Offset = "0x78")]
		internal object _0024current;

		[Token(Token = "0x40039F1")]
		[FieldOffset(Offset = "0x80")]
		internal bool _0024disposing;

		[Token(Token = "0x40039F2")]
		[FieldOffset(Offset = "0x84")]
		internal int _0024PC;

		[Token(Token = "0x17000A81")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EA8")]
			[Address(RVA = "0xAE14B0", Offset = "0xAE14B0", VA = "0xAE14B0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A82")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EA9")]
			[Address(RVA = "0xAE14B8", Offset = "0xAE14B8", VA = "0xAE14B8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EA6")]
		[Address(RVA = "0xADF8F0", Offset = "0xADF8F0", VA = "0xADF8F0")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004EA7")]
		[Address(RVA = "0xAE091C", Offset = "0xAE091C", VA = "0xAE091C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EAA")]
		[Address(RVA = "0xAE14C0", Offset = "0xAE14C0", VA = "0xAE14C0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EAB")]
		[Address(RVA = "0xAE1538", Offset = "0xAE1538", VA = "0xAE1538", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B9F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AAF0", Offset = "0x82AAF0")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039F3")]
		[FieldOffset(Offset = "0x10")]
		internal List<SimpleRoutine>.Enumerator _0024locvar0;

		[Token(Token = "0x40039F4")]
		[FieldOffset(Offset = "0x28")]
		internal SimpleRoutine _003Croutine_003E__1;

		[Token(Token = "0x40039F5")]
		[FieldOffset(Offset = "0x30")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x40039F6")]
		[FieldOffset(Offset = "0x38")]
		internal MultiSpinControllerHandler _0024this;

		[Token(Token = "0x40039F7")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x40039F8")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x40039F9")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000A83")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EAE")]
			[Address(RVA = "0xAE1FA0", Offset = "0xAE1FA0", VA = "0xAE1FA0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A84")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EAF")]
			[Address(RVA = "0xAE1FA8", Offset = "0xAE1FA8", VA = "0xAE1FA8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EAC")]
		[Address(RVA = "0xADF964", Offset = "0xADF964", VA = "0xADF964")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004EAD")]
		[Address(RVA = "0xAE1B14", Offset = "0xAE1B14", VA = "0xAE1B14", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EB0")]
		[Address(RVA = "0xAE1FB0", Offset = "0xAE1FB0", VA = "0xAE1FB0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EB1")]
		[Address(RVA = "0xAE2028", Offset = "0xAE2028", VA = "0xAE2028", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AB50", Offset = "0x82AB50")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039FA")]
		[FieldOffset(Offset = "0x10")]
		internal List<SimpleRoutine>.Enumerator _0024locvar0;

		[Token(Token = "0x40039FB")]
		[FieldOffset(Offset = "0x28")]
		internal SimpleRoutine _003Croutine_003E__1;

		[Token(Token = "0x40039FC")]
		[FieldOffset(Offset = "0x30")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x40039FD")]
		[FieldOffset(Offset = "0x38")]
		internal MultiSpinControllerHandler _0024this;

		[Token(Token = "0x40039FE")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x40039FF")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A00")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000A85")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EB4")]
			[Address(RVA = "0xADFF5C", Offset = "0xADFF5C", VA = "0xADFF5C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A86")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EB5")]
			[Address(RVA = "0xADFF64", Offset = "0xADFF64", VA = "0xADFF64", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EB2")]
		[Address(RVA = "0xADF9D8", Offset = "0xADF9D8", VA = "0xADF9D8")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004EB3")]
		[Address(RVA = "0xADFAD0", Offset = "0xADFAD0", VA = "0xADFAD0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EB6")]
		[Address(RVA = "0xADFF6C", Offset = "0xADFF6C", VA = "0xADFF6C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EB7")]
		[Address(RVA = "0xADFFE4", Offset = "0xADFFE4", VA = "0xADFFE4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BA1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82ABB0", Offset = "0x82ABB0")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A01")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4003A02")]
		[FieldOffset(Offset = "0x18")]
		internal List<SimpleRoutine>.Enumerator _0024locvar0;

		[Token(Token = "0x4003A03")]
		[FieldOffset(Offset = "0x30")]
		internal SimpleRoutine _003Croutine_003E__2;

		[Token(Token = "0x4003A04")]
		[FieldOffset(Offset = "0x38")]
		internal int _003Ci_003E__3;

		[Token(Token = "0x4003A05")]
		[FieldOffset(Offset = "0x3C")]
		internal int _003Cl_003E__3;

		[Token(Token = "0x4003A06")]
		[FieldOffset(Offset = "0x40")]
		internal SimpleRoutine _003Croutine_003E__4;

		[Token(Token = "0x4003A07")]
		[FieldOffset(Offset = "0x48")]
		internal List<SimpleRoutine>.Enumerator _0024locvar1;

		[Token(Token = "0x4003A08")]
		[FieldOffset(Offset = "0x60")]
		internal SimpleRoutine _003Croutine_003E__5;

		[Token(Token = "0x4003A09")]
		[FieldOffset(Offset = "0x68")]
		internal MultiSpinControllerHandler _0024this;

		[Token(Token = "0x4003A0A")]
		[FieldOffset(Offset = "0x70")]
		internal object _0024current;

		[Token(Token = "0x4003A0B")]
		[FieldOffset(Offset = "0x78")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A0C")]
		[FieldOffset(Offset = "0x7C")]
		internal int _0024PC;

		[Token(Token = "0x17000A87")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EBA")]
			[Address(RVA = "0xAE0800", Offset = "0xAE0800", VA = "0xAE0800", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A88")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EBB")]
			[Address(RVA = "0xAE0808", Offset = "0xAE0808", VA = "0xAE0808", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EB8")]
		[Address(RVA = "0xADFA4C", Offset = "0xADFA4C", VA = "0xADFA4C")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004EB9")]
		[Address(RVA = "0xAE0048", Offset = "0xAE0048", VA = "0xAE0048", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EBC")]
		[Address(RVA = "0xAE0810", Offset = "0xAE0810", VA = "0xAE0810", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EBD")]
		[Address(RVA = "0xAE08B8", Offset = "0xAE08B8", VA = "0xAE08B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BA2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AC10", Offset = "0x82AC10")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A0D")]
		[FieldOffset(Offset = "0x10")]
		internal List<SimpleRoutine>.Enumerator _0024locvar0;

		[Token(Token = "0x4003A0E")]
		[FieldOffset(Offset = "0x28")]
		internal SimpleRoutine _003Croutine_003E__1;

		[Token(Token = "0x4003A0F")]
		[FieldOffset(Offset = "0x30")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x4003A10")]
		[FieldOffset(Offset = "0x38")]
		internal MultiSpinControllerHandler _0024this;

		[Token(Token = "0x4003A11")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003A12")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A13")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000A89")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EC0")]
			[Address(RVA = "0xAE1A28", Offset = "0xAE1A28", VA = "0xAE1A28", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A8A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EC1")]
			[Address(RVA = "0xAE1A30", Offset = "0xAE1A30", VA = "0xAE1A30", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EBE")]
		[Address(RVA = "0xADFAC0", Offset = "0xADFAC0", VA = "0xADFAC0")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004EBF")]
		[Address(RVA = "0xAE159C", Offset = "0xAE159C", VA = "0xAE159C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EC2")]
		[Address(RVA = "0xAE1A38", Offset = "0xAE1A38", VA = "0xAE1A38", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EC3")]
		[Address(RVA = "0xAE1AB0", Offset = "0xAE1AB0", VA = "0xAE1AB0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E35")]
	[FieldOffset(Offset = "0x18")]
	public List<string> PickTableNames;

	[Token(Token = "0x4000E36")]
	[FieldOffset(Offset = "0x20")]
	public List<SpinControllerSetup> Possibilities;

	[Token(Token = "0x4000E37")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A9B8", Offset = "0x82A9B8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82A9B8", Offset = "0x82A9B8")]
	private Action m_OnSectionEntered;

	[Token(Token = "0x4000E38")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A9F4", Offset = "0x82A9F4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82A9F4", Offset = "0x82A9F4")]
	private Action m_OnSectionExited;

	[Token(Token = "0x4000E39")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private bool _reelsWaitOtherSpinController;

	[Token(Token = "0x4000E3A")]
	[FieldOffset(Offset = "0x40")]
	private HashSet<string> _validOutcomes;

	[Token(Token = "0x4000E3B")]
	[FieldOffset(Offset = "0x48")]
	private SpinController _spinController;

	[Token(Token = "0x4000E3C")]
	[FieldOffset(Offset = "0x50")]
	private List<SimpleRoutine> _currentSpinRoutines;

	[Token(Token = "0x4000E3D")]
	[FieldOffset(Offset = "0x58")]
	private SpinControllerSetup _validSetup;

	[Token(Token = "0x14000085")]
	public event Action OnSectionEntered
	{
		[Token(Token = "0x6000F92")]
		[Address(RVA = "0xADE5D4", Offset = "0xADE5D4", VA = "0xADE5D4")]
		add
		{
		}
		[Token(Token = "0x6000F93")]
		[Address(RVA = "0xADE6BC", Offset = "0xADE6BC", VA = "0xADE6BC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000086")]
	public event Action OnSectionExited
	{
		[Token(Token = "0x6000F94")]
		[Address(RVA = "0xADE7A4", Offset = "0xADE7A4", VA = "0xADE7A4")]
		add
		{
		}
		[Token(Token = "0x6000F95")]
		[Address(RVA = "0xADE88C", Offset = "0xADE88C", VA = "0xADE88C")]
		remove
		{
		}
	}

	[Token(Token = "0x6000F91")]
	[Address(RVA = "0xADE5CC", Offset = "0xADE5CC", VA = "0xADE5CC")]
	public MultiSpinControllerHandler()
	{
	}

	[Token(Token = "0x6000F96")]
	[Address(RVA = "0xADE974", Offset = "0xADE974", VA = "0xADE974")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000F97")]
	[Address(RVA = "0xADEF14", Offset = "0xADEF14", VA = "0xADEF14")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000F98")]
	[Address(RVA = "0xADF3FC", Offset = "0xADF3FC", VA = "0xADF3FC", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000F99")]
	[Address(RVA = "0xADF5F4", Offset = "0xADF5F4", VA = "0xADF5F4", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000F9A")]
	[Address(RVA = "0xADF79C", Offset = "0xADF79C", VA = "0xADF79C")]
	private void OnEnterPart(bool updateCells)
	{
	}

	[Token(Token = "0x6000F9B")]
	[Address(RVA = "0xADF80C", Offset = "0xADF80C", VA = "0xADF80C")]
	private void OnExitPart()
	{
	}

	[Token(Token = "0x6000F9C")]
	[Address(RVA = "0xADF864", Offset = "0xADF864", VA = "0xADF864", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000F9D")]
	[Address(RVA = "0xADF8F8", Offset = "0xADF8F8", VA = "0xADF8F8", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000F9E")]
	[Address(RVA = "0xADF96C", Offset = "0xADF96C", VA = "0xADF96C", Slot = "9")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F9F")]
	[Address(RVA = "0xADF9E0", Offset = "0xADF9E0", VA = "0xADF9E0", Slot = "10")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000FA0")]
	[Address(RVA = "0xADFA54", Offset = "0xADFA54", VA = "0xADFA54", Slot = "11")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000FA1")]
	[Address(RVA = "0xADFAC8", Offset = "0xADFAC8", VA = "0xADFAC8", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
