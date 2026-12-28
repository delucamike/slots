using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F9")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82F9A4", Offset = "0x82F9A4")]
public class SkyboxFreeSpinIntroReplacementHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000C19")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FA88", Offset = "0x82FA88")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C9A")]
		[FieldOffset(Offset = "0x10")]
		internal SkyboxFreeSpinIntroReplacementHandler _0024this;

		[Token(Token = "0x4003C9B")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003C9C")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C9D")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B17")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050D0")]
			[Address(RVA = "0x1884034", Offset = "0x1884034", VA = "0x1884034", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B18")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050D1")]
			[Address(RVA = "0x188403C", Offset = "0x188403C", VA = "0x188403C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050CE")]
		[Address(RVA = "0x18832B0", Offset = "0x18832B0", VA = "0x18832B0")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60050CF")]
		[Address(RVA = "0x1883D14", Offset = "0x1883D14", VA = "0x1883D14", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050D2")]
		[Address(RVA = "0x1884044", Offset = "0x1884044", VA = "0x1884044", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050D3")]
		[Address(RVA = "0x1884048", Offset = "0x1884048", VA = "0x1884048", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C1A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FAE8", Offset = "0x82FAE8")]
	private sealed class _003CWaitForIntroEnd_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C9E")]
		[FieldOffset(Offset = "0x10")]
		internal Animator anim;

		[Token(Token = "0x4003C9F")]
		[FieldOffset(Offset = "0x18")]
		internal GameObject go;

		[Token(Token = "0x4003CA0")]
		[FieldOffset(Offset = "0x20")]
		internal CellController cc;

		[Token(Token = "0x4003CA1")]
		[FieldOffset(Offset = "0x28")]
		internal SkyboxFreeSpinIntroReplacementHandler _0024this;

		[Token(Token = "0x4003CA2")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003CA3")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CA4")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000B19")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050D6")]
			[Address(RVA = "0x18841FC", Offset = "0x18841FC", VA = "0x18841FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B1A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050D7")]
			[Address(RVA = "0x1884204", Offset = "0x1884204", VA = "0x1884204", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050D4")]
		[Address(RVA = "0x1883B94", Offset = "0x1883B94", VA = "0x1883B94")]
		[DebuggerHidden]
		public _003CWaitForIntroEnd_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60050D5")]
		[Address(RVA = "0x18840AC", Offset = "0x18840AC", VA = "0x18840AC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050D8")]
		[Address(RVA = "0x188420C", Offset = "0x188420C", VA = "0x188420C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050D9")]
		[Address(RVA = "0x1884220", Offset = "0x1884220", VA = "0x1884220", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400117C")]
	private const string _kHit = "Hit";

	[Token(Token = "0x400117D")]
	[FieldOffset(Offset = "0x18")]
	public GameObject SceneSymbolPrefab;

	[Token(Token = "0x400117E")]
	[FieldOffset(Offset = "0x20")]
	public string IntroAnimEndStateName;

	[Token(Token = "0x400117F")]
	[FieldOffset(Offset = "0x28")]
	public string SymbolToAnimate;

	[Token(Token = "0x4001180")]
	[FieldOffset(Offset = "0x30")]
	public string ReplacementSymbolId;

	[Token(Token = "0x4001181")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x82FA08", Offset = "0x82FA08")]
	public float AnimatedSymbolDensity;

	[Token(Token = "0x4001182")]
	[FieldOffset(Offset = "0x3C")]
	private float _animatedSymbolAccumulator;

	[Token(Token = "0x4001183")]
	[FieldOffset(Offset = "0x40")]
	[SortingLayer]
	[SerializeField]
	private int _symbolLayer;

	[Token(Token = "0x4001184")]
	[FieldOffset(Offset = "0x48")]
	private SpinController _spinController;

	[Token(Token = "0x4001185")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Reel[] _reels;

	[Token(Token = "0x4001186")]
	[FieldOffset(Offset = "0x58")]
	private bool _hasAlreadyPlayed;

	[Token(Token = "0x4001187")]
	[FieldOffset(Offset = "0x60")]
	private Stack<GameObject> _prefabPool;

	[Token(Token = "0x4001188")]
	[FieldOffset(Offset = "0x68")]
	private SkyboxFreeSpinIntroWaitingHandler _waitingHandler;

	[Token(Token = "0x600124C")]
	[Address(RVA = "0x1882CC4", Offset = "0x1882CC4", VA = "0x1882CC4")]
	public SkyboxFreeSpinIntroReplacementHandler()
	{
	}

	[Token(Token = "0x600124D")]
	[Address(RVA = "0x1882D6C", Offset = "0x1882D6C", VA = "0x1882D6C")]
	private void Awake()
	{
	}

	[Token(Token = "0x600124E")]
	[Address(RVA = "0x1882E08", Offset = "0x1882E08", VA = "0x1882E08", Slot = "6")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x600124F")]
	[Address(RVA = "0x1883064", Offset = "0x1883064", VA = "0x1883064", Slot = "7")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001250")]
	[Address(RVA = "0x1883244", Offset = "0x1883244", VA = "0x1883244", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001251")]
	[Address(RVA = "0x18832B8", Offset = "0x18832B8", VA = "0x18832B8")]
	private void OnAnimEnded()
	{
	}

	[Token(Token = "0x6001252")]
	[Address(RVA = "0x1883458", Offset = "0x1883458", VA = "0x1883458")]
	private void OnCellSwapInHandler(CellController cc)
	{
	}

	[Token(Token = "0x6001253")]
	[Address(RVA = "0x1883754", Offset = "0x1883754", VA = "0x1883754")]
	private GameObject UnpoolPrefab()
	{
		return null;
	}

	[Token(Token = "0x6001254")]
	[Address(RVA = "0x1883A74", Offset = "0x1883A74", VA = "0x1883A74")]
	private void PoolPrefab(GameObject go)
	{
	}

	[Token(Token = "0x6001255")]
	[Address(RVA = "0x18839BC", Offset = "0x18839BC", VA = "0x18839BC")]
	[DebuggerHidden]
	private IEnumerator WaitForIntroEnd(Animator anim, GameObject go, CellController cc)
	{
		return null;
	}

	[Token(Token = "0x6001256")]
	[Address(RVA = "0x1883B9C", Offset = "0x1883B9C", VA = "0x1883B9C")]
	private void OnCellSwapOutHandler(CellController cc)
	{
	}

	[Token(Token = "0x6001257")]
	[Address(RVA = "0x1883D0C", Offset = "0x1883D0C", VA = "0x1883D0C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
