using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200034E")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x834E94", Offset = "0x834E94")]
public class ReelsWinPattern : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200034F")]
	public class ScatterPayPool
	{
		[Token(Token = "0x2000CB3")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834FA8", Offset = "0x834FA8")]
		private sealed class _003CPoolScatterCashItem_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4003F4F")]
			[FieldOffset(Offset = "0x10")]
			internal ScatterCashItem item;

			[Token(Token = "0x4003F50")]
			[FieldOffset(Offset = "0x18")]
			internal ScatterPayPool _0024this;

			[Token(Token = "0x4003F51")]
			[FieldOffset(Offset = "0x20")]
			internal object _0024current;

			[Token(Token = "0x4003F52")]
			[FieldOffset(Offset = "0x28")]
			internal bool _0024disposing;

			[Token(Token = "0x4003F53")]
			[FieldOffset(Offset = "0x2C")]
			internal int _0024PC;

			[Token(Token = "0x17000BDB")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60053A2")]
				[Address(RVA = "0xA1FE6C", Offset = "0xA1FE6C", VA = "0xA1FE6C", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000BDC")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60053A3")]
				[Address(RVA = "0xA1FE74", Offset = "0xA1FE74", VA = "0xA1FE74", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60053A0")]
			[Address(RVA = "0xA1FCB4", Offset = "0xA1FCB4", VA = "0xA1FCB4")]
			[DebuggerHidden]
			public _003CPoolScatterCashItem_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60053A1")]
			[Address(RVA = "0xA1FCBC", Offset = "0xA1FCBC", VA = "0xA1FCBC", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60053A4")]
			[Address(RVA = "0xA1FE7C", Offset = "0xA1FE7C", VA = "0xA1FE7C", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60053A5")]
			[Address(RVA = "0xA1FE90", Offset = "0xA1FE90", VA = "0xA1FE90", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x4001422")]
		[FieldOffset(Offset = "0x10")]
		private Transform _poolRoot;

		[Token(Token = "0x4001423")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private ScatterCashItem _scatterCashItemPrefab;

		[Token(Token = "0x4001424")]
		[FieldOffset(Offset = "0x20")]
		private Stack<ScatterCashItem> _scatterCashItems;

		[Token(Token = "0x6001519")]
		[Address(RVA = "0xA1D6C8", Offset = "0xA1D6C8", VA = "0xA1D6C8")]
		public ScatterPayPool()
		{
		}

		[Token(Token = "0x600151A")]
		[Address(RVA = "0xA1D85C", Offset = "0xA1D85C", VA = "0xA1D85C")]
		public void SetPoolTranform(Transform poolRoot)
		{
		}

		[Token(Token = "0x600151B")]
		[Address(RVA = "0xA1FB48", Offset = "0xA1FB48", VA = "0xA1FB48")]
		public void OnScatterCashAnimationCompletedHandler(ScatterCashItem item)
		{
		}

		[Token(Token = "0x600151C")]
		[Address(RVA = "0xA1ED28", Offset = "0xA1ED28", VA = "0xA1ED28")]
		public ScatterCashItem UnpoolScatterCashItem()
		{
			return null;
		}

		[Token(Token = "0x600151D")]
		[Address(RVA = "0xA1FC28", Offset = "0xA1FC28", VA = "0xA1FC28")]
		[DebuggerHidden]
		private IEnumerator PoolScatterCashItem(ScatterCashItem item)
		{
			return null;
		}
	}

	[Token(Token = "0x2000CB4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835008", Offset = "0x835008")]
	private sealed class _003CPatternBurst_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F54")]
		[FieldOffset(Offset = "0x10")]
		internal WinOutcome winOutcome;

		[Token(Token = "0x4003F55")]
		[FieldOffset(Offset = "0x18")]
		internal PatternList linePatternList;

		[Token(Token = "0x4003F56")]
		[FieldOffset(Offset = "0x20")]
		internal PatternList multiwayPatternList;

		[Token(Token = "0x4003F57")]
		[FieldOffset(Offset = "0x28")]
		internal PatternList scatterPatternList;

		[Token(Token = "0x4003F58")]
		[FieldOffset(Offset = "0x30")]
		internal float _003CdelayTime_003E__1;

		[Token(Token = "0x4003F59")]
		[FieldOffset(Offset = "0x34")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x4003F5A")]
		[FieldOffset(Offset = "0x38")]
		internal int _003Cl_003E__2;

		[Token(Token = "0x4003F5B")]
		[FieldOffset(Offset = "0x40")]
		internal WinPattern _003Cwinline_003E__3;

		[Token(Token = "0x4003F5C")]
		[FieldOffset(Offset = "0x48")]
		internal float _003CdelayTimer_003E__4;

		[Token(Token = "0x4003F5D")]
		[FieldOffset(Offset = "0x4C")]
		internal float _003CendTime_003E__1;

		[Token(Token = "0x4003F5E")]
		[FieldOffset(Offset = "0x50")]
		internal ReelsWinPattern _0024this;

		[Token(Token = "0x4003F5F")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4003F60")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F61")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x4003F62")]
		[FieldOffset(Offset = "0x0")]
		private static Action<WinPattern> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000BDD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053A8")]
			[Address(RVA = "0xA1F4E4", Offset = "0xA1F4E4", VA = "0xA1F4E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BDE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053A9")]
			[Address(RVA = "0xA1F4EC", Offset = "0xA1F4EC", VA = "0xA1F4EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053A6")]
		[Address(RVA = "0xA1EA60", Offset = "0xA1EA60", VA = "0xA1EA60")]
		[DebuggerHidden]
		public _003CPatternBurst_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60053A7")]
		[Address(RVA = "0xA1EF00", Offset = "0xA1EF00", VA = "0xA1EF00", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053AA")]
		[Address(RVA = "0xA1F4F4", Offset = "0xA1F4F4", VA = "0xA1F4F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053AB")]
		[Address(RVA = "0xA1F508", Offset = "0xA1F508", VA = "0xA1F508", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60053AC")]
		[Address(RVA = "0xA1F56C", Offset = "0xA1F56C", VA = "0xA1F56C")]
		private static void _003C_003Em__0(WinPattern l)
		{
		}
	}

	[Token(Token = "0x2000CB5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835068", Offset = "0x835068")]
	private sealed class _003CPatternLoop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F63")]
		[FieldOffset(Offset = "0x10")]
		internal WinOutcome winOutcome;

		[Token(Token = "0x4003F64")]
		[FieldOffset(Offset = "0x18")]
		internal PatternList patternList;

		[Token(Token = "0x4003F65")]
		[FieldOffset(Offset = "0x20")]
		internal PatternList multiwayPatternList;

		[Token(Token = "0x4003F66")]
		[FieldOffset(Offset = "0x28")]
		internal PatternList scatterPatternList;

		[Token(Token = "0x4003F67")]
		[FieldOffset(Offset = "0x30")]
		internal List<WinPattern>.Enumerator _0024locvar0;

		[Token(Token = "0x4003F68")]
		[FieldOffset(Offset = "0x48")]
		internal WinPattern _003Cline_003E__1;

		[Token(Token = "0x4003F69")]
		[FieldOffset(Offset = "0x50")]
		internal float _003CendTime_003E__2;

		[Token(Token = "0x4003F6A")]
		[FieldOffset(Offset = "0x58")]
		internal ReelsWinPattern _0024this;

		[Token(Token = "0x4003F6B")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003F6C")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F6D")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000BDF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053AF")]
			[Address(RVA = "0xA1FA50", Offset = "0xA1FA50", VA = "0xA1FA50", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BE0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053B0")]
			[Address(RVA = "0xA1FA58", Offset = "0xA1FA58", VA = "0xA1FA58", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053AD")]
		[Address(RVA = "0xA1EB30", Offset = "0xA1EB30", VA = "0xA1EB30")]
		[DebuggerHidden]
		public _003CPatternLoop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60053AE")]
		[Address(RVA = "0xA1F598", Offset = "0xA1F598", VA = "0xA1F598", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053B1")]
		[Address(RVA = "0xA1FA60", Offset = "0xA1FA60", VA = "0xA1FA60", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053B2")]
		[Address(RVA = "0xA1FAE4", Offset = "0xA1FAE4", VA = "0xA1FAE4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001410")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnBurst;

	[Token(Token = "0x4001411")]
	[FieldOffset(Offset = "0x20")]
	public WinlineParameters Parameters;

	[Token(Token = "0x4001412")]
	[FieldOffset(Offset = "0x28")]
	public ReelMaskController ReelMaskElement;

	[Token(Token = "0x4001413")]
	[FieldOffset(Offset = "0x30")]
	public string HitTrigger;

	[Token(Token = "0x4001414")]
	[FieldOffset(Offset = "0x38")]
	[SortingLayer]
	public int OverMaskLayer;

	[Token(Token = "0x4001415")]
	[FieldOffset(Offset = "0x40")]
	public WinPattern WinLinePrefab;

	[Token(Token = "0x4001416")]
	[FieldOffset(Offset = "0x48")]
	public int InitialPoolSize;

	[Token(Token = "0x4001417")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private bool _showPatternForMultiway;

	[Token(Token = "0x4001418")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private ScatterPayPool _scatterPayPool;

	[Token(Token = "0x4001419")]
	[FieldOffset(Offset = "0x58")]
	private List<WinPattern> _patternLines;

	[Token(Token = "0x400141A")]
	[FieldOffset(Offset = "0x60")]
	private Stack<WinPattern> _patternPool;

	[Token(Token = "0x400141B")]
	[FieldOffset(Offset = "0x68")]
	private Hashtable _winLineHashtable;

	[Token(Token = "0x400141C")]
	[FieldOffset(Offset = "0x70")]
	private Hashtable _multiwayHashtable;

	[Token(Token = "0x400141D")]
	[FieldOffset(Offset = "0x78")]
	private Hashtable _scatterHashtable;

	[Token(Token = "0x400141E")]
	[FieldOffset(Offset = "0x80")]
	private bool _skipAnim;

	[Token(Token = "0x400141F")]
	[FieldOffset(Offset = "0x88")]
	private ReelsController _reelsController;

	[Token(Token = "0x4001420")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834F28", Offset = "0x834F28")]
	private static Func<WinOutcomeItem, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4001421")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834F38", Offset = "0x834F38")]
	private static Func<WinOutcomeItem, long> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x600150E")]
	[Address(RVA = "0xA1D5F4", Offset = "0xA1D5F4", VA = "0xA1D5F4")]
	public ReelsWinPattern()
	{
	}

	[Token(Token = "0x600150F")]
	[Address(RVA = "0xA1D738", Offset = "0xA1D738", VA = "0xA1D738")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001510")]
	[Address(RVA = "0xA1D864", Offset = "0xA1D864", VA = "0xA1D864")]
	private void Start()
	{
	}

	[Token(Token = "0x6001511")]
	[Address(RVA = "0xA1D970", Offset = "0xA1D970", VA = "0xA1D970")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001512")]
	[Address(RVA = "0xA1DCDC", Offset = "0xA1DCDC", VA = "0xA1DCDC")]
	private void PrepareWinlines(WinOutcome winOutcome, PatternList linePatternList, PatternList multiwayPatternList, PatternList scatterPatternList)
	{
	}

	[Token(Token = "0x6001513")]
	[Address(RVA = "0xA1E998", Offset = "0xA1E998", VA = "0xA1E998")]
	[DebuggerHidden]
	public IEnumerator PatternBurst(WinOutcome winOutcome, PatternList linePatternList, PatternList multiwayPatternList, PatternList scatterPatternList)
	{
		return null;
	}

	[Token(Token = "0x6001514")]
	[Address(RVA = "0xA1EA68", Offset = "0xA1EA68", VA = "0xA1EA68")]
	[DebuggerHidden]
	public IEnumerator PatternLoop(WinOutcome winOutcome, PatternList patternList, PatternList multiwayPatternList, PatternList scatterPatternList)
	{
		return null;
	}

	[Token(Token = "0x6001515")]
	[Address(RVA = "0xA1EB38", Offset = "0xA1EB38", VA = "0xA1EB38")]
	private void ShowScatterCash(long amount, CellController cc)
	{
	}

	[Token(Token = "0x6001516")]
	[Address(RVA = "0xA1DB28", Offset = "0xA1DB28", VA = "0xA1DB28")]
	public void StopAnimateWinLines()
	{
	}

	[Token(Token = "0x6001517")]
	[Address(RVA = "0xA1EE6C", Offset = "0xA1EE6C", VA = "0xA1EE6C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834F68", Offset = "0x834F68")]
	private static bool _003CPrepareWinlines_003Em__0(WinOutcomeItem i)
	{
		return default;
	}

	[Token(Token = "0x6001518")]
	[Address(RVA = "0xA1EEBC", Offset = "0xA1EEBC", VA = "0xA1EEBC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834F78", Offset = "0x834F78")]
	private static long _003CPrepareWinlines_003Em__1(WinOutcomeItem item)
	{
		return default;
	}
}
