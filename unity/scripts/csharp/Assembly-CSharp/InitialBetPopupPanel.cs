using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000431")]
public class InitialBetPopupPanel : BasePanel<InitialBetPopupPanel>
{
	[Serializable]
	[Token(Token = "0x2000432")]
	public class MetaFeatureVisual
	{
		[Token(Token = "0x400193C")]
		[FieldOffset(Offset = "0x10")]
		public MetaFeature.Type MetaFeatureType;

		[Token(Token = "0x400193D")]
		[FieldOffset(Offset = "0x18")]
		public GameObject Widget;

		[Token(Token = "0x400193E")]
		[FieldOffset(Offset = "0x20")]
		public Color RibbonColor;

		[Token(Token = "0x400193F")]
		[FieldOffset(Offset = "0x30")]
		public MetaFeatureStatus Status;

		[Token(Token = "0x4001940")]
		[FieldOffset(Offset = "0x38")]
		public string LocalizationKey;

		[Token(Token = "0x6001A24")]
		[Address(RVA = "0x8FD7C4", Offset = "0x8FD7C4", VA = "0x8FD7C4")]
		public MetaFeatureVisual()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000433")]
	public class BetVisual
	{
		[Token(Token = "0x4001941")]
		[FieldOffset(Offset = "0x10")]
		public Text BetAmount;

		[Token(Token = "0x4001942")]
		[FieldOffset(Offset = "0x18")]
		public Transform BetObject;

		[Token(Token = "0x4001943")]
		[FieldOffset(Offset = "0x20")]
		public GameObject LockIcon;

		[NonSerialized]
		[Token(Token = "0x4001944")]
		[FieldOffset(Offset = "0x28")]
		public long BetValue;

		[NonSerialized]
		[Token(Token = "0x4001945")]
		[FieldOffset(Offset = "0x30")]
		public LockedBet LockedBet;

		[Token(Token = "0x6001A25")]
		[Address(RVA = "0x8FD7BC", Offset = "0x8FD7BC", VA = "0x8FD7BC")]
		public BetVisual()
		{
		}
	}

	[Token(Token = "0x2000D1F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B170", Offset = "0x83B170")]
	private sealed class _003CPlaceBetSelector_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400419B")]
		[FieldOffset(Offset = "0x10")]
		internal long bet;

		[Token(Token = "0x400419C")]
		[FieldOffset(Offset = "0x18")]
		internal InitialBetPopupPanel _0024this;

