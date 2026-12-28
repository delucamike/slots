using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000415")]
public class CollectionsPanel : BaseTemplatePanel, IPointerClickHandler, IEventSystemHandler
{
	[Token(Token = "0x2000D02")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839E40", Offset = "0x839E40")]
	private sealed class _003CUnlockPiece_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400410F")]
		[FieldOffset(Offset = "0x10")]
		internal string slotId;

		[Token(Token = "0x4004110")]
		[FieldOffset(Offset = "0x18")]
		internal List<int> _003CnewPieces_003E__0;

		[Token(Token = "0x4004111")]
		[FieldOffset(Offset = "0x20")]
		internal int pieceIndex;

		[Token(Token = "0x4004112")]
		[FieldOffset(Offset = "0x24")]
		internal float _003CslotProgression_003E__0;

		[Token(Token = "0x4004113")]
		[FieldOffset(Offset = "0x28")]
		internal bool _003CisPuzzleCompleted_003E__0;

		[Token(Token = "0x4004114")]
		[FieldOffset(Offset = "0x2C")]
		internal int _003CcompletedTier_003E__1;

		[Token(Token = "0x4004115")]
		[FieldOffset(Offset = "0x30")]
		internal float _003Cdelay_003E__0;

		[Token(Token = "0x4004116")]
		[FieldOffset(Offset = "0x38")]
		internal CollectionsPanel _0024this;

		[Token(Token = "0x4004117")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4004118")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4004119")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000C43")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005526")]
			[Address(RVA = "0x941910", Offset = "0x941910", VA = "0x941910", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C44")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005527")]
			[Address(RVA = "0x941918", Offset = "0x941918", VA = "0x941918", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005524")]
		[Address(RVA = "0x940D44", Offset = "0x940D44", VA = "0x940D44")]
		[DebuggerHidden]
		public _003CUnlockPiece_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005525")]
		[Address(RVA = "0x9410C0", Offset = "0x9410C0", VA = "0x9410C0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005528")]
		[Address(RVA = "0x941920", Offset = "0x941920", VA = "0x941920", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005529")]
		[Address(RVA = "0x941934", Offset = "0x941934", VA = "0x941934", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600552A")]
		[Address(RVA = "0x941998", Offset = "0x941998", VA = "0x941998")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D03")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839EA0", Offset = "0x839EA0")]
	private sealed class _003CCompletePuzzle_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400411A")]
		[FieldOffset(Offset = "0x10")]
		internal int completedTier;

		[Token(Token = "0x400411B")]
		[FieldOffset(Offset = "0x18")]
		internal CollectionsPanel _0024this;

		[Token(Token = "0x400411C")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400411D")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400411E")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C45")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600552D")]
			[Address(RVA = "0x941038", Offset = "0x941038", VA = "0x941038", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C46")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600552E")]
			[Address(RVA = "0x941040", Offset = "0x941040", VA = "0x941040", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600552B")]
		[Address(RVA = "0x940DD8", Offset = "0x940DD8", VA = "0x940DD8")]
		[DebuggerHidden]
		public _003CCompletePuzzle_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600552C")]
		[Address(RVA = "0x940DE8", Offset = "0x940DE8", VA = "0x940DE8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600552F")]
		[Address(RVA = "0x941048", Offset = "0x941048", VA = "0x941048", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005530")]
		[Address(RVA = "0x94105C", Offset = "0x94105C", VA = "0x94105C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400185B")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private CollectionsController _uiController;

	[Token(Token = "0x400185C")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _topBar;

	[Token(Token = "0x400185D")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _background;

	[Token(Token = "0x400185E")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private GameObject _opacityLayer;

	[Token(Token = "0x400185F")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private ScrollRect _scrollRect;

	[Token(Token = "0x4001860")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private float _skipDelayUnlock;

	[Token(Token = "0x4001861")]
	private const string _kSlotHUDHiddenTrigger = "Hidden";

	[Token(Token = "0x4001862")]
	private const string _kNewPuzzlePieceTrigger = "NewPuzzlePiece";

	[Token(Token = "0x4001863")]
	private const string _kPuzzleCompletedForTierTrigger = "PuzzleComplete_Tier{0}";

	[Token(Token = "0x4001864")]
	private const string _kPuzzleIdleStateName = "Collection_Idle";

	[Token(Token = "0x4001865")]
	private const string _kCollectionIdleStateName = "Collection_Idle";

	[Token(Token = "0x4001866")]
	private const string _kCollectionIntroStateName = "Collections_Intro";

	[Token(Token = "0x4001867")]
	[FieldOffset(Offset = "0xF4")]
	private int _collectionIdleStateHash;

	[Token(Token = "0x4001868")]
	[FieldOffset(Offset = "0xF8")]
	private string _currentSlotId;

	[Token(Token = "0x4001869")]
	[FieldOffset(Offset = "0x100")]
	private bool _continue;

	[Token(Token = "0x400186A")]
	[FieldOffset(Offset = "0x101")]
	private bool _skipUnlockSequence;

	[Token(Token = "0x400186B")]
	[FieldOffset(Offset = "0x108")]
	private Animator _animator;

	[Token(Token = "0x400186C")]
	[FieldOffset(Offset = "0x110")]
	private TieredCollectionsData _collectionsData;

	[Token(Token = "0x400186D")]
	[FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839DE4", Offset = "0x839DE4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x839DE4", Offset = "0x839DE4")]
	private Action m_OnClosed;

	[Token(Token = "0x400186E")]
	[FieldOffset(Offset = "0x120")]
	public UnityEvent OnPieceUnlocked;

	[Token(Token = "0x17000275")]
	private TieredCollectionsData CollectionsData
	{
		[Token(Token = "0x6001947")]
		[Address(RVA = "0x94041C", Offset = "0x94041C", VA = "0x94041C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000B2")]
	public event Action OnClosed
	{
		[Token(Token = "0x6001948")]
		[Address(RVA = "0x9404FC", Offset = "0x9404FC", VA = "0x9404FC")]
		add
		{
		}
		[Token(Token = "0x6001949")]
		[Address(RVA = "0x9405E8", Offset = "0x9405E8", VA = "0x9405E8")]
		remove
		{
		}
	}

	[Token(Token = "0x6001946")]
	[Address(RVA = "0x94040C", Offset = "0x94040C", VA = "0x94040C")]
	public CollectionsPanel()
	{
	}

	[Token(Token = "0x600194A")]
	[Address(RVA = "0x9406D4", Offset = "0x9406D4", VA = "0x9406D4", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x600194B")]
	[Address(RVA = "0x9407E0", Offset = "0x9407E0", VA = "0x9407E0", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x600194C")]
	[Address(RVA = "0x9408F8", Offset = "0x9408F8", VA = "0x9408F8", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600194D")]
	[Address(RVA = "0x9409DC", Offset = "0x9409DC", VA = "0x9409DC")]
	public void Initialize(bool isUnlockSequence)
	{
	}

	[Token(Token = "0x600194E")]
	[Address(RVA = "0x940A8C", Offset = "0x940A8C", VA = "0x940A8C")]
	public void OnPlayPressed()
	{
	}

	[Token(Token = "0x600194F")]
	[Address(RVA = "0x940BA8", Offset = "0x940BA8", VA = "0x940BA8")]
	public void OnContinuePressed()
	{
	}

	[Token(Token = "0x6001950")]
	[Address(RVA = "0x940BB4", Offset = "0x940BB4", VA = "0x940BB4")]
	public void ShowCoinsVFX()
	{
	}

	[Token(Token = "0x6001951")]
	[Address(RVA = "0x940BEC", Offset = "0x940BEC", VA = "0x940BEC")]
	public void OnClosePressed()
	{
	}

	[Token(Token = "0x6001952")]
	[Address(RVA = "0x9406F0", Offset = "0x9406F0", VA = "0x9406F0")]
	public void SkipUnlockSequenceOrClose(bool canClose)
	{
	}

	[Token(Token = "0x6001953")]
	[Address(RVA = "0x940CA4", Offset = "0x940CA4", VA = "0x940CA4")]
	[DebuggerHidden]
	public IEnumerator UnlockPiece(string slotId, int pieceIndex)
	{
		return null;
	}

	[Token(Token = "0x6001954")]
	[Address(RVA = "0x940D4C", Offset = "0x940D4C", VA = "0x940D4C")]
	[DebuggerHidden]
	public IEnumerator CompletePuzzle(int completedTier)
	{
		return null;
	}

	[Token(Token = "0x6001955")]
	[Address(RVA = "0x940DE0", Offset = "0x940DE0", VA = "0x940DE0", Slot = "20")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}
}
