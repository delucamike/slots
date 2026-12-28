using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000297")]
public class MultiChoiceInfinitePicker : BonusGame
{
	[Serializable]
	[Token(Token = "0x2000298")]
	public class ChoiceData
	{
		[Token(Token = "0x4000F34")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4000F35")]
		[FieldOffset(Offset = "0x18")]
		public int Value;

		[Token(Token = "0x600103B")]
		[Address(RVA = "0xAD4DE8", Offset = "0xAD4DE8", VA = "0xAD4DE8")]
		public ChoiceData()
		{
		}
	}

	[Token(Token = "0x2000BC2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C66C", Offset = "0x82C66C")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003AD2")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003AD3")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003AD4")]
		[FieldOffset(Offset = "0x20")]
		internal MultiChoiceInfinitePicker _0024this;

		[Token(Token = "0x4003AD5")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003AD6")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003AD7")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000AB7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F5C")]
			[Address(RVA = "0xAD3B7C", Offset = "0xAD3B7C", VA = "0xAD3B7C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AB8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F5D")]
			[Address(RVA = "0xAD3B84", Offset = "0xAD3B84", VA = "0xAD3B84", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F5A")]
		[Address(RVA = "0xAD29A4", Offset = "0xAD29A4", VA = "0xAD29A4")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F5B")]
		[Address(RVA = "0xAD359C", Offset = "0xAD359C", VA = "0xAD359C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F5E")]
		[Address(RVA = "0xAD3B8C", Offset = "0xAD3B8C", VA = "0xAD3B8C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F5F")]
		[Address(RVA = "0xAD3B90", Offset = "0xAD3B90", VA = "0xAD3B90", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BC3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C6CC", Offset = "0x82C6CC")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BC6")]
		private sealed class _003CHandleBonusGame_003Ec__AnonStorey4
		{
			[Token(Token = "0x4003AF7")]
			[FieldOffset(Offset = "0x10")]
			internal BonusGameOutcome outcome;

			[Token(Token = "0x4003AF8")]
			[FieldOffset(Offset = "0x18")]
			internal BonusGameParameters parameters;

			[Token(Token = "0x4003AF9")]
			[FieldOffset(Offset = "0x20")]
			internal _003CHandleBonusGame_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004F72")]
			[Address(RVA = "0xAD3398", Offset = "0xAD3398", VA = "0xAD3398")]
			public _003CHandleBonusGame_003Ec__AnonStorey4()
			{
			}

			[Token(Token = "0x6004F73")]
			[Address(RVA = "0xAD3428", Offset = "0xAD3428", VA = "0xAD3428")]
			internal PickerSpawner.OnPickerDoneDelegate _003C_003Em__0(PickerSpawner s)
			{
				return null;
			}
		}

		[Token(Token = "0x4003AD8")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003AD9")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003ADA")]
		[FieldOffset(Offset = "0x20")]
		internal PickerSpawner[] _0024locvar4;

		[Token(Token = "0x4003ADB")]
		[FieldOffset(Offset = "0x28")]
		internal int _0024locvar5;

		[Token(Token = "0x4003ADC")]
		[FieldOffset(Offset = "0x30")]
		internal MultiChoiceInfinitePicker _0024this;

		[Token(Token = "0x4003ADD")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003ADE")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003ADF")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x4003AE0")]
		[FieldOffset(Offset = "0x48")]
		private _003CHandleBonusGame_003Ec__AnonStorey4 _0024locvar6;

		[Token(Token = "0x17000AB9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F62")]
			[Address(RVA = "0xAD33A0", Offset = "0xAD33A0", VA = "0xAD33A0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ABA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F63")]
			[Address(RVA = "0xAD33A8", Offset = "0xAD33A8", VA = "0xAD33A8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F60")]
		[Address(RVA = "0xAD2A48", Offset = "0xAD2A48", VA = "0xAD2A48")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F61")]
		[Address(RVA = "0xAD2D5C", Offset = "0xAD2D5C", VA = "0xAD2D5C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F64")]
		[Address(RVA = "0xAD33B0", Offset = "0xAD33B0", VA = "0xAD33B0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F65")]
		[Address(RVA = "0xAD33C4", Offset = "0xAD33C4", VA = "0xAD33C4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BC4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C72C", Offset = "0x82C72C")]
	private sealed class _003CSpawnPickersOnDifferentRows_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BC8")]
		private sealed class _003CSpawnPickersOnDifferentRows_003Ec__AnonStorey6
		{
			[Token(Token = "0x4003AFD")]
			[FieldOffset(Offset = "0x10")]
			internal BonusGameOutcome outcome;

			[Token(Token = "0x4003AFE")]
			[FieldOffset(Offset = "0x18")]
			internal BonusGameParameters parameters;

			[Token(Token = "0x4003AFF")]
			[FieldOffset(Offset = "0x20")]
			internal _003CSpawnPickersOnDifferentRows_003Ec__Iterator2 _003C_003Ef__ref_00242;

			[Token(Token = "0x6004F76")]
			[Address(RVA = "0xAD4BE4", Offset = "0xAD4BE4", VA = "0xAD4BE4")]
			public _003CSpawnPickersOnDifferentRows_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6004F77")]
			[Address(RVA = "0xAD4C74", Offset = "0xAD4C74", VA = "0xAD4C74")]
			internal PickerSpawner.OnPickerDoneDelegate _003C_003Em__0(PickerSpawner s)
			{
				return null;
			}
		}

		[Token(Token = "0x4003AE1")]
		[FieldOffset(Offset = "0x10")]
		internal PickerSpawner _003Cspawner_003E__0;

		[Token(Token = "0x4003AE2")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CcurrentIndex_003E__0;

		[Token(Token = "0x4003AE3")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003AE4")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003AE5")]
		[FieldOffset(Offset = "0x30")]
		internal PickerSpawner.OnPickerDoneDelegate _003Ccallback_003E__1;

		[Token(Token = "0x4003AE6")]
		[FieldOffset(Offset = "0x38")]
		internal MultiChoiceInfinitePicker _0024this;

		[Token(Token = "0x4003AE7")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003AE8")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003AE9")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x4003AEA")]
		[FieldOffset(Offset = "0x50")]
		private _003CSpawnPickersOnDifferentRows_003Ec__AnonStorey6 _0024locvar0;

		[Token(Token = "0x17000ABB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F68")]
			[Address(RVA = "0xAD4BEC", Offset = "0xAD4BEC", VA = "0xAD4BEC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ABC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F69")]
			[Address(RVA = "0xAD4BF4", Offset = "0xAD4BF4", VA = "0xAD4BF4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F66")]
		[Address(RVA = "0xAD2AEC", Offset = "0xAD2AEC", VA = "0xAD2AEC")]
		[DebuggerHidden]
		public _003CSpawnPickersOnDifferentRows_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004F67")]
		[Address(RVA = "0xAD4900", Offset = "0xAD4900", VA = "0xAD4900", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F6A")]
		[Address(RVA = "0xAD4BFC", Offset = "0xAD4BFC", VA = "0xAD4BFC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F6B")]
		[Address(RVA = "0xAD4C10", Offset = "0xAD4C10", VA = "0xAD4C10", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BC5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C78C", Offset = "0x82C78C")]
	private sealed class _003COnItemPickedRoutine_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BCA")]
		private sealed class _003COnItemPickedRoutine_003Ec__AnonStorey8
		{
			[Token(Token = "0x4003B03")]
			[FieldOffset(Offset = "0x10")]
			internal string pickResultName;

			[Token(Token = "0x4003B04")]
			[FieldOffset(Offset = "0x18")]
			internal _003COnItemPickedRoutine_003Ec__Iterator3 _003C_003Ef__ref_00243;

			[Token(Token = "0x6004F7A")]
			[Address(RVA = "0xAD4758", Offset = "0xAD4758", VA = "0xAD4758")]
			public _003COnItemPickedRoutine_003Ec__AnonStorey8()
			{
			}

			[Token(Token = "0x6004F7B")]
			[Address(RVA = "0xAD47E8", Offset = "0xAD47E8", VA = "0xAD47E8")]
			internal bool _003C_003Em__0(ChoiceData x)
			{
				return default;
			}

			[Token(Token = "0x6004F7C")]
			[Address(RVA = "0xAD4874", Offset = "0xAD4874", VA = "0xAD4874")]
			internal bool _003C_003Em__1(ChoiceData x)
			{
				return default;
			}
		}

		[Token(Token = "0x4003AEB")]
		[FieldOffset(Offset = "0x10")]
		internal Text _003CpickerPrefabText_003E__0;

		[Token(Token = "0x4003AEC")]
		[FieldOffset(Offset = "0x18")]
		internal GameObject choice;

		[Token(Token = "0x4003AED")]
		[FieldOffset(Offset = "0x20")]
		internal ChoiceData _003Cresult_003E__0;

		[Token(Token = "0x4003AEE")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003AEF")]
		[FieldOffset(Offset = "0x30")]
		internal Animator _003Canimator_003E__1;

		[Token(Token = "0x4003AF0")]
		[FieldOffset(Offset = "0x38")]
		internal PickerSpawner spawner;

		[Token(Token = "0x4003AF1")]
		[FieldOffset(Offset = "0x40")]
		internal string nameChoice;

		[Token(Token = "0x4003AF2")]
		[FieldOffset(Offset = "0x48")]
		internal MultiChoiceInfinitePicker _0024this;

		[Token(Token = "0x4003AF3")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003AF4")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003AF5")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x4003AF6")]
		[FieldOffset(Offset = "0x60")]
		private _003COnItemPickedRoutine_003Ec__AnonStorey8 _0024locvar0;

		[Token(Token = "0x17000ABD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F6E")]
			[Address(RVA = "0xAD4760", Offset = "0xAD4760", VA = "0xAD4760", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ABE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F6F")]
			[Address(RVA = "0xAD4768", Offset = "0xAD4768", VA = "0xAD4768", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F6C")]
		[Address(RVA = "0xAD2D54", Offset = "0xAD2D54", VA = "0xAD2D54")]
		[DebuggerHidden]
		public _003COnItemPickedRoutine_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004F6D")]
		[Address(RVA = "0xAD3BF4", Offset = "0xAD3BF4", VA = "0xAD3BF4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F70")]
		[Address(RVA = "0xAD4770", Offset = "0xAD4770", VA = "0xAD4770", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F71")]
		[Address(RVA = "0xAD4784", Offset = "0xAD4784", VA = "0xAD4784", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000F16")]
	[FieldOffset(Offset = "0x90")]
	public UnityEvent OnCreditsPick;

	[Token(Token = "0x4000F17")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private int _initialNumberOfPicks;

	[Token(Token = "0x4000F18")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private string _pickPaytableSectionName;

	[Token(Token = "0x4000F19")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private List<ChoiceData> _pickIncreases;

	[Token(Token = "0x4000F1A")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private List<ChoiceData> _multipliers;

	[Token(Token = "0x4000F1B")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private PickerSpawner[] _pickersSpawners;

	[Token(Token = "0x4000F1C")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private bool _shouldSpawnPickersOnSameRows;

	[Token(Token = "0x4000F1D")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Animator _pickEffectAnimator;

	[Token(Token = "0x4000F1E")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private string[] _pickEffectAnimTriggers;

	[Token(Token = "0x4000F1F")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private string _pickerPressedTrigger;

	[Token(Token = "0x4000F20")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private string _pickerEndState;

	[Token(Token = "0x4000F21")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private float _minimumTimeIntervalBetweenPicker;

	[Token(Token = "0x4000F22")]
	[FieldOffset(Offset = "0xEC")]
	[SerializeField]
	private float _maximumTimeIntervalBetweenPicker;

	[Token(Token = "0x4000F23")]
	[FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82C4E0", Offset = "0x82C4E0")]
	[ReadOnly]
	[SerializeField]
	private string _extraPicksUniqueLocalizationKey;

	[Token(Token = "0x4000F24")]
	[FieldOffset(Offset = "0xF8")]
	[ReadOnly]
	[SerializeField]
	private string _extraPicksMultipleLocalizationKey;

	[Token(Token = "0x4000F25")]
	[FieldOffset(Offset = "0x100")]
	[ReadOnly]
	[SerializeField]
	private string _totalPicksLocalizationKey;

	[Token(Token = "0x4000F26")]
	[FieldOffset(Offset = "0x108")]
	[ReadOnly]
	[SerializeField]
	private string _multiplierAddLocalizationKey;

	[Token(Token = "0x4000F27")]
	[FieldOffset(Offset = "0x110")]
	[ReadOnly]
	[SerializeField]
	private string _pickDescriptionKey;

	[Token(Token = "0x4000F28")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private float _postPicksDelay;

	[Token(Token = "0x4000F29")]
	[FieldOffset(Offset = "0x120")]
	private List<Pick> _gamePicks;

	[Token(Token = "0x4000F2A")]
	[FieldOffset(Offset = "0x128")]
	private int _picksLeft;

	[Token(Token = "0x4000F2B")]
	[FieldOffset(Offset = "0x12C")]
	private int _pickerEndStateHash;

	[Token(Token = "0x4000F2C")]
	[FieldOffset(Offset = "0x130")]
	private int _maxPicks;

	[Token(Token = "0x4000F2D")]
	[FieldOffset(Offset = "0x134")]
	private int _currentTriggerIndex;

	[Token(Token = "0x4000F2E")]
	[FieldOffset(Offset = "0x138")]
	private int _previousSpawnerIndex;

	[Token(Token = "0x4000F2F")]
	[FieldOffset(Offset = "0x140")]
	private Paytable _mainTable;

	[Token(Token = "0x4000F30")]
	[FieldOffset(Offset = "0x148")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000F31")]
	[FieldOffset(Offset = "0x150")]
	private SimpleRoutine _onItemPickedRoutine;

	[Token(Token = "0x4000F32")]
	[FieldOffset(Offset = "0x158")]
	private bool _autoPlay;

	[Token(Token = "0x4000F33")]
	[FieldOffset(Offset = "0x160")]
	private double _currentBet;

	[Token(Token = "0x170001BC")]
	public int CurrentPickIndex
	{
		[Token(Token = "0x6001034")]
		[Address(RVA = "0xAD28F0", Offset = "0xAD28F0", VA = "0xAD28F0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001033")]
	[Address(RVA = "0xAD2814", Offset = "0xAD2814", VA = "0xAD2814")]
	public MultiChoiceInfinitePicker()
	{
	}

	[Token(Token = "0x6001035")]
	[Address(RVA = "0xAD2900", Offset = "0xAD2900", VA = "0xAD2900", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}

	[Token(Token = "0x6001036")]
	[Address(RVA = "0xAD2908", Offset = "0xAD2908", VA = "0xAD2908", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001037")]
	[Address(RVA = "0xAD29AC", Offset = "0xAD29AC", VA = "0xAD29AC", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001038")]
	[Address(RVA = "0xAD2A50", Offset = "0xAD2A50", VA = "0xAD2A50")]
	[DebuggerHidden]
	private IEnumerator SpawnPickersOnDifferentRows(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001039")]
	[Address(RVA = "0xAD2AF4", Offset = "0xAD2AF4", VA = "0xAD2AF4")]
	private void OnItemPicked(BonusGameOutcome outcome, double bet, string nameChoice, GameObject choice, PickerSpawner spawner)
	{
	}

	[Token(Token = "0x600103A")]
	[Address(RVA = "0xAD2C88", Offset = "0xAD2C88", VA = "0xAD2C88")]
	[DebuggerHidden]
	private IEnumerator OnItemPickedRoutine(BonusGameOutcome outcome, double bet, string nameChoice, GameObject choice, PickerSpawner spawner)
	{
		return null;
	}
}