		[Token(Token = "0x400419D")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400419E")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400419F")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C6B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055B1")]
			[Address(RVA = "0x8FD6FC", Offset = "0x8FD6FC", VA = "0x8FD6FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C6C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055B2")]
			[Address(RVA = "0x8FD704", Offset = "0x8FD704", VA = "0x8FD704", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055AF")]
		[Address(RVA = "0x8FCD88", Offset = "0x8FCD88", VA = "0x8FCD88")]
		[DebuggerHidden]
		public _003CPlaceBetSelector_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055B0")]
		[Address(RVA = "0x8FD61C", Offset = "0x8FD61C", VA = "0x8FD61C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055B3")]
		[Address(RVA = "0x8FD70C", Offset = "0x8FD70C", VA = "0x8FD70C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055B4")]
		[Address(RVA = "0x8FD720", Offset = "0x8FD720", VA = "0x8FD720", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D21")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B1E0", Offset = "0x83B1E0")]
	private sealed class _003CCloseAndDismiss_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041A1")]
		[FieldOffset(Offset = "0x10")]
		internal InitialBetPopupPanel _0024this;

		[Token(Token = "0x40041A2")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40041A3")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40041A4")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C6D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055B9")]
			[Address(RVA = "0x8FD1C0", Offset = "0x8FD1C0", VA = "0x8FD1C0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C6E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055BA")]
			[Address(RVA = "0x8FD1C8", Offset = "0x8FD1C8", VA = "0x8FD1C8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055B7")]
		[Address(RVA = "0x8FCF98", Offset = "0x8FCF98", VA = "0x8FCF98")]
		[DebuggerHidden]
		public _003CCloseAndDismiss_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60055B8")]
		[Address(RVA = "0x8FD000", Offset = "0x8FD000", VA = "0x8FD000", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055BB")]
		[Address(RVA = "0x8FD1D0", Offset = "0x8FD1D0", VA = "0x8FD1D0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055BC")]
		[Address(RVA = "0x8FD1E4", Offset = "0x8FD1E4", VA = "0x8FD1E4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D22")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B240", Offset = "0x83B240")]
	private sealed class _003CCloseAndSave_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041A5")]
		[FieldOffset(Offset = "0x10")]
		internal long bet;

		[Token(Token = "0x40041A6")]
		[FieldOffset(Offset = "0x18")]
		internal InitialBetPopupPanel _0024this;

		[Token(Token = "0x40041A7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40041A8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40041A9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C6F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055BF")]
			[Address(RVA = "0x8FD524", Offset = "0x8FD524", VA = "0x8FD524", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C70")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055C0")]
			[Address(RVA = "0x8FD52C", Offset = "0x8FD52C", VA = "0x8FD52C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055BD")]
		[Address(RVA = "0x8FCFA0", Offset = "0x8FCFA0", VA = "0x8FCFA0")]
		[DebuggerHidden]
		public _003CCloseAndSave_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60055BE")]
		[Address(RVA = "0x8FD248", Offset = "0x8FD248", VA = "0x8FD248", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055C1")]
		[Address(RVA = "0x8FD534", Offset = "0x8FD534", VA = "0x8FD534", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055C2")]
		[Address(RVA = "0x8FD548", Offset = "0x8FD548", VA = "0x8FD548", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001919")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x83AD0C", Offset = "0x83AD0C")]
	[SerializeField]
	private MetaFeatureVisual[] _metaFeatures;

	[Token(Token = "0x400191A")]
	[FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83AD48", Offset = "0x83AD48")]
	[SerializeField]
	private BetVisual[] _betsVisuals;

	[Token(Token = "0x400191B")]
	[FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83AD94", Offset = "0x83AD94")]
	[SerializeField]
	private Image _ribbon;

	[Token(Token = "0x400191C")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private BetSelector _betSelector;

	[Token(Token = "0x400191D")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _closeButton;

	[Token(Token = "0x400191E")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private VerticalLayoutGroup _betsGrid;

	[Token(Token = "0x400191F")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _widgetContainer;

	[Token(Token = "0x4001920")]
	[FieldOffset(Offset = "0xE0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83AE20", Offset = "0x83AE20")]
	[SerializeField]
	private Color _qualifyingBetTextColor;

	[Token(Token = "0x4001921")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Color _nonQualifyingBetTextColor;

	[Token(Token = "0x4001922")]
	[FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83AE7C", Offset = "0x83AE7C")]
	[SerializeField]
	private Text _minimumBetText;

	[Token(Token = "0x4001923")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private int _minimumBetTextSize;

	[Token(Token = "0x4001924")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	[ReadOnly]
	private string _minimumBetTextFormat;

	[Token(Token = "0x4001925")]
	[FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83AF10", Offset = "0x83AF10")]
	[SerializeField]
	private float _betGridElementHeight;

	[Token(Token = "0x4001926")]
	[FieldOffset(Offset = "0x120")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83AF5C", Offset = "0x83AF5C")]
	[SerializeField]
	[ReadOnly]
	private string _outWidgetTrigger;

	[Token(Token = "0x4001927")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[ReadOnly]
	private string _outPanelTrigger;

	[Token(Token = "0x4001928")]
	[FieldOffset(Offset = "0x130")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83AFF0", Offset = "0x83AFF0")]
	[SerializeField]
	[ReadOnly]
	private string _minimumBetLocalizationKey;

	[Token(Token = "0x4001929")]
	[FieldOffset(Offset = "0x138")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B04C", Offset = "0x83B04C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B04C", Offset = "0x83B04C")]
	private Action<long> m_OnBetPressed;

	[Token(Token = "0x400192A")]
	[FieldOffset(Offset = "0x140")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B088", Offset = "0x83B088")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B088", Offset = "0x83B088")]
	private Action<long> m_OnBetChosen;

	[Token(Token = "0x400192B")]
	[FieldOffset(Offset = "0x148")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B0C4", Offset = "0x83B0C4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B0C4", Offset = "0x83B0C4")]
	private Action m_OnBetChoiceCanceled;

	[Token(Token = "0x400192C")]
	private const int _kMinimumQualifyingBets = 2;

	[Token(Token = "0x400192D")]
	private const string _kHiddenStateName = "Hidden";

	[Token(Token = "0x400192E")]
	private const string _kIdleStateName = "Idle";

	[Token(Token = "0x400192F")]
	[FieldOffset(Offset = "0x150")]
	private bool _openedByPlayer;

	[Token(Token = "0x4001930")]
	[FieldOffset(Offset = "0x154")]
	private int _hiddenStateHash;

	[Token(Token = "0x4001931")]
	[FieldOffset(Offset = "0x158")]
	private long _qualifyingBet;

	[Token(Token = "0x4001932")]
	[FieldOffset(Offset = "0x160")]
	private long _maxBet;

	[Token(Token = "0x4001933")]
	[FieldOffset(Offset = "0x168")]
	private long _firstQualifyingBet;

	[Token(Token = "0x4001934")]
	[FieldOffset(Offset = "0x170")]
	private BetVisual _selectedBet;

	[Token(Token = "0x4001935")]
	[FieldOffset(Offset = "0x178")]
	private MetaFeatureVisual _activatedMetaFeature;

	[Token(Token = "0x4001936")]
	[FieldOffset(Offset = "0x180")]
	private Animator _widgetAnimator;

	[Token(Token = "0x4001937")]
	[FieldOffset(Offset = "0x188")]
	private Animator _animator;

	[Token(Token = "0x4001938")]
	[FieldOffset(Offset = "0x190")]
	private bool _betSelected;

	[Token(Token = "0x4001939")]
	[FieldOffset(Offset = "0x198")]
	private SimpleRoutine _closeSaveRoutine;

	[Token(Token = "0x400193A")]
	[FieldOffset(Offset = "0x1A0")]
	private KeyboardMapping _keyboardMapping;

	[Token(Token = "0x400193B")]
	[FieldOffset(Offset = "0x1A8")]
	private KeyboardManager.Action _backAction;

	[Token(Token = "0x140000B7")]
	public event Action<long> OnBetPressed
	{
		[Token(Token = "0x6001A06")]
		[Address(RVA = "0x8FB1F8", Offset = "0x8FB1F8", VA = "0x8FB1F8")]
		add
		{
		}
		[Token(Token = "0x6001A07")]
		[Address(RVA = "0x8FB2E4", Offset = "0x8FB2E4", VA = "0x8FB2E4")]
		remove
		{
		}
	}

	[Token(Token = "0x140000B8")]
	public event Action<long> OnBetChosen
	{
		[Token(Token = "0x6001A08")]
		[Address(RVA = "0x8FB3D0", Offset = "0x8FB3D0", VA = "0x8FB3D0")]
		add
		{
		}
		[Token(Token = "0x6001A09")]
		[Address(RVA = "0x8FB4BC", Offset = "0x8FB4BC", VA = "0x8FB4BC")]
		remove
		{
		}
	}

	[Token(Token = "0x140000B9")]
	public event Action OnBetChoiceCanceled
	{
		[Token(Token = "0x6001A0A")]
		[Address(RVA = "0x8FB5A8", Offset = "0x8FB5A8", VA = "0x8FB5A8")]
		add
		{
		}
		[Token(Token = "0x6001A0B")]
		[Address(RVA = "0x8FB694", Offset = "0x8FB694", VA = "0x8FB694")]
		remove
		{
		}
	}

	[Token(Token = "0x6001A05")]
	[Address(RVA = "0x8FB160", Offset = "0x8FB160", VA = "0x8FB160")]
	public InitialBetPopupPanel()
	{
	}

	[Token(Token = "0x6001A0C")]
	[Address(RVA = "0x8FB780", Offset = "0x8FB780", VA = "0x8FB780", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001A0D")]
	[Address(RVA = "0x8FB89C", Offset = "0x8FB89C", VA = "0x8FB89C", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001A0E")]
	[Address(RVA = "0x8FBAF0", Offset = "0x8FBAF0", VA = "0x8FBAF0")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6001A0F")]
	[Address(RVA = "0x8FBB90", Offset = "0x8FBB90", VA = "0x8FBB90", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001A10")]
	[Address(RVA = "0x8FBCB8", Offset = "0x8FBCB8", VA = "0x8FBCB8")]
	public void Initialize(bool openedByPlayer)
	{
	}

	[Token(Token = "0x6001A11")]
	[Address(RVA = "0x8FBCC4", Offset = "0x8FBCC4", VA = "0x8FBCC4")]
	public void ActivateWidget(MetaFeature.Type metaFeature)
	{
	}

	[Token(Token = "0x6001A12")]
	[Address(RVA = "0x8FBE24", Offset = "0x8FBE24", VA = "0x8FBE24")]
	public void SetupBets(List<long> sortedBets, List<long> availableBets, long qualifyingBet)
	{
	}

	[Token(Token = "0x6001A13")]
	[Address(RVA = "0x8FC340", Offset = "0x8FC340", VA = "0x8FC340")]
	public void SetMinimumAndMaximumQualifyingBets(long minimumQualifyingBet, long maximumQualifyingBet)
	{
	}

	[Token(Token = "0x6001A14")]
	[Address(RVA = "0x8FC684", Offset = "0x8FC684", VA = "0x8FC684")]
	public void ShowBetSelectorOnFirstQualifyingBet()
	{
	}

	[Token(Token = "0x6001A15")]
	[Address(RVA = "0x8FC828", Offset = "0x8FC828", VA = "0x8FC828")]
	public void TryShowBetSelector(long bet)
	{
	}

	[Token(Token = "0x6001A16")]
	[Address(RVA = "0x8FC8B8", Offset = "0x8FC8B8", VA = "0x8FC8B8")]
	public void ShowCloseButton(bool show)
	{
	}

	[Token(Token = "0x6001A17")]
	[Address(RVA = "0x8FC8EC", Offset = "0x8FC8EC", VA = "0x8FC8EC")]
	public GameObject GetMetaFeatureWidget(MetaFeature.Type metaFeatureType)
	{
		return null;
	}

	[Token(Token = "0x6001A18")]
	[Address(RVA = "0x8FC9D0", Offset = "0x8FC9D0", VA = "0x8FC9D0")]
	public void OnBetClicked(int betIndex)
	{
	}

	[Token(Token = "0x6001A19")]
	[Address(RVA = "0x8FCA94", Offset = "0x8FCA94", VA = "0x8FCA94")]
	public void TryChooseBet(long bet, int levelUnlock)
	{
	}

	[Token(Token = "0x6001A1A")]
	[Address(RVA = "0x8FB7A0", Offset = "0x8FB7A0", VA = "0x8FB7A0")]
	public void OnCancelClicked()
	{
	}

	[Token(Token = "0x6001A1B")]
	[Address(RVA = "0x8FC134", Offset = "0x8FC134", VA = "0x8FC134")]
	private uint GetAvailableBetsCount(List<long> sortedBets, List<long> availableBets)
	{
		return default;
	}

	[Token(Token = "0x6001A1C")]
	[Address(RVA = "0x8FC53C", Offset = "0x8FC53C", VA = "0x8FC53C")]
	private string GetFormattedQualifyingBetString(long qualifyingBet)
	{
		return null;
	}

	[Token(Token = "0x6001A1D")]
	[Address(RVA = "0x8FC79C", Offset = "0x8FC79C", VA = "0x8FC79C")]
	[DebuggerHidden]
	private IEnumerator PlaceBetSelector(long bet)
	{
		return null;
	}

	[Token(Token = "0x6001A1E")]
	[Address(RVA = "0x8FC23C", Offset = "0x8FC23C", VA = "0x8FC23C")]
	private void SetRibbonHeight(uint nbQualifyingBets)
	{
	}

	[Token(Token = "0x6001A1F")]
	[Address(RVA = "0x8FCD90", Offset = "0x8FCD90", VA = "0x8FCD90")]
	private void MoveBetSelector(long bet)
	{
	}

	[Token(Token = "0x6001A20")]
	[Address(RVA = "0x8FCD1C", Offset = "0x8FCD1C", VA = "0x8FCD1C")]
	[DebuggerHidden]
	private IEnumerator CloseAndDismiss()
	{
		return null;
	}

	[Token(Token = "0x6001A21")]
	[Address(RVA = "0x8FCC90", Offset = "0x8FCC90", VA = "0x8FCC90")]
	[DebuggerHidden]
	private IEnumerator CloseAndSave(long bet)
	{
		return null;
	}

	[Token(Token = "0x6001A22")]
	[Address(RVA = "0x8FCFA8", Offset = "0x8FCFA8", VA = "0x8FCFA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B130", Offset = "0x83B130")]
	private void _003CAwake_003Em__0()
	{
	}

	[Token(Token = "0x6001A23")]
	[Address(RVA = "0x8FCFB4", Offset = "0x8FCFB4", VA = "0x8FCFB4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B140", Offset = "0x83B140")]
	private bool _003CShowBetSelectorOnFirstQualifyingBet_003Em__1(BetVisual b)
	{
		return default;
	}
}
