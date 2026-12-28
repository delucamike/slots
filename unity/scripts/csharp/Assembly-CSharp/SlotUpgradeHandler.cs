using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000242")]
public class SlotUpgradeHandler : MonoBehaviour, IStartSpinHandler, IVirtualStopsHandler, IStopSpinHandler, IEnterSectionHandler, IExitSectionHandler, MinigameAnimSchedulerListener, ISpinHandler
{
	[Token(Token = "0x2000B62")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828750", Offset = "0x828750")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003869")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x400386A")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x400386B")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000A1D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D62")]
			[Address(RVA = "0xA80768", Offset = "0xA80768", VA = "0xA80768", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A1E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D63")]
			[Address(RVA = "0xA80770", Offset = "0xA80770", VA = "0xA80770", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D60")]
		[Address(RVA = "0xA803CC", Offset = "0xA803CC", VA = "0xA803CC")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D61")]
		[Address(RVA = "0xA80708", Offset = "0xA80708", VA = "0xA80708", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D64")]
		[Address(RVA = "0xA80778", Offset = "0xA80778", VA = "0xA80778", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D65")]
		[Address(RVA = "0xA8078C", Offset = "0xA8078C", VA = "0xA8078C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B63")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8287B0", Offset = "0x8287B0")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400386C")]
		[FieldOffset(Offset = "0x10")]
		internal List<int> stops;

		[Token(Token = "0x400386D")]
		[FieldOffset(Offset = "0x18")]
		internal SlotUpgradeHandler _0024this;

		[Token(Token = "0x400386E")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400386F")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003870")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A1F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D68")]
			[Address(RVA = "0xA80E24", Offset = "0xA80E24", VA = "0xA80E24", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A20")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D69")]
			[Address(RVA = "0xA80E2C", Offset = "0xA80E2C", VA = "0xA80E2C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D66")]
		[Address(RVA = "0xA80460", Offset = "0xA80460", VA = "0xA80460")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004D67")]
		[Address(RVA = "0xA80B8C", Offset = "0xA80B8C", VA = "0xA80B8C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D6A")]
		[Address(RVA = "0xA80E34", Offset = "0xA80E34", VA = "0xA80E34", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D6B")]
		[Address(RVA = "0xA80E38", Offset = "0xA80E38", VA = "0xA80E38", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B64")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828810", Offset = "0x828810")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003871")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003872")]
		[FieldOffset(Offset = "0x18")]
		internal SlotUpgradeHandler _0024this;

		[Token(Token = "0x4003873")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003874")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003875")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A21")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D6E")]
			[Address(RVA = "0xA80B14", Offset = "0xA80B14", VA = "0xA80B14", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A22")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D6F")]
			[Address(RVA = "0xA80B1C", Offset = "0xA80B1C", VA = "0xA80B1C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D6C")]
		[Address(RVA = "0xA804F4", Offset = "0xA804F4", VA = "0xA804F4")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004D6D")]
		[Address(RVA = "0xA807F0", Offset = "0xA807F0", VA = "0xA807F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D70")]
		[Address(RVA = "0xA80B24", Offset = "0xA80B24", VA = "0xA80B24", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D71")]
		[Address(RVA = "0xA80B28", Offset = "0xA80B28", VA = "0xA80B28", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B65")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828870", Offset = "0x828870")]
	private sealed class _003CSlotLevelUp_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003876")]
		[FieldOffset(Offset = "0x10")]
		internal int level;

		[Token(Token = "0x4003877")]
		[FieldOffset(Offset = "0x18")]
		internal SlotUpgradeHandler _0024this;

		[Token(Token = "0x4003878")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003879")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400387A")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A23")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D74")]
			[Address(RVA = "0xA811EC", Offset = "0xA811EC", VA = "0xA811EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A24")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D75")]
			[Address(RVA = "0xA811F4", Offset = "0xA811F4", VA = "0xA811F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D72")]
		[Address(RVA = "0xA80588", Offset = "0xA80588", VA = "0xA80588")]
		[DebuggerHidden]
		public _003CSlotLevelUp_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004D73")]
		[Address(RVA = "0xA80E9C", Offset = "0xA80E9C", VA = "0xA80E9C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D76")]
		[Address(RVA = "0xA811FC", Offset = "0xA811FC", VA = "0xA811FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D77")]
		[Address(RVA = "0xA81210", Offset = "0xA81210", VA = "0xA81210", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000CC5")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _wheelName;

	[Token(Token = "0x4000CC6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private char _initialLevel;

	[Token(Token = "0x4000CC7")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GRWTSpinStatusSerializer _statusSerializer;

	[Token(Token = "0x4000CC8")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float _delayForUpgrade;

	[Token(Token = "0x4000CC9")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _upgradeInAnimEvent;

	[Token(Token = "0x4000CCA")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _upgradeOutAnimEvent;

	[Token(Token = "0x4000CCB")]
	[FieldOffset(Offset = "0x48")]
	private MinigameAnimScheduler _animScheduler;

	[Token(Token = "0x4000CCC")]
	[FieldOffset(Offset = "0x50")]
	private SpinController _spinController;

	[Token(Token = "0x4000CCD")]
	[FieldOffset(Offset = "0x58")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000CCE")]
	[FieldOffset(Offset = "0x60")]
	private int _numOfSpinToUpgrade;

	[Token(Token = "0x4000CCF")]
	[FieldOffset(Offset = "0x68")]
	private GRWTSpinStatusSerializer.GRWTSpinStatus _spinStatus;

	[Token(Token = "0x6000E3E")]
	[Address(RVA = "0xA7FE4C", Offset = "0xA7FE4C", VA = "0xA7FE4C")]
	public SlotUpgradeHandler()
	{
	}

	[Token(Token = "0x6000E3F")]
	[Address(RVA = "0xA7FED4", Offset = "0xA7FED4", VA = "0xA7FED4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E40")]
	[Address(RVA = "0xA7FFE4", Offset = "0xA7FFE4", VA = "0xA7FFE4", Slot = "8")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000E41")]
	[Address(RVA = "0xA802E0", Offset = "0xA802E0", VA = "0xA802E0", Slot = "9")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000E42")]
	[Address(RVA = "0xA80370", Offset = "0xA80370", VA = "0xA80370", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000E43")]
	[Address(RVA = "0xA803D4", Offset = "0xA803D4", VA = "0xA803D4", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000E44")]
	[Address(RVA = "0xA80468", Offset = "0xA80468", VA = "0xA80468", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000E45")]
	[Address(RVA = "0xA804FC", Offset = "0xA804FC", VA = "0xA804FC")]
	[DebuggerHidden]
	public IEnumerator SlotLevelUp(int level)
	{
		return null;
	}

	[Token(Token = "0x6000E46")]
	[Address(RVA = "0xA80590", Offset = "0xA80590", VA = "0xA80590")]
	public void LoadCellsOnPaytableChange()
	{
	}

	[Token(Token = "0x6000E47")]
	[Address(RVA = "0xA806F8", Offset = "0xA806F8", VA = "0xA806F8", Slot = "10")]
	public void ReceiveAnimationScheduler(MinigameAnimScheduler animScheduler)
	{
	}

	[Token(Token = "0x6000E48")]
	[Address(RVA = "0xA80700", Offset = "0xA80700", VA = "0xA80700", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
