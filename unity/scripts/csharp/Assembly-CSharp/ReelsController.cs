using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20002D6")]
public class ReelsController : MonoBehaviour
{
	[Token(Token = "0x20002D7")]
	public class CellsState
	{
		[Token(Token = "0x20002D8")]
		public class CellInfo
		{
			[Token(Token = "0x400110C")]
			[FieldOffset(Offset = "0x10")]
			public int ReelId;

			[Token(Token = "0x400110D")]
			[FieldOffset(Offset = "0x14")]
			public int RowId;

			[Token(Token = "0x400110E")]
			[FieldOffset(Offset = "0x18")]
			public string SymbolId;

			[Token(Token = "0x400110F")]
			[FieldOffset(Offset = "0x20")]
			public int StripId;

			[Token(Token = "0x60011D3")]
			[Address(RVA = "0xA1915C", Offset = "0xA1915C", VA = "0xA1915C")]
			public CellInfo()
			{
			}
		}

		[Token(Token = "0x400110B")]
		[FieldOffset(Offset = "0x10")]
		private List<CellInfo> _cells;

		[Token(Token = "0x170001F1")]
		public List<CellInfo> Cells
		{
			[Token(Token = "0x60011D2")]
			[Address(RVA = "0xA1933C", Offset = "0xA1933C", VA = "0xA1933C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60011D1")]
		[Address(RVA = "0xA19164", Offset = "0xA19164", VA = "0xA19164")]
		public CellsState(List<CellInfo> cells)
		{
		}
	}

	[Token(Token = "0x2000BFE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F0C0", Offset = "0x82F0C0")]
	private sealed class _003CStartSpinCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C3A")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CwaitingForIdleReels_003E__0;

		[Token(Token = "0x4003C3B")]
		[FieldOffset(Offset = "0x18")]
		internal Reel[] _0024locvar0;

