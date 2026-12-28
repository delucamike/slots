using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200022B")]
public class FeatureCollectionHandler : MonoBehaviour, IStartSpinHandler, IEnterSectionHandler, IExitSectionHandler, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x200022C")]
	public class FeatureCollectionOutcome : BaseOutcome
	{
		[Token(Token = "0x6000DDB")]
		[Address(RVA = "0xA0D738", Offset = "0xA0D738", VA = "0xA0D738")]
		public FeatureCollectionOutcome()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200022D")]
	public class Feature
	{
		[Token(Token = "0x200022E")]
		public enum Type
		{
			[Token(Token = "0x4000C5E")]
			RandomWilds,
			[Token(Token = "0x4000C5F")]
			Multiplier,
			[Token(Token = "0x4000C60")]
			CreditPrize
		}

		[Token(Token = "0x4000C57")]
		[FieldOffset(Offset = "0x10")]
		public Type FeatureType;

		[Token(Token = "0x4000C58")]
		[FieldOffset(Offset = "0x18")]
		public string PaytableSectionName;

		[Token(Token = "0x4000C59")]
		[FieldOffset(Offset = "0x20")]
		public string LevelPaytableSectionPrefix;

		[Token(Token = "0x4000C5A")]
		[FieldOffset(Offset = "0x28")]
		public string FreeSpinsSFX;

		[Token(Token = "0x4000C5C")]
		[FieldOffset(Offset = "0x0")]
		public static readonly int sMaxLevel;

		[Token(Token = "0x17000193")]
		[field: Token(Token = "0x4000C5B")]
		[field: FieldOffset(Offset = "0x30")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827900", Offset = "0x827900")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x827900", Offset = "0x827900")]
		public int Level
		{
			[Token(Token = "0x6000DDD")]
			[Address(RVA = "0xA0AE8C", Offset = "0xA0AE8C", VA = "0xA0AE8C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82793C", Offset = "0x82793C")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000DDE")]
			[Address(RVA = "0xA0AE84", Offset = "0xA0AE84", VA = "0xA0AE84")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82794C", Offset = "0x82794C")]
			set
			{
			}
		}

		[Token(Token = "0x17000194")]
		public bool IsMaxedOut
		{
			[Token(Token = "0x6000DDF")]
			[Address(RVA = "0xA0C9AC", Offset = "0xA0C9AC", VA = "0xA0C9AC")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6000DDC")]
		[Address(RVA = "0xA0D6BC", Offset = "0xA0D6BC", VA = "0xA0D6BC")]
		public Feature()
		{
		}
	}

	[Token(Token = "0x2000B48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82795C", Offset = "0x82795C")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037DC")]
		[FieldOffset(Offset = "0x10")]
		internal Feature.Type _003Ctype_003E__1;

		[Token(Token = "0x40037DD")]
		[FieldOffset(Offset = "0x18")]
		internal FeatureCollectionHandler _0024this;

		[Token(Token = "0x40037DE")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40037DF")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40037E0")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009F7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CE0")]
			[Address(RVA = "0xA0CAB8", Offset = "0xA0CAB8", VA = "0xA0CAB8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009F8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CE1")]
			[Address(RVA = "0xA0CAC0", Offset = "0xA0CAC0", VA = "0xA0CAC0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CDE")]
		[Address(RVA = "0xA0B108", Offset = "0xA0B108", VA = "0xA0B108")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004CDF")]
		[Address(RVA = "0xA0C14C", Offset = "0xA0C14C", VA = "0xA0C14C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CE2")]
		[Address(RVA = "0xA0CAC8", Offset = "0xA0CAC8", VA = "0xA0CAC8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CE3")]
		[Address(RVA = "0xA0CADC", Offset = "0xA0CADC", VA = "0xA0CADC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004CE4")]
		[Address(RVA = "0xA0CB40", Offset = "0xA0CB40", VA = "0xA0CB40")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000B49")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8279BC", Offset = "0x8279BC")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037E1")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x40037E2")]
		[FieldOffset(Offset = "0x18")]
		internal Feature.Type _0024locvar0;

		[Token(Token = "0x40037E3")]
		[FieldOffset(Offset = "0x20")]
		internal FeatureCollectionHandler _0024this;

		[Token(Token = "0x40037E4")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40037E5")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40037E6")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x170009F9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CE7")]
			[Address(RVA = "0xA0BE34", Offset = "0xA0BE34", VA = "0xA0BE34", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009FA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CE8")]
			[Address(RVA = "0xA0BE3C", Offset = "0xA0BE3C", VA = "0xA0BE3C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CE5")]
		[Address(RVA = "0xA0B19C", Offset = "0xA0B19C", VA = "0xA0B19C")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004CE6")]
		[Address(RVA = "0xA0BD14", Offset = "0xA0BD14", VA = "0xA0BD14", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CE9")]
		[Address(RVA = "0xA0BE44", Offset = "0xA0BE44", VA = "0xA0BE44", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CEA")]
		[Address(RVA = "0xA0BE58", Offset = "0xA0BE58", VA = "0xA0BE58", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B4A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827A1C", Offset = "0x827A1C")]
	private sealed class _003CTriggerRandomWilds_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037E7")]
		[FieldOffset(Offset = "0x10")]
		internal string _003CoutcomeString_003E__1;

		[Token(Token = "0x40037E8")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CnbColumns_003E__0;

		[Token(Token = "0x40037E9")]
		[FieldOffset(Offset = "0x1C")]
		internal int _003CnbRows_003E__0;

		[Token(Token = "0x40037EA")]
		[FieldOffset(Offset = "0x20")]
		internal string[] _003Crows_003E__0;

		[Token(Token = "0x40037EB")]
		[FieldOffset(Offset = "0x28")]
		internal uint _003CrandomWildsCount_003E__0;

		[Token(Token = "0x40037EC")]
		[FieldOffset(Offset = "0x30")]
		internal FeatureCollectionHandler _0024this;

		[Token(Token = "0x40037ED")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40037EE")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40037EF")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x170009FB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CED")]
			[Address(RVA = "0xA0D634", Offset = "0xA0D634", VA = "0xA0D634", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009FC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CEE")]
			[Address(RVA = "0xA0D63C", Offset = "0xA0D63C", VA = "0xA0D63C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CEB")]
		[Address(RVA = "0xA0B210", Offset = "0xA0B210", VA = "0xA0B210")]
		[DebuggerHidden]
		public _003CTriggerRandomWilds_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004CEC")]
		[Address(RVA = "0xA0CF90", Offset = "0xA0CF90", VA = "0xA0CF90", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CEF")]
		[Address(RVA = "0xA0D644", Offset = "0xA0D644", VA = "0xA0D644", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CF0")]
		[Address(RVA = "0xA0D658", Offset = "0xA0D658", VA = "0xA0D658", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B4B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827A7C", Offset = "0x827A7C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037F0")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x40037F1")]
		[FieldOffset(Offset = "0x18")]
		internal FeatureCollectionHandler _0024this;

		[Token(Token = "0x40037F2")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40037F3")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40037F4")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009FD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CF3")]
			[Address(RVA = "0xA0C0C4", Offset = "0xA0C0C4", VA = "0xA0C0C4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009FE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CF4")]
			[Address(RVA = "0xA0C0CC", Offset = "0xA0C0CC", VA = "0xA0C0CC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CF1")]
		[Address(RVA = "0xA0B664", Offset = "0xA0B664", VA = "0xA0B664")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004CF2")]
		[Address(RVA = "0xA0BEBC", Offset = "0xA0BEBC", VA = "0xA0BEBC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CF5")]
		[Address(RVA = "0xA0C0D4", Offset = "0xA0C0D4", VA = "0xA0C0D4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CF6")]
		[Address(RVA = "0xA0C0E8", Offset = "0xA0C0E8", VA = "0xA0C0E8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B4C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827ADC", Offset = "0x827ADC")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037F5")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x40037F6")]
		[FieldOffset(Offset = "0x18")]
		internal FeatureCollectionHandler _0024this;

		[Token(Token = "0x40037F7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40037F8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40037F9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009FF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CF9")]
			[Address(RVA = "0xA0CED0", Offset = "0xA0CED0", VA = "0xA0CED0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A00")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CFA")]
			[Address(RVA = "0xA0CED8", Offset = "0xA0CED8", VA = "0xA0CED8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CF7")]
		[Address(RVA = "0xA0B6F8", Offset = "0xA0B6F8", VA = "0xA0B6F8")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004CF8")]
		[Address(RVA = "0xA0CC18", Offset = "0xA0CC18", VA = "0xA0CC18", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CFB")]
		[Address(RVA = "0xA0CEE0", Offset = "0xA0CEE0", VA = "0xA0CEE0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CFC")]
		[Address(RVA = "0xA0CEF4", Offset = "0xA0CEF4", VA = "0xA0CEF4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C36")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _featureTriggerPaytableSection;

	[Token(Token = "0x4000C37")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _featureTriggeredValue;

	[Token(Token = "0x4000C38")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _featureSelectPaytableSection;

	[Token(Token = "0x4000C39")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _levelingOddsPaytableSectionTemplate;

	[Token(Token = "0x4000C3A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _wildSymbol;

	[Token(Token = "0x4000C3B")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _bonusSymbol;

	[Token(Token = "0x4000C3C")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _wildBonusSymbol;

	[Token(Token = "0x4000C3D")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private char _wildReplacementSymbolInPaytable;

	[Token(Token = "0x4000C3E")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Feature[] _features;

	[Token(Token = "0x4000C3F")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private FeatureCollectionController _uiController;

	[Token(Token = "0x4000C40")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x827844", Offset = "0x827844")]
	[SerializeField]
	private bool _featureOnEverySpin;

	[Token(Token = "0x4000C41")]
	[FieldOffset(Offset = "0x69")]
	[SerializeField]
	private bool _allFeaturesMaxedOut;

	[Token(Token = "0x4000C42")]
	[FieldOffset(Offset = "0x6A")]
	[SerializeField]
	private bool _saveEnabled;

	[Token(Token = "0x4000C43")]
	[FieldOffset(Offset = "0x70")]
	public UnityEvent OnRandomWilds;

	[Token(Token = "0x4000C44")]
	[FieldOffset(Offset = "0x78")]
	private PickPaytableSection _featureTriggerSection;

	[Token(Token = "0x4000C45")]
	[FieldOffset(Offset = "0x80")]
	private PickPaytableSection _featureSelectSection;

	[Token(Token = "0x4000C46")]
	[FieldOffset(Offset = "0x88")]
	private CellPopulationOutcome _outcome;

	[Token(Token = "0x4000C47")]
	[FieldOffset(Offset = "0x90")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000C48")]
	[FieldOffset(Offset = "0x98")]
	private BetTables _betTables;

	[Token(Token = "0x4000C49")]
	[FieldOffset(Offset = "0xA0")]
	private Reel[] _reels;

	[Token(Token = "0x4000C4A")]
	[FieldOffset(Offset = "0xA8")]
	private Feature _currentFeature;

	[Token(Token = "0x4000C4B")]
	[FieldOffset(Offset = "0xB0")]
	private long _multiplier;

	[Token(Token = "0x4000C4C")]
	[FieldOffset(Offset = "0xB8")]
	private long _creditsPrize;

	[Token(Token = "0x4000C4D")]
	[FieldOffset(Offset = "0xC0")]
	private int _levelUpPoints;

	[Token(Token = "0x4000C4E")]
	[FieldOffset(Offset = "0xC4")]
	private bool _waitingForFeatureSelection;

	[Token(Token = "0x4000C4F")]
	[FieldOffset(Offset = "0xC5")]
	private bool _cellsPositionsInitialized;

	[Token(Token = "0x4000C50")]
	[FieldOffset(Offset = "0xC8")]
	private FeatureCollectionPanel _uiPanel;

	[Token(Token = "0x4000C51")]
	[FieldOffset(Offset = "0xD0")]
	private string _currentSlotId;

	[Token(Token = "0x4000C52")]
	[FieldOffset(Offset = "0xD8")]
	private string _currentSaveId;

	[Token(Token = "0x4000C53")]
	[FieldOffset(Offset = "0xE0")]
	private SerializedFeatureCollection _save;

	[Token(Token = "0x4000C54")]
	[FieldOffset(Offset = "0xE8")]
	private List<List<Vector3>> _cellPositions;

	[Token(Token = "0x4000C55")]
	[FieldOffset(Offset = "0xF0")]
	private List<Vector3> _wildPositions;

	[Token(Token = "0x4000C56")]
	[FieldOffset(Offset = "0xF8")]
	private SpinController _spinController;

	[Token(Token = "0x6000DC7")]
	[Address(RVA = "0xA0A46C", Offset = "0xA0A46C", VA = "0xA0A46C")]
	public FeatureCollectionHandler()
	{
	}

	[Token(Token = "0x6000DC8")]
	[Address(RVA = "0xA0A534", Offset = "0xA0A534", VA = "0xA0A534")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000DC9")]
	[Address(RVA = "0xA0A5F4", Offset = "0xA0A5F4", VA = "0xA0A5F4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000DCA")]
	[Address(RVA = "0xA0AAF8", Offset = "0xA0AAF8", VA = "0xA0AAF8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000DCB")]
	[Address(RVA = "0xA0AB54", Offset = "0xA0AB54", VA = "0xA0AB54")]
	private void OnPaytableChange()
	{
	}

	[Token(Token = "0x6000DCC")]
	[Address(RVA = "0xA0AC00", Offset = "0xA0AC00", VA = "0xA0AC00", Slot = "6")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000DCD")]
	[Address(RVA = "0xA0A88C", Offset = "0xA0A88C", VA = "0xA0A88C")]
	private void InitializeFeatures()
	{
	}

	[Token(Token = "0x6000DCE")]
	[Address(RVA = "0xA0AE94", Offset = "0xA0AE94", VA = "0xA0AE94", Slot = "7")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000DCF")]
	[Address(RVA = "0xA0B09C", Offset = "0xA0B09C", VA = "0xA0B09C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000DD0")]
	[Address(RVA = "0xA0B110", Offset = "0xA0B110", VA = "0xA0B110", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000DD1")]
	[Address(RVA = "0xA0B1A4", Offset = "0xA0B1A4", VA = "0xA0B1A4")]
	[DebuggerHidden]
	public IEnumerator TriggerRandomWilds()
	{
		return null;
	}

	[Token(Token = "0x6000DD2")]
	[Address(RVA = "0xA0B218", Offset = "0xA0B218", VA = "0xA0B218")]
	public void TriggerMultiplier()
	{
	}

	[Token(Token = "0x6000DD3")]
	[Address(RVA = "0xA0B504", Offset = "0xA0B504", VA = "0xA0B504")]
	public void TriggerCreditPrize()
	{
	}

	[Token(Token = "0x6000DD4")]
	[Address(RVA = "0xA0B5D8", Offset = "0xA0B5D8", VA = "0xA0B5D8", Slot = "9")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DD5")]
	[Address(RVA = "0xA0B66C", Offset = "0xA0B66C", VA = "0xA0B66C", Slot = "10")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DD6")]
	[Address(RVA = "0xA0B340", Offset = "0xA0B340", VA = "0xA0B340")]
	private Pick GetRandomPickFromFeature(Feature.Type featureType)
	{
		return null;
	}

	[Token(Token = "0x6000DD7")]
	[Address(RVA = "0xA0B708", Offset = "0xA0B708", VA = "0xA0B708")]
	private bool IsFeatureTriggered()
	{
		return default;
	}

	[Token(Token = "0x6000DD8")]
	[Address(RVA = "0xA0B7D4", Offset = "0xA0B7D4", VA = "0xA0B7D4")]
	private bool IsLevelingUp()
	{
		return default;
	}

	[Token(Token = "0x6000DD9")]
	[Address(RVA = "0xA0BB2C", Offset = "0xA0BB2C", VA = "0xA0BB2C")]
	private void LevelUpFeature(Feature.Type featureType)
	{
	}

	[Token(Token = "0x6000DDA")]
	[Address(RVA = "0xA0BCD4", Offset = "0xA0BCD4", VA = "0xA0BCD4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
