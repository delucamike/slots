using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000338")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x833288", Offset = "0x833288")]
public class WildBurstHandler : MonoBehaviour, IStartSpinHandler, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000C8A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833568", Offset = "0x833568")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E74")]
		[FieldOffset(Offset = "0x10")]
		internal WildBurstHandler _0024this;

		[Token(Token = "0x4003E75")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003E76")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E77")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B9D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052D2")]
			[Address(RVA = "0x9E2E80", Offset = "0x9E2E80", VA = "0x9E2E80", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B9E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052D3")]
			[Address(RVA = "0x9E2E88", Offset = "0x9E2E88", VA = "0x9E2E88", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052D0")]
		[Address(RVA = "0x9E11EC", Offset = "0x9E11EC", VA = "0x9E11EC")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60052D1")]
		[Address(RVA = "0x9E2A28", Offset = "0x9E2A28", VA = "0x9E2A28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052D4")]
		[Address(RVA = "0x9E2E90", Offset = "0x9E2E90", VA = "0x9E2E90", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052D5")]
		[Address(RVA = "0x9E2EA4", Offset = "0x9E2EA4", VA = "0x9E2EA4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C8B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8335C8", Offset = "0x8335C8")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E78")]
		[FieldOffset(Offset = "0x10")]
		internal Pick _003Cpick_003E__0;

		[Token(Token = "0x4003E79")]
		[FieldOffset(Offset = "0x18")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003E7A")]
		[FieldOffset(Offset = "0x20")]
		internal WildBurstHandler _0024this;

		[Token(Token = "0x4003E7B")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003E7C")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E7D")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000B9F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052D8")]
			[Address(RVA = "0x9E2368", Offset = "0x9E2368", VA = "0x9E2368", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BA0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052D9")]
			[Address(RVA = "0x9E2370", Offset = "0x9E2370", VA = "0x9E2370", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052D6")]
		[Address(RVA = "0x9E1280", Offset = "0x9E1280", VA = "0x9E1280")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60052D7")]
		[Address(RVA = "0x9E1E14", Offset = "0x9E1E14", VA = "0x9E1E14", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052DA")]
		[Address(RVA = "0x9E2378", Offset = "0x9E2378", VA = "0x9E2378", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052DB")]
		[Address(RVA = "0x9E238C", Offset = "0x9E238C", VA = "0x9E238C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C8C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833628", Offset = "0x833628")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E7E")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x4003E7F")]
		[FieldOffset(Offset = "0x18")]
		internal List<PopulationEntry>.Enumerator _0024locvar0;

		[Token(Token = "0x4003E80")]
		[FieldOffset(Offset = "0x30")]
		internal WildBurstHandler _0024this;

		[Token(Token = "0x4003E81")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003E82")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E83")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000BA1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052DE")]
			[Address(RVA = "0x9E29A0", Offset = "0x9E29A0", VA = "0x9E29A0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BA2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052DF")]
			[Address(RVA = "0x9E29A8", Offset = "0x9E29A8", VA = "0x9E29A8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052DC")]
		[Address(RVA = "0x9E1314", Offset = "0x9E1314", VA = "0x9E1314")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60052DD")]
		[Address(RVA = "0x9E23F0", Offset = "0x9E23F0", VA = "0x9E23F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052E0")]
		[Address(RVA = "0x9E29B0", Offset = "0x9E29B0", VA = "0x9E29B0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052E1")]
		[Address(RVA = "0x9E29C4", Offset = "0x9E29C4", VA = "0x9E29C4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C8D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833688", Offset = "0x833688")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E84")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CreelIndex_003E__1;

		[Token(Token = "0x4003E85")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003E86")]
		[FieldOffset(Offset = "0x20")]
		internal PopulationEntry _003Creel_003E__2;

		[Token(Token = "0x4003E87")]
		[FieldOffset(Offset = "0x28")]
		internal List<OutcomeCell>.Enumerator _0024locvar0;

		[Token(Token = "0x4003E88")]
		[FieldOffset(Offset = "0x40")]
		internal OutcomeCell _003CoutcomeCell_003E__3;

		[Token(Token = "0x4003E89")]
		[FieldOffset(Offset = "0x48")]
		internal CellReplacementData _003CreplacementData_003E__4;

		[Token(Token = "0x4003E8A")]
		[FieldOffset(Offset = "0x50")]
		internal CellReplacementData.CellCoordinates _003CcellCords_003E__4;

		[Token(Token = "0x4003E8B")]
		[FieldOffset(Offset = "0x58")]
		internal CellController _003CcellController_003E__4;

		[Token(Token = "0x4003E8C")]
		[FieldOffset(Offset = "0x60")]
		internal Transform _003CvfxTransform_003E__5;

		[Token(Token = "0x4003E8D")]
		[FieldOffset(Offset = "0x68")]
		internal float _003Cspeed_003E__5;

		[Token(Token = "0x4003E8E")]
		[FieldOffset(Offset = "0x70")]
		internal WildBurstItem _003CwildBurstItem_003E__4;

		[Token(Token = "0x4003E8F")]
		[FieldOffset(Offset = "0x78")]
		internal WildBurstHandler _0024this;

		[Token(Token = "0x4003E90")]
		[FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x4003E91")]
		[FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E92")]
		[FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x17000BA3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052E4")]
			[Address(RVA = "0x9E41DC", Offset = "0x9E41DC", VA = "0x9E41DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BA4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052E5")]
			[Address(RVA = "0x9E41E4", Offset = "0x9E41E4", VA = "0x9E41E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052E2")]
		[Address(RVA = "0x9E13A8", Offset = "0x9E13A8", VA = "0x9E13A8")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x60052E3")]
		[Address(RVA = "0x9E2F08", Offset = "0x9E2F08", VA = "0x9E2F08", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052E6")]
		[Address(RVA = "0x9E41EC", Offset = "0x9E41EC", VA = "0x9E41EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052E7")]
		[Address(RVA = "0x9E4270", Offset = "0x9E4270", VA = "0x9E4270", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C8E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8336E8", Offset = "0x8336E8")]
	private sealed class _003CPoolDelayed_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E93")]
		[FieldOffset(Offset = "0x10")]
		internal GameObject vfxGO;

		[Token(Token = "0x4003E94")]
		[FieldOffset(Offset = "0x18")]
		internal float delay;

		[Token(Token = "0x4003E95")]
		[FieldOffset(Offset = "0x20")]
		internal WildBurstHandler _0024this;

		[Token(Token = "0x4003E96")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003E97")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E98")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000BA5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052EA")]
			[Address(RVA = "0x9E43FC", Offset = "0x9E43FC", VA = "0x9E43FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BA6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052EB")]
			[Address(RVA = "0x9E4404", Offset = "0x9E4404", VA = "0x9E4404", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052E8")]
		[Address(RVA = "0x9E1E04", Offset = "0x9E1E04", VA = "0x9E1E04")]
		[DebuggerHidden]
		public _003CPoolDelayed_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x60052E9")]
		[Address(RVA = "0x9E42D4", Offset = "0x9E42D4", VA = "0x9E42D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052EC")]
		[Address(RVA = "0x9E440C", Offset = "0x9E440C", VA = "0x9E440C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052ED")]
		[Address(RVA = "0x9E4420", Offset = "0x9E4420", VA = "0x9E4420", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001331")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _wildBurstPickPaytableSectionName;

	[Token(Token = "0x4001332")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _wildSymbolName;

	[Token(Token = "0x4001333")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83330C", Offset = "0x83330C")]
	private WildBurstTopSymbols _topSymbolsPanel;

	[Token(Token = "0x4001334")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject[] _topLetters;

	[Token(Token = "0x4001335")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject[] _reelLetters;

	[Token(Token = "0x4001336")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x833378", Offset = "0x833378")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x833378", Offset = "0x833378")]
	private GameObject _preBurstVFX;

	[Token(Token = "0x4001337")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x8333E8", Offset = "0x8333E8")]
	private float _preBurstVfxDuration;

	[Token(Token = "0x4001338")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x833434", Offset = "0x833434")]
	private GameObject _wildBurstParticle;

	[Token(Token = "0x4001339")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x833480", Offset = "0x833480")]
	private float _particleDuration;

	[Token(Token = "0x400133A")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x8334CC", Offset = "0x8334CC")]
	private float _particleDestructionDelay;

	[Token(Token = "0x400133B")]
	[FieldOffset(Offset = "0x60")]
	private Transform _dummyTransform;

	[Token(Token = "0x400133C")]
	[FieldOffset(Offset = "0x68")]
	private bool _hasWildBurst;

	[Token(Token = "0x400133D")]
	[FieldOffset(Offset = "0x69")]
	private bool _areReelListenersEnabled;

	[Token(Token = "0x400133E")]
	[FieldOffset(Offset = "0x70")]
	private Stack<GameObject> _vfxStack;

	[Token(Token = "0x400133F")]
	[FieldOffset(Offset = "0x78")]
	private Reel[] _reels;

	[Token(Token = "0x4001340")]
	[FieldOffset(Offset = "0x80")]
	private List<string> _wildMajors;

	[Token(Token = "0x4001341")]
	[FieldOffset(Offset = "0x88")]
	private List<int> _randomStopIndexesPerReel;

	[Token(Token = "0x4001342")]
	[FieldOffset(Offset = "0x90")]
	private Transform _originalReelLettersParent;

	[Token(Token = "0x4001343")]
	[FieldOffset(Offset = "0x98")]
	private PickPaytableSection _wildBurstPickPaytableSection;

	[Token(Token = "0x4001344")]
	[FieldOffset(Offset = "0xA0")]
	private List<WildBurstItem> _activatedSymbolsList;

	[Token(Token = "0x4001345")]
	[FieldOffset(Offset = "0xA8")]
	private List<GameObject>[] _reelLettersPool;

	[Token(Token = "0x4001346")]
	[FieldOffset(Offset = "0xB0")]
	private List<bool> _hasReelLetter;

	[Token(Token = "0x4001347")]
	[FieldOffset(Offset = "0xB8")]
	private Dictionary<OutcomeCell, string> _originalSymbolsPerCell;

	[Token(Token = "0x4001348")]
	[FieldOffset(Offset = "0xC0")]
	private Dictionary<OutcomeCell, CellReplacementData> _replacementDataPerCell;

	[Token(Token = "0x4001349")]
	[FieldOffset(Offset = "0xC8")]
	private Dictionary<CellController, GameObject> _reelLetterPerCell;

	[Token(Token = "0x400134A")]
	private const string kEmptyPickName = "None";

	[Token(Token = "0x400134B")]
	private const float kMinDistanceTreshold = 1f;

	[Token(Token = "0x400134C")]
	private const float kDefaultWildBurstDelay = 1f;

	[Token(Token = "0x400134D")]
	[FieldOffset(Offset = "0xD0")]
	private SpinController _spinController;

	[Token(Token = "0x1700022F")]
	private Transform DummyTransform
	{
		[Token(Token = "0x600143E")]
		[Address(RVA = "0x9E03F4", Offset = "0x9E03F4", VA = "0x9E03F4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600143D")]
	[Address(RVA = "0x9E038C", Offset = "0x9E038C", VA = "0x9E038C")]
	public WildBurstHandler()
	{
	}

	[Token(Token = "0x600143F")]
	[Address(RVA = "0x9E04B0", Offset = "0x9E04B0", VA = "0x9E04B0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001440")]
	[Address(RVA = "0x9E0840", Offset = "0x9E0840", VA = "0x9E0840")]
	private void Start()
	{
	}

	[Token(Token = "0x6001441")]
	[Address(RVA = "0x9E0DCC", Offset = "0x9E0DCC", VA = "0x9E0DCC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001442")]
	[Address(RVA = "0x9E0DD0", Offset = "0x9E0DD0", VA = "0x9E0DD0")]
	private void OnPaytableChange()
	{
	}

	[Token(Token = "0x6001443")]
	[Address(RVA = "0x9E0E74", Offset = "0x9E0E74", VA = "0x9E0E74", Slot = "9")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001444")]
	[Address(RVA = "0x9E0F34", Offset = "0x9E0F34", VA = "0x9E0F34", Slot = "10")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001445")]
	[Address(RVA = "0x9E1180", Offset = "0x9E1180", VA = "0x9E1180", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6001446")]
	[Address(RVA = "0x9E11F4", Offset = "0x9E11F4", VA = "0x9E11F4", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001447")]
	[Address(RVA = "0x9E1288", Offset = "0x9E1288", VA = "0x9E1288", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001448")]
	[Address(RVA = "0x9E131C", Offset = "0x9E131C", VA = "0x9E131C", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001449")]
	[Address(RVA = "0x9E13B0", Offset = "0x9E13B0", VA = "0x9E13B0")]
	private void OnReelStopHandler(int reelIndex)
	{
	}

	[Token(Token = "0x600144A")]
	[Address(RVA = "0x9E073C", Offset = "0x9E073C", VA = "0x9E073C")]
	private void HideAllLetterObjects(GameObject[] letterObjects)
	{
	}

	[Token(Token = "0x600144B")]
	[Address(RVA = "0x9E1474", Offset = "0x9E1474", VA = "0x9E1474")]
	private void OnCellSwapInHandler(CellController cell)
	{
	}

	[Token(Token = "0x600144C")]
	[Address(RVA = "0x9E1A4C", Offset = "0x9E1A4C", VA = "0x9E1A4C")]
	private void OnCellSwapOutHandler(CellController cell)
	{
	}

	[Token(Token = "0x600144D")]
	[Address(RVA = "0x9E19A0", Offset = "0x9E19A0", VA = "0x9E19A0")]
	private void ClearCellLetter(CellController cell)
	{
	}

	[Token(Token = "0x600144E")]
	[Address(RVA = "0x9E08F8", Offset = "0x9E08F8", VA = "0x9E08F8")]
	private void EnableReelListeners(bool shouldEnable)
	{
	}

	[Token(Token = "0x600144F")]
	[Address(RVA = "0x9E0C2C", Offset = "0x9E0C2C", VA = "0x9E0C2C")]
	private void InitializeReelLettersPool()
	{
	}

	[Token(Token = "0x6001450")]
	[Address(RVA = "0x9E1728", Offset = "0x9E1728", VA = "0x9E1728")]
	private GameObject UnpoolReelLetter(int reelIndex)
	{
		return null;
	}

	[Token(Token = "0x6001451")]
	[Address(RVA = "0x9E1AD8", Offset = "0x9E1AD8", VA = "0x9E1AD8")]
	private void PoolReelLetter(GameObject letterGO, int reelIndex)
	{
	}

	[Token(Token = "0x6001452")]
	[Address(RVA = "0x9E0FFC", Offset = "0x9E0FFC", VA = "0x9E0FFC")]
	private void PoolCurrentReelLetters()
	{
	}

	[Token(Token = "0x6001453")]
	[Address(RVA = "0x9E1B70", Offset = "0x9E1B70", VA = "0x9E1B70")]
	private GameObject UnpoolVFX()
	{
		return null;
	}

	[Token(Token = "0x6001454")]
	[Address(RVA = "0x9E1C58", Offset = "0x9E1C58", VA = "0x9E1C58")]
	private void PoolVFX(GameObject vfxGO)
	{
	}

	[Token(Token = "0x6001455")]
	[Address(RVA = "0x9E1D5C", Offset = "0x9E1D5C", VA = "0x9E1D5C")]
	[DebuggerHidden]
	private IEnumerator PoolDelayed(GameObject vfxGO, float delay)
	{
		return null;
	}

	[Token(Token = "0x6001456")]
	[Address(RVA = "0x9E1E0C", Offset = "0x9E1E0C", VA = "0x9E1E0C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