		[Token(Token = "0x4003C3C")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4003C3D")]
		[FieldOffset(Offset = "0x24")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4003C3E")]
		[FieldOffset(Offset = "0x28")]
		internal int _003Cl_003E__1;

		[Token(Token = "0x4003C3F")]
		[FieldOffset(Offset = "0x2C")]
		internal float _003CendTime_003E__2;

		[Token(Token = "0x4003C40")]
		[FieldOffset(Offset = "0x30")]
		internal Reel[] _0024locvar2;

		[Token(Token = "0x4003C41")]
		[FieldOffset(Offset = "0x38")]
		internal int _0024locvar3;

		[Token(Token = "0x4003C42")]
		[FieldOffset(Offset = "0x40")]
		internal Reel _003Creel_003E__3;

		[Token(Token = "0x4003C43")]
		[FieldOffset(Offset = "0x48")]
		internal int _003Ci_003E__4;

		[Token(Token = "0x4003C44")]
		[FieldOffset(Offset = "0x4C")]
		internal int _003Cl_003E__4;

		[Token(Token = "0x4003C45")]
		[FieldOffset(Offset = "0x50")]
		internal int _003Ci_003E__5;

		[Token(Token = "0x4003C46")]
		[FieldOffset(Offset = "0x54")]
		internal int _003Cl_003E__5;

		[Token(Token = "0x4003C47")]
		[FieldOffset(Offset = "0x58")]
		internal int _003Cidx_003E__6;

		[Token(Token = "0x4003C48")]
		[FieldOffset(Offset = "0x60")]
		internal List<Reel>.Enumerator _0024locvar4;

		[Token(Token = "0x4003C49")]
		[FieldOffset(Offset = "0x78")]
		internal Reel _003Creel_003E__7;

		[Token(Token = "0x4003C4A")]
		[FieldOffset(Offset = "0x80")]
		internal bool _003CnextGroupHasAnticipation_003E__8;

		[Token(Token = "0x4003C4B")]
		[FieldOffset(Offset = "0x88")]
		internal Reel[] _0024locvar7;

		[Token(Token = "0x4003C4C")]
		[FieldOffset(Offset = "0x90")]
		internal int _0024locvar8;

		[Token(Token = "0x4003C4D")]
		[FieldOffset(Offset = "0x98")]
		internal Reel _003Creel_003E__9;

		[Token(Token = "0x4003C4E")]
		[FieldOffset(Offset = "0xA0")]
		internal int _003Ci_003E__10;

		[Token(Token = "0x4003C4F")]
		[FieldOffset(Offset = "0xA4")]
		internal int _003Cl_003E__10;

		[Token(Token = "0x4003C50")]
		[FieldOffset(Offset = "0xA8")]
		internal Reel[] _0024locvar9;

		[Token(Token = "0x4003C51")]
		[FieldOffset(Offset = "0xB0")]
		internal int _0024locvarA;

		[Token(Token = "0x4003C52")]
		[FieldOffset(Offset = "0xB8")]
		internal Reel _003Creel_003E__11;

		[Token(Token = "0x4003C53")]
		[FieldOffset(Offset = "0xC0")]
		internal ReelsController _0024this;

		[Token(Token = "0x4003C54")]
		[FieldOffset(Offset = "0xC8")]
		internal object _0024current;

		[Token(Token = "0x4003C55")]
		[FieldOffset(Offset = "0xD0")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C56")]
		[FieldOffset(Offset = "0xD4")]
		internal int _0024PC;

		[Token(Token = "0x17000B07")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005079")]
			[Address(RVA = "0xA1AF3C", Offset = "0xA1AF3C", VA = "0xA1AF3C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B08")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600507A")]
			[Address(RVA = "0xA1AF44", Offset = "0xA1AF44", VA = "0xA1AF44", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005077")]
		[Address(RVA = "0xA19AA4", Offset = "0xA19AA4", VA = "0xA19AA4")]
		[DebuggerHidden]
		public _003CStartSpinCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005078")]
		[Address(RVA = "0xA19E78", Offset = "0xA19E78", VA = "0xA19E78", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600507B")]
		[Address(RVA = "0xA1AF4C", Offset = "0xA1AF4C", VA = "0xA1AF4C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600507C")]
		[Address(RVA = "0xA1AFC4", Offset = "0xA1AFC4", VA = "0xA1AFC4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BFF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F120", Offset = "0x82F120")]
	private sealed class _003CStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C57")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome resultOutcome;

		[Token(Token = "0x4003C58")]
		[FieldOffset(Offset = "0x18")]
		internal ReelsController _0024this;

		[Token(Token = "0x4003C59")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003C5A")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C5B")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B09")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600507F")]
			[Address(RVA = "0xA1B0DC", Offset = "0xA1B0DC", VA = "0xA1B0DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B0A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005080")]
			[Address(RVA = "0xA1B0E4", Offset = "0xA1B0E4", VA = "0xA1B0E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600507D")]
		[Address(RVA = "0xA19BF0", Offset = "0xA19BF0", VA = "0xA19BF0")]
		[DebuggerHidden]
		public _003CStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600507E")]
		[Address(RVA = "0xA1B028", Offset = "0xA1B028", VA = "0xA1B028", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005081")]
		[Address(RVA = "0xA1B0EC", Offset = "0xA1B0EC", VA = "0xA1B0EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005082")]
		[Address(RVA = "0xA1B100", Offset = "0xA1B100", VA = "0xA1B100", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40010FE")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnGameSpin;

	[Token(Token = "0x40010FF")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnSpinStop;

	[Token(Token = "0x4001100")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent OnSlamStop;

	[Token(Token = "0x4001101")]
	[FieldOffset(Offset = "0x30")]
	public ReelsControllerParameters Params;

	[Token(Token = "0x4001102")]
	[FieldOffset(Offset = "0x38")]
	public List<ReelGroup> ReelGroups;

	[Token(Token = "0x4001103")]
	[FieldOffset(Offset = "0x40")]
	private Reel[] _reels;

	[Token(Token = "0x4001104")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private List<SymbolMap> _symbols;

	[Token(Token = "0x4001105")]
	[FieldOffset(Offset = "0x50")]
	private Reference<bool> _slamMe;

	[Token(Token = "0x4001106")]
	[FieldOffset(Offset = "0x58")]
	private bool _hasSlammed;

	[Token(Token = "0x4001107")]
	[FieldOffset(Offset = "0x60")]
	public SymbolPool SymbolPool;

	[Token(Token = "0x4001108")]
	[FieldOffset(Offset = "0x68")]
	private bool _spinning;

	[Token(Token = "0x4001109")]
	[FieldOffset(Offset = "0x70")]
	private CellPopulationOutcome _resultOutcome;

	[Token(Token = "0x400110A")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F080", Offset = "0x82F080")]
	private static Comparison<Reel> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170001EE")]
	public Reel[] Reels
	{
		[Token(Token = "0x60011BC")]
		[Address(RVA = "0xA17B4C", Offset = "0xA17B4C", VA = "0xA17B4C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001EF")]
	public bool IsSpinning
	{
		[Token(Token = "0x60011BD")]
		[Address(RVA = "0xA18BCC", Offset = "0xA18BCC", VA = "0xA18BCC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001F0")]
	public SlotPaytableSection Section
	{
		[Token(Token = "0x60011BE")]
		[Address(RVA = "0xA18BD4", Offset = "0xA18BD4", VA = "0xA18BD4")]
		set
		{
		}
	}

	[Token(Token = "0x60011BB")]
	[Address(RVA = "0xA18788", Offset = "0xA18788", VA = "0xA18788")]
	public ReelsController()
	{
	}

	[Token(Token = "0x60011BF")]
	[Address(RVA = "0xA18E70", Offset = "0xA18E70", VA = "0xA18E70")]
	private void Awake()
	{
	}

	[Token(Token = "0x60011C0")]
	[Address(RVA = "0xA18790", Offset = "0xA18790", VA = "0xA18790")]
	private void InitReels()
	{
	}

	[Token(Token = "0x60011C1")]
	[Address(RVA = "0xA18EF4", Offset = "0xA18EF4", VA = "0xA18EF4")]
	public CellsState SaveState()
	{
		return null;
	}

	[Token(Token = "0x60011C2")]
	[Address(RVA = "0xA19190", Offset = "0xA19190", VA = "0xA19190")]
	public void LoadState(CellsState state)
	{
	}

	[Token(Token = "0x60011C3")]
	[Address(RVA = "0xA19344", Offset = "0xA19344", VA = "0xA19344")]
	public void SetState(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x60011C4")]
	[Address(RVA = "0xA195C4", Offset = "0xA195C4", VA = "0xA195C4")]
	public void Refresh()
	{
	}

	[Token(Token = "0x60011C5")]
	[Address(RVA = "0xA19658", Offset = "0xA19658", VA = "0xA19658")]
	public void Spin()
	{
	}

	[Token(Token = "0x60011C6")]
	[Address(RVA = "0xA1970C", Offset = "0xA1970C", VA = "0xA1970C")]
	public GameObject UnpoolSymbol(string symbolName)
	{
		return null;
	}

	[Token(Token = "0x60011C7")]
	[Address(RVA = "0xA19A30", Offset = "0xA19A30", VA = "0xA19A30")]
	public void PoolSymbol(string symbolName, GameObject symbol)
	{
	}

	[Token(Token = "0x60011C8")]
	[Address(RVA = "0xA1979C", Offset = "0xA1979C", VA = "0xA1979C")]
	private void LazyCreateSymbolPool()
	{
	}

	[Token(Token = "0x60011C9")]
	[Address(RVA = "0xA196A0", Offset = "0xA196A0", VA = "0xA196A0")]
	[DebuggerHidden]
	private IEnumerator StartSpinCoroutine()
	{
		return null;
	}

	[Token(Token = "0x60011CA")]
	[Address(RVA = "0xA19AAC", Offset = "0xA19AAC", VA = "0xA19AAC")]
	public void SlamStop()
	{
	}

	[Token(Token = "0x60011CB")]
	[Address(RVA = "0xA19AE4", Offset = "0xA19AE4", VA = "0xA19AE4")]
	public void ForceStop()
	{
	}

	[Token(Token = "0x60011CC")]
	[Address(RVA = "0xA19B64", Offset = "0xA19B64", VA = "0xA19B64")]
	[DebuggerHidden]
	public IEnumerator Stop(CellPopulationOutcome resultOutcome)
	{
		return null;
	}

	[Token(Token = "0x60011CD")]
	[Address(RVA = "0xA19BF8", Offset = "0xA19BF8", VA = "0xA19BF8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60011CE")]
	[Address(RVA = "0xA19C94", Offset = "0xA19C94", VA = "0xA19C94")]
	public GameObject GetSymbolByName(string id)
	{
		return null;
	}

	[Token(Token = "0x60011CF")]
	[Address(RVA = "0xA198E4", Offset = "0xA198E4", VA = "0xA198E4")]
	public bool TryGetSymbolByName(string id, out GameObject foundObject)
	{
		return default;
	}

	[Token(Token = "0x60011D0")]
	[Address(RVA = "0xA19DF8", Offset = "0xA19DF8", VA = "0xA19DF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F0B0", Offset = "0x82F0B0")]
	private static int _003CInitReels_003Em__0(Reel x, Reel y)
	{
		return default;
	}
}
