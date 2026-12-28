using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200032E")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x832CCC", Offset = "0x832CCC")]
public class TriggerHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x200032F")]
	private class TriggerInfo
	{
		[Token(Token = "0x1700022B")]
		[field: Token(Token = "0x4001305")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832DE8", Offset = "0x832DE8")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832DE8", Offset = "0x832DE8")]
		public string Name
		{
			[Token(Token = "0x600140F")]
			[Address(RVA = "0x8D64C8", Offset = "0x8D64C8", VA = "0x8D64C8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832ED8", Offset = "0x832ED8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001410")]
			[Address(RVA = "0x8D64D0", Offset = "0x8D64D0", VA = "0x8D64D0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832EE8", Offset = "0x832EE8")]
			private set
			{
			}
		}

		[Token(Token = "0x1700022C")]
		[field: Token(Token = "0x4001306")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832E24", Offset = "0x832E24")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832E24", Offset = "0x832E24")]
		public uint Priority
		{
			[Token(Token = "0x6001411")]
			[Address(RVA = "0x8D6428", Offset = "0x8D6428", VA = "0x8D6428")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832EF8", Offset = "0x832EF8")]
			get
			{
				return default;
			}
			[Token(Token = "0x6001412")]
			[Address(RVA = "0x8D64D8", Offset = "0x8D64D8", VA = "0x8D64D8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832F08", Offset = "0x832F08")]
			private set
			{
			}
		}

		[Token(Token = "0x1700022D")]
		[field: Token(Token = "0x4001307")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832E60", Offset = "0x832E60")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832E60", Offset = "0x832E60")]
		public BonusGameParameters Parameters
		{
			[Token(Token = "0x6001413")]
			[Address(RVA = "0x8D6370", Offset = "0x8D6370", VA = "0x8D6370")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832F18", Offset = "0x832F18")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001414")]
			[Address(RVA = "0x8D64E0", Offset = "0x8D64E0", VA = "0x8D64E0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832F28", Offset = "0x832F28")]
			private set
			{
			}
		}

		[Token(Token = "0x1700022E")]
		[field: Token(Token = "0x4001308")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832E9C", Offset = "0x832E9C")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832E9C", Offset = "0x832E9C")]
		public List<Cell> Cells
		{
			[Token(Token = "0x6001415")]
			[Address(RVA = "0x8D6368", Offset = "0x8D6368", VA = "0x8D6368")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832F38", Offset = "0x832F38")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001416")]
			[Address(RVA = "0x8D64E8", Offset = "0x8D64E8", VA = "0x8D64E8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832F48", Offset = "0x832F48")]
			private set
			{
			}
		}

		[Token(Token = "0x600140E")]
		[Address(RVA = "0x8D4DD4", Offset = "0x8D4DD4", VA = "0x8D4DD4")]
		public TriggerInfo(string name, uint priority, BonusGameParameters parameters, List<Cell> cells)
		{
		}
	}

	[Token(Token = "0x2000C83")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832F58", Offset = "0x832F58")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000C85")]
		private sealed class _003CHandleSpinStop_003Ec__AnonStorey2
		{
			[Token(Token = "0x4003E61")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal TriggerInfo triggerInfo;

			[Token(Token = "0x4003E62")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CHandleSpinStop_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x60052B9")]
			[Address(RVA = "0x8D6360", Offset = "0x8D6360", VA = "0x8D6360")]
			public _003CHandleSpinStop_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x60052BA")]
			[Address(RVA = "0x8D6430", Offset = "0x8D6430", VA = "0x8D6430")]
			internal bool _003C_003Em__0(TriggerableInfo info)
			{
				return default;
			}
		}

		[Token(Token = "0x4003E4D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal bool _003CautoPlay_003E__0;

		[Token(Token = "0x4003E4E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003E4F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal List<WinOutcomeItem>.Enumerator _0024locvar0;

		[Token(Token = "0x4003E50")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal TriggerableInfo _003CtriggerableBonusGame_003E__1;

		[Token(Token = "0x4003E51")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal BonusGameOutcome _003Coutcome_003E__1;

		[Token(Token = "0x4003E52")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal TriggerHandler _0024this;

		[Token(Token = "0x4003E53")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003E54")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E55")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x4003E56")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static Func<TriggerInfo, uint> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x4003E57")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private _003CHandleSpinStop_003Ec__AnonStorey2 _0024locvar2;

		[Token(Token = "0x17000B93")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052AE")]
			[Address(RVA = "0x8D6378", Offset = "0x8D6378", VA = "0x8D6378", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B94")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052AF")]
			[Address(RVA = "0x8D6380", Offset = "0x8D6380", VA = "0x8D6380", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052AC")]
		[Address(RVA = "0x8D4D24", Offset = "0x8D4D24", VA = "0x8D4D24")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60052AD")]
		[Address(RVA = "0x8D5724", Offset = "0x8D5724", VA = "0x8D5724", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052B0")]
		[Address(RVA = "0x8D6388", Offset = "0x8D6388", VA = "0x8D6388", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052B1")]
		[Address(RVA = "0x8D639C", Offset = "0x8D639C", VA = "0x8D639C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60052B2")]
		[Address(RVA = "0x8D6400", Offset = "0x8D6400", VA = "0x8D6400")]
		private static uint _003C_003Em__0(TriggerInfo triggerInfo)
		{
			return default;
		}
	}

	[Token(Token = "0x2000C84")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832FB8", Offset = "0x832FB8")]
	private sealed class _003CAnimatePattern_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E58")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator _003CrefAnimator_003E__0;

		[Token(Token = "0x4003E59")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal List<Cell> cells;

		[Token(Token = "0x4003E5A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal List<Cell>.Enumerator _0024locvar0;

		[Token(Token = "0x4003E5B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal bool waitForAnimLength;

		[Token(Token = "0x4003E5C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal List<Cell>.Enumerator _0024locvar5;

		[Token(Token = "0x4003E5D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal TriggerHandler _0024this;

		[Token(Token = "0x4003E5E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003E5F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E60")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000B95")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052B5")]
			[Address(RVA = "0x8D569C", Offset = "0x8D569C", VA = "0x8D569C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B96")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052B6")]
			[Address(RVA = "0x8D56A4", Offset = "0x8D56A4", VA = "0x8D56A4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052B3")]
		[Address(RVA = "0x8D4ECC", Offset = "0x8D4ECC", VA = "0x8D4ECC")]
		[DebuggerHidden]
		public _003CAnimatePattern_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60052B4")]
		[Address(RVA = "0x8D4EDC", Offset = "0x8D4EDC", VA = "0x8D4EDC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052B7")]
		[Address(RVA = "0x8D56AC", Offset = "0x8D56AC", VA = "0x8D56AC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052B8")]
		[Address(RVA = "0x8D56C0", Offset = "0x8D56C0", VA = "0x8D56C0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40012FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x832D30", Offset = "0x832D30")]
	public List<TriggerableInfo> TriggerableBonusGames;

	[Token(Token = "0x40012FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x832D44", Offset = "0x832D44")]
	public ReelMaskController ReelMaskElement;

	[Token(Token = "0x40012FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public string HitTrigger;

	[Token(Token = "0x4001300")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[SortingLayer]
	public int OverMaskLayer;

	[Token(Token = "0x4001301")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public UnityEvent BonusGameTriggered;

	[Token(Token = "0x4001302")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832D8C", Offset = "0x832D8C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832D8C", Offset = "0x832D8C")]
	private Action<BonusGameOutcome> m_OnHandleBonusGameOutcome;

	[Token(Token = "0x4001303")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private SpinController _spinController;

	[Token(Token = "0x4001304")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private List<TriggerInfo> _triggers;

	[Token(Token = "0x14000096")]
	public event Action<BonusGameOutcome> OnHandleBonusGameOutcome
	{
		[Token(Token = "0x6001407")]
		[Address(RVA = "0x8D4A70", Offset = "0x8D4A70", VA = "0x8D4A70")]
		add
		{
		}
		[Token(Token = "0x6001408")]
		[Address(RVA = "0x8D4B58", Offset = "0x8D4B58", VA = "0x8D4B58")]
		remove
		{
		}
	}

	[Token(Token = "0x6001406")]
	[Address(RVA = "0x8D49F0", Offset = "0x8D49F0", VA = "0x8D49F0")]
	public TriggerHandler()
	{
	}

	[Token(Token = "0x6001409")]
	[Address(RVA = "0x8D4C40", Offset = "0x8D4C40", VA = "0x8D4C40")]
	private void Awake()
	{
	}

	[Token(Token = "0x600140A")]
	[Address(RVA = "0x8D4C98", Offset = "0x8D4C98", VA = "0x8D4C98", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x600140B")]
	[Address(RVA = "0x8D4D2C", Offset = "0x8D4D2C", VA = "0x8D4D2C")]
	public void AddTrigger(string name, uint priority, BonusGameParameters bonusParameters, [Optional] List<Cell> cells)
	{
	}

	[Token(Token = "0x600140C")]
	[Address(RVA = "0x8D4E24", Offset = "0x8D4E24", VA = "0x8D4E24")]
	[DebuggerHidden]
	private IEnumerator AnimatePattern(List<Cell> cells, bool waitForAnimLength)
	{
		return null;
	}

	[Token(Token = "0x600140D")]
	[Address(RVA = "0x8D4ED4", Offset = "0x8D4ED4", VA = "0x8D4ED4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
