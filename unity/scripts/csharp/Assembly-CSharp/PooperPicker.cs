using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20002AA")]
public class PooperPicker : BonusGame
{
	[Token(Token = "0x2000BDA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D4C8", Offset = "0x82D4C8")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B52")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B53")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003B54")]
		[FieldOffset(Offset = "0x20")]
		internal PooperPicker _0024this;

		[Token(Token = "0x4003B55")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003B56")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B57")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000ACD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FBB")]
			[Address(RVA = "0x98AB28", Offset = "0x98AB28", VA = "0x98AB28", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ACE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FBC")]
			[Address(RVA = "0x98AB30", Offset = "0x98AB30", VA = "0x98AB30", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FB9")]
		[Address(RVA = "0x988118", Offset = "0x988118", VA = "0x988118")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004FBA")]
		[Address(RVA = "0x98A864", Offset = "0x98A864", VA = "0x98A864", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FBD")]
		[Address(RVA = "0x98AB38", Offset = "0x98AB38", VA = "0x98AB38", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FBE")]
		[Address(RVA = "0x98AB3C", Offset = "0x98AB3C", VA = "0x98AB3C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BDB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D528", Offset = "0x82D528")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B58")]
		[FieldOffset(Offset = "0x10")]
		internal List<Button>.Enumerator _0024locvar0;

		[Token(Token = "0x4003B59")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003B5A")]
		[FieldOffset(Offset = "0x30")]
		internal PooperPicker _0024this;

		[Token(Token = "0x4003B5B")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003B5C")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B5D")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000ACF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FC1")]
			[Address(RVA = "0x989D88", Offset = "0x989D88", VA = "0x989D88", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AD0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FC2")]
			[Address(RVA = "0x989D90", Offset = "0x989D90", VA = "0x989D90", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FBF")]
		[Address(RVA = "0x9881AC", Offset = "0x9881AC", VA = "0x9881AC")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004FC0")]
		[Address(RVA = "0x98982C", Offset = "0x98982C", VA = "0x98982C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FC3")]
		[Address(RVA = "0x989D98", Offset = "0x989D98", VA = "0x989D98", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FC4")]
		[Address(RVA = "0x989DAC", Offset = "0x989DAC", VA = "0x989DAC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BDC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D588", Offset = "0x82D588")]
	private sealed class _003CPickRoutineHandler_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B5E")]
		[FieldOffset(Offset = "0x10")]
		internal SimpleRoutine _003CfirstPickRoutine_003E__1;

		[Token(Token = "0x4003B5F")]
		[FieldOffset(Offset = "0x18")]
		internal PooperPicker _0024this;

		[Token(Token = "0x4003B60")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003B61")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B62")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000AD1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FC7")]
			[Address(RVA = "0x98AD84", Offset = "0x98AD84", VA = "0x98AD84", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AD2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FC8")]
			[Address(RVA = "0x98AD8C", Offset = "0x98AD8C", VA = "0x98AD8C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FC5")]
		[Address(RVA = "0x9891C4", Offset = "0x9891C4", VA = "0x9891C4")]
		[DebuggerHidden]
		public _003CPickRoutineHandler_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004FC6")]
		[Address(RVA = "0x98ABA0", Offset = "0x98ABA0", VA = "0x98ABA0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FC9")]
		[Address(RVA = "0x98AD94", Offset = "0x98AD94", VA = "0x98AD94", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FCA")]
		[Address(RVA = "0x98ADA8", Offset = "0x98ADA8", VA = "0x98ADA8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BDD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D5E8", Offset = "0x82D5E8")]
	private sealed class _003CHandlePick_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B63")]
		[FieldOffset(Offset = "0x10")]
		internal Text _003Clabel_003E__0;

		[Token(Token = "0x4003B64")]
		[FieldOffset(Offset = "0x18")]
		internal Button pickedButton;

		[Token(Token = "0x4003B65")]
		[FieldOffset(Offset = "0x20")]
		internal int _003Cpick_003E__0;

		[Token(Token = "0x4003B66")]
		[FieldOffset(Offset = "0x28")]
		internal string pickType;

		[Token(Token = "0x4003B67")]
		[FieldOffset(Offset = "0x30")]
		internal long _003CoutcomeAmount_003E__1;

		[Token(Token = "0x4003B68")]
		[FieldOffset(Offset = "0x38")]
		internal long winValue;

		[Token(Token = "0x4003B69")]
		[FieldOffset(Offset = "0x40")]
		internal long _003CmultipliedPayout_003E__1;

		[Token(Token = "0x4003B6A")]
		[FieldOffset(Offset = "0x48")]
		internal int pickCount;

		[Token(Token = "0x4003B6B")]
		[FieldOffset(Offset = "0x4C")]
		internal int pickerMultiplier;

		[Token(Token = "0x4003B6C")]
		[FieldOffset(Offset = "0x50")]
		internal long _003CinitialPayout_003E__2;

		[Token(Token = "0x4003B6D")]
		[FieldOffset(Offset = "0x58")]
		internal EventSystem _003CcurrentEventSystem_003E__2;

		[Token(Token = "0x4003B6E")]
		[FieldOffset(Offset = "0x60")]
		internal long _003CfinalPayout_003E__2;

		[Token(Token = "0x4003B6F")]
		[FieldOffset(Offset = "0x68")]
		internal PooperPicker _0024this;

		[Token(Token = "0x4003B70")]
		[FieldOffset(Offset = "0x70")]
		internal object _0024current;

		[Token(Token = "0x4003B71")]
		[FieldOffset(Offset = "0x78")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B72")]
		[FieldOffset(Offset = "0x7C")]
		internal int _0024PC;

		[Token(Token = "0x17000AD3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FCD")]
			[Address(RVA = "0x98A7DC", Offset = "0x98A7DC", VA = "0x98A7DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AD4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FCE")]
			[Address(RVA = "0x98A7E4", Offset = "0x98A7E4", VA = "0x98A7E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FCB")]
		[Address(RVA = "0x9891CC", Offset = "0x9891CC", VA = "0x9891CC")]
		[DebuggerHidden]
		public _003CHandlePick_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004FCC")]
		[Address(RVA = "0x989E50", Offset = "0x989E50", VA = "0x989E50", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FCF")]
		[Address(RVA = "0x98A7EC", Offset = "0x98A7EC", VA = "0x98A7EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FD0")]
		[Address(RVA = "0x98A800", Offset = "0x98A800", VA = "0x98A800", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BDE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D648", Offset = "0x82D648")]
	private sealed class _003CPlayMultiplierAnimation_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B73")]
		[FieldOffset(Offset = "0x10")]
		internal int pickCount;

		[Token(Token = "0x4003B74")]
		[FieldOffset(Offset = "0x18")]
		internal Transform _003CvfxTransform_003E__0;

		[Token(Token = "0x4003B75")]
		[FieldOffset(Offset = "0x20")]
		internal GameObject _003CpreviousMultiplierGO_003E__0;

		[Token(Token = "0x4003B76")]
		[FieldOffset(Offset = "0x28")]
		internal Transform target;

		[Token(Token = "0x4003B77")]
		[FieldOffset(Offset = "0x30")]
		internal float _003Cspeed_003E__0;

		[Token(Token = "0x4003B78")]
		[FieldOffset(Offset = "0x38")]
		internal PooperPicker _0024this;

		[Token(Token = "0x4003B79")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003B7A")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B7B")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000AD5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FD3")]
			[Address(RVA = "0x98B468", Offset = "0x98B468", VA = "0x98B468", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AD6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FD4")]
			[Address(RVA = "0x98B470", Offset = "0x98B470", VA = "0x98B470", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FD1")]
		[Address(RVA = "0x989274", Offset = "0x989274", VA = "0x989274")]
		[DebuggerHidden]
		public _003CPlayMultiplierAnimation_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004FD2")]
		[Address(RVA = "0x98AE0C", Offset = "0x98AE0C", VA = "0x98AE0C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FD5")]
		[Address(RVA = "0x98B478", Offset = "0x98B478", VA = "0x98B478", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FD6")]
		[Address(RVA = "0x98B48C", Offset = "0x98B48C", VA = "0x98B48C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000FCE")]
	[FieldOffset(Offset = "0x90")]
	public UnityEvent OnFirstPick;

	[Token(Token = "0x4000FCF")]
	[FieldOffset(Offset = "0x98")]
	public UnityEvent OnGoodPick;

	[Token(Token = "0x4000FD0")]
	[FieldOffset(Offset = "0xA0")]
	public UnityEvent OnFinalPick;

	[Token(Token = "0x4000FD1")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82D0D8", Offset = "0x82D0D8")]
	private string _mainPickSectionName;

	[Token(Token = "0x4000FD2")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private string _pooperName;

	[Token(Token = "0x4000FD3")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private string _multiplierName;

	[Token(Token = "0x4000FD4")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4000FD5")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private string _pooperAnimBoolName;

	[Token(Token = "0x4000FD6")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private int _maxPicks;

	[Token(Token = "0x4000FD7")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82D174", Offset = "0x82D174")]
	private List<Button> ChoiceButtons;

	[Token(Token = "0x4000FD8")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private GameObject[] MultiplierHighlights;

	[Token(Token = "0x4000FD9")]
	[FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82D1D0", Offset = "0x82D1D0")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82D1D0", Offset = "0x82D1D0")]
	private GameObject _multiplierParticlePrefab;

	[Token(Token = "0x4000FDA")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82D240", Offset = "0x82D240")]
	private float _transitionDuration;

	[Token(Token = "0x4000FDB")]
	[FieldOffset(Offset = "0xF4")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82D28C", Offset = "0x82D28C")]
	private float _postTransitionDelay;

	[Token(Token = "0x4000FDC")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82D2D8", Offset = "0x82D2D8")]
	private float _pooperAnimDelay;

	[Token(Token = "0x4000FDD")]
	[FieldOffset(Offset = "0xFC")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82D324", Offset = "0x82D324")]
	private float _postRevealDelay;

	[Token(Token = "0x4000FDE")]
	[FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82D370", Offset = "0x82D370")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4000FDF")]
	[FieldOffset(Offset = "0x108")]
	[ReadOnly]
	[SerializeField]
	private string _picksLeftLocalizationKey;

	[Token(Token = "0x4000FE0")]
	[FieldOffset(Offset = "0x110")]
	[ReadOnly]
	[SerializeField]
	private string _multiplierLocalizationKey;

	[Token(Token = "0x4000FE1")]
	[FieldOffset(Offset = "0x118")]
	private GameObject _multiplierVFX;

	[Token(Token = "0x4000FE2")]
	[FieldOffset(Offset = "0x120")]
	private Paytable _paytable;

	[Token(Token = "0x4000FE3")]
	[FieldOffset(Offset = "0x128")]
	private BonusGameOutcome _currentOutcome;

	[Token(Token = "0x4000FE4")]
	[FieldOffset(Offset = "0x130")]
	private PickPaytableSection _mainPickSection;

	[Token(Token = "0x4000FE5")]
	[FieldOffset(Offset = "0x138")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000FE6")]
	[FieldOffset(Offset = "0x140")]
	private List<Pick> _gamePicks;

	[Token(Token = "0x4000FE7")]
	[FieldOffset(Offset = "0x148")]
	private GameObject _currentMultiplierGO;

	[Token(Token = "0x4000FE8")]
	[FieldOffset(Offset = "0x150")]
	private List<Button> _remainingButtons;

	[Token(Token = "0x4000FE9")]
	[FieldOffset(Offset = "0x158")]
	private Queue<SimpleRoutine> _pickRoutineQueue;

	[Token(Token = "0x4000FEA")]
	[FieldOffset(Offset = "0x160")]
	private bool _isAutoPlay;

	[Token(Token = "0x4000FEB")]
	[FieldOffset(Offset = "0x161")]
	private bool _hasStartedFirstRoutine;

	[Token(Token = "0x4000FEC")]
	[FieldOffset(Offset = "0x162")]
	private bool _pickCoroutineStarted;

	[Token(Token = "0x4000FED")]
	[FieldOffset(Offset = "0x163")]
	private bool _isPlayingTrailVFX;

	[Token(Token = "0x4000FEE")]
	[FieldOffset(Offset = "0x164")]
	private bool _hasPickedPooper;

	[Token(Token = "0x4000FEF")]
	[FieldOffset(Offset = "0x168")]
	private long _currentBet;

	[Token(Token = "0x4000FF0")]
	[FieldOffset(Offset = "0x170")]
	private bool _isPicking;

	[Token(Token = "0x4000FF1")]
	[FieldOffset(Offset = "0x174")]
	private int _pickCount;

	[Token(Token = "0x4000FF2")]
	[FieldOffset(Offset = "0x178")]
	private int _pickerMultiplier;

	[Token(Token = "0x4000FF3")]
	[FieldOffset(Offset = "0x17C")]
	private int _remainingPicks;

	[Token(Token = "0x4000FF4")]
	private const float kMinDistanceTreshold = 0.5f;

	[Token(Token = "0x4000FF5")]
	[FieldOffset(Offset = "0x180")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82D42C", Offset = "0x82D42C")]
	[SerializeField]
	private float _playVOChance;

	[Token(Token = "0x4000FF6")]
	[FieldOffset(Offset = "0x188")]
	public UnityEvent OnPooperPicked;

	[Token(Token = "0x170001CE")]
	private GameObject MultiplierVFX
	{
		[Token(Token = "0x600109C")]
		[Address(RVA = "0x987FB4", Offset = "0x987FB4", VA = "0x987FB4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600109B")]
	[Address(RVA = "0x987ED8", Offset = "0x987ED8", VA = "0x987ED8")]
	public PooperPicker()
	{
	}

	[Token(Token = "0x600109D")]
	[Address(RVA = "0x98807C", Offset = "0x98807C", VA = "0x98807C", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600109E")]
	[Address(RVA = "0x988120", Offset = "0x988120", VA = "0x988120", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600109F")]
	[Address(RVA = "0x9881B4", Offset = "0x9881B4", VA = "0x9881B4", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x60010A0")]
	[Address(RVA = "0x9881EC", Offset = "0x9881EC", VA = "0x9881EC")]
	private void SetupBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x60010A1")]
	[Address(RVA = "0x9887A0", Offset = "0x9887A0", VA = "0x9887A0")]
	private bool HasInvalidFirstPick(string firstPickName)
	{
		return default;
	}

	[Token(Token = "0x60010A2")]
	[Address(RVA = "0x98889C", Offset = "0x98889C", VA = "0x98889C")]
	private void OnButtonClick(int buttonIndex)
	{
	}

	[Token(Token = "0x60010A3")]
	[Address(RVA = "0x988CE8", Offset = "0x988CE8", VA = "0x988CE8")]
	private bool CanContinuePicking(bool canPick = true)
	{
		return default;
	}

	[Token(Token = "0x60010A4")]
	[Address(RVA = "0x988E14", Offset = "0x988E14", VA = "0x988E14")]
	private void ButtonPressedFeedback(Button pickedButton, string pickType, long winValue, int pickerMultiplier, int pickCount)
	{
	}

	[Token(Token = "0x60010A5")]
	[Address(RVA = "0x989158", Offset = "0x989158", VA = "0x989158")]
	[DebuggerHidden]
	private IEnumerator PickRoutineHandler()
	{
		return null;
	}

	[Token(Token = "0x60010A6")]
	[Address(RVA = "0x988D30", Offset = "0x988D30", VA = "0x988D30")]
	[DebuggerHidden]
	private IEnumerator HandlePick(Button pickedButton, string pickType, long winValue, int pickerMultiplier, int pickCount)
	{
		return null;
	}

	[Token(Token = "0x60010A7")]
	[Address(RVA = "0x9891D4", Offset = "0x9891D4", VA = "0x9891D4")]
	[DebuggerHidden]
	private IEnumerator PlayMultiplierAnimation(Transform target, int pickCount)
	{
		return null;
	}

	[Token(Token = "0x60010A8")]
	[Address(RVA = "0x98927C", Offset = "0x98927C", VA = "0x98927C")]
	private void UpdateHUDAndPayout(long amountToIncrement)
	{
	}

	[Token(Token = "0x60010A9")]
	[Address(RVA = "0x989438", Offset = "0x989438", VA = "0x989438")]
	private void ShowRemainingButtonsValues()
	{
	}

	[Token(Token = "0x60010AA")]
	[Address(RVA = "0x989824", Offset = "0x989824", VA = "0x989824", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
