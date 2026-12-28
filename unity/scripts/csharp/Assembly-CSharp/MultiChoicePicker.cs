using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000299")]
public class MultiChoicePicker : BonusGame
{
	[Serializable]
	[Token(Token = "0x200029A")]
	public class ChoiceData
	{
		[Token(Token = "0x4000F55")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x4000F56")]
		[FieldOffset(Offset = "0x18")]
		public int value;

		[Token(Token = "0x6001052")]
		[Address(RVA = "0xAD6DA0", Offset = "0xAD6DA0", VA = "0xAD6DA0")]
		public ChoiceData()
		{
		}
	}

	[Token(Token = "0x200029B")]
	public enum PickType
	{
		[Token(Token = "0x4000F58")]
		Credits,
		[Token(Token = "0x4000F59")]
		ExtraPicks,
		[Token(Token = "0x4000F5A")]
		Multiplier
	}

	[Token(Token = "0x2000BCB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C9D0", Offset = "0x82C9D0")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B05")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B06")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003B07")]
		[FieldOffset(Offset = "0x20")]
		internal MultiChoicePicker _0024this;

		[Token(Token = "0x4003B08")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003B09")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B0A")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000ABF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F7F")]
			[Address(RVA = "0xAD6D28", Offset = "0xAD6D28", VA = "0xAD6D28", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AC0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F80")]
			[Address(RVA = "0xAD6D30", Offset = "0xAD6D30", VA = "0xAD6D30", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F7D")]
		[Address(RVA = "0xAD4FD0", Offset = "0xAD4FD0", VA = "0xAD4FD0")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F7E")]
		[Address(RVA = "0xAD64F8", Offset = "0xAD64F8", VA = "0xAD64F8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F81")]
		[Address(RVA = "0xAD6D38", Offset = "0xAD6D38", VA = "0xAD6D38", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F82")]
		[Address(RVA = "0xAD6D3C", Offset = "0xAD6D3C", VA = "0xAD6D3C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BCC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CA30", Offset = "0x82CA30")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BCE")]
		private sealed class _003CHandleBonusGame_003Ec__AnonStorey3
		{
			[Token(Token = "0x4003B16")]
			[FieldOffset(Offset = "0x10")]
			internal BonusGameOutcome outcome;

			[Token(Token = "0x4003B17")]
			[FieldOffset(Offset = "0x18")]
			internal _003CHandleBonusGame_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004F8C")]
			[Address(RVA = "0xAD6404", Offset = "0xAD6404", VA = "0xAD6404")]
			public _003CHandleBonusGame_003Ec__AnonStorey3()
			{
			}
		}

		[Token(Token = "0x4003B0B")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003B0C")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CpickOffset_003E__1;

		[Token(Token = "0x4003B0D")]
		[FieldOffset(Offset = "0x20")]
		internal List<Button>.Enumerator _0024locvar0;

		[Token(Token = "0x4003B0E")]
		[FieldOffset(Offset = "0x38")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B0F")]
		[FieldOffset(Offset = "0x40")]
		internal ChoiceData _003Cresult_003E__2;

		[Token(Token = "0x4003B10")]
		[FieldOffset(Offset = "0x48")]
		internal MultiChoicePicker _0024this;

		[Token(Token = "0x4003B11")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003B12")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B13")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x4003B14")]
		[FieldOffset(Offset = "0x60")]
		private _003CHandleBonusGame_003Ec__AnonStorey3 _0024locvar1;

		[Token(Token = "0x17000AC1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F85")]
			[Address(RVA = "0xAD6414", Offset = "0xAD6414", VA = "0xAD6414", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AC2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F86")]
			[Address(RVA = "0xAD641C", Offset = "0xAD641C", VA = "0xAD641C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F83")]
		[Address(RVA = "0xAD5078", Offset = "0xAD5078", VA = "0xAD5078")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F84")]
		[Address(RVA = "0xAD5BA4", Offset = "0xAD5BA4", VA = "0xAD5BA4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F87")]
		[Address(RVA = "0xAD6424", Offset = "0xAD6424", VA = "0xAD6424", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F88")]
		[Address(RVA = "0xAD6438", Offset = "0xAD6438", VA = "0xAD6438", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000F36")]
	[FieldOffset(Offset = "0x90")]
	public UnityEvent OnFirstPick;

	[Token(Token = "0x4000F37")]
	[FieldOffset(Offset = "0x98")]
	public UnityEvent OnGoodPick;

	[Token(Token = "0x4000F38")]
	[FieldOffset(Offset = "0xA0")]
	public UnityEvent OnCreditsPick;

	[Token(Token = "0x4000F39")]
	[FieldOffset(Offset = "0xA8")]
	public UnityEvent OnFinalPick;

	[Token(Token = "0x4000F3A")]
	[FieldOffset(Offset = "0xB0")]
	public Action<int, BonusGameOutcome> OverrideOnButtonClick;

	[Token(Token = "0x4000F3B")]
	[FieldOffset(Offset = "0xB8")]
	public Action<BonusGameParameters, BonusGameOutcome, Button> OverrideRevealButton;

	[Token(Token = "0x4000F3C")]
	[FieldOffset(Offset = "0xC0")]
	public Action<BonusGameParameters, BonusGameOutcome> OverrideInitialize;

	[Token(Token = "0x4000F3D")]
	[FieldOffset(Offset = "0xC8")]
	public Action OnEndHandleBonusGame;

	[Token(Token = "0x4000F3E")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private int _initialNumberOfPicks;

	[Token(Token = "0x4000F3F")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private string _mainSectionName;

	[Token(Token = "0x4000F40")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4000F41")]
	[FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82C81C", Offset = "0x82C81C")]
	public List<Button> ChoiceButtons;

	[Token(Token = "0x4000F42")]
	[FieldOffset(Offset = "0xF0")]
	public List<ChoiceData> PickIncreases;

	[Token(Token = "0x4000F43")]
	[FieldOffset(Offset = "0xF8")]
	public List<ChoiceData> Multipliers;

	[Token(Token = "0x4000F44")]
	[FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82C82C", Offset = "0x82C82C")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4000F45")]
	[FieldOffset(Offset = "0x108")]
	[ReadOnly]
	[SerializeField]
	private string _totalPicksLocalizationKey;

	[Token(Token = "0x4000F46")]
	[FieldOffset(Offset = "0x110")]
	[ReadOnly]
	[SerializeField]
	private string _extraPicksUniqueLocalizationKey;

	[Token(Token = "0x4000F47")]
	[FieldOffset(Offset = "0x118")]
	[ReadOnly]
	[SerializeField]
	private string _extraPicksMultipleLocalizationKey;

	[Token(Token = "0x4000F48")]
	[FieldOffset(Offset = "0x120")]
	[ReadOnly]
	[SerializeField]
	private string _multiplierAddLocalizationKey;

	[Token(Token = "0x4000F49")]
	[FieldOffset(Offset = "0x128")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82C958", Offset = "0x82C958")]
	[SerializeField]
	private float _playVOChance;

	[Token(Token = "0x4000F4A")]
	[FieldOffset(Offset = "0x12C")]
	[SerializeField]
	private float _preRevealDelay;

	[Token(Token = "0x4000F4B")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private float _postRevealDelay;

	[Token(Token = "0x4000F4C")]
	[FieldOffset(Offset = "0x138")]
	private List<Pick> _gamePicks;

	[Token(Token = "0x4000F4D")]
	[FieldOffset(Offset = "0x140")]
	private HashSet<Button> _remainingButtons;

	[Token(Token = "0x4000F4E")]
	[FieldOffset(Offset = "0x148")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000F4F")]
	[FieldOffset(Offset = "0x150")]
	private Paytable _mainTable;

	[Token(Token = "0x4000F50")]
	[FieldOffset(Offset = "0x158")]
	private int _picksLeft;

	[Token(Token = "0x4000F51")]
	[FieldOffset(Offset = "0x15C")]
	private int _maxPicks;

	[Token(Token = "0x4000F52")]
	[FieldOffset(Offset = "0x160")]
	private bool _autoPlay;

	[Token(Token = "0x4000F53")]
	[FieldOffset(Offset = "0x168")]
	private double _currentBet;

	[Token(Token = "0x4000F54")]
	[FieldOffset(Offset = "0x170")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x170001BD")]
	public string MainSectionName
	{
		[Token(Token = "0x600103D")]
		[Address(RVA = "0xAD4EB4", Offset = "0xAD4EB4", VA = "0xAD4EB4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001BE")]
	public string PickedAnimBoolName
	{
		[Token(Token = "0x600103E")]
		[Address(RVA = "0xAD4EBC", Offset = "0xAD4EBC", VA = "0xAD4EBC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001BF")]
	public string DescriptionLocalizationKey
	{
		[Token(Token = "0x600103F")]
		[Address(RVA = "0xAD4EC4", Offset = "0xAD4EC4", VA = "0xAD4EC4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001C0")]
	public string TotalPicksLocalizationKey
	{
		[Token(Token = "0x6001040")]
		[Address(RVA = "0xAD4ECC", Offset = "0xAD4ECC", VA = "0xAD4ECC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001C1")]
	public List<Pick> GamePicks
	{
		[Token(Token = "0x6001041")]
		[Address(RVA = "0xAD4ED4", Offset = "0xAD4ED4", VA = "0xAD4ED4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001042")]
		[Address(RVA = "0xAD4EDC", Offset = "0xAD4EDC", VA = "0xAD4EDC")]
		set
		{
		}
	}

	[Token(Token = "0x170001C2")]
	public HashSet<Button> RemainingButtons
	{
		[Token(Token = "0x6001043")]
		[Address(RVA = "0xAD4EE4", Offset = "0xAD4EE4", VA = "0xAD4EE4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001044")]
		[Address(RVA = "0xAD4EEC", Offset = "0xAD4EEC", VA = "0xAD4EEC")]
		set
		{
		}
	}

	[Token(Token = "0x170001C3")]
	public BonusGameUIHandler UIHandler
	{
		[Token(Token = "0x6001045")]
		[Address(RVA = "0xAD4EF4", Offset = "0xAD4EF4", VA = "0xAD4EF4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001046")]
		[Address(RVA = "0xAD4EFC", Offset = "0xAD4EFC", VA = "0xAD4EFC")]
		set
		{
		}
	}

	[Token(Token = "0x170001C4")]
	public Paytable MainTable
	{
		[Token(Token = "0x6001047")]
		[Address(RVA = "0xAD4F04", Offset = "0xAD4F04", VA = "0xAD4F04")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001C5")]
	public int MaxPicks
	{
		[Token(Token = "0x6001048")]
		[Address(RVA = "0xAD4F0C", Offset = "0xAD4F0C", VA = "0xAD4F0C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001C6")]
	public int CurrentPickIndex
	{
		[Token(Token = "0x6001049")]
		[Address(RVA = "0xAD4F14", Offset = "0xAD4F14", VA = "0xAD4F14")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001C7")]
	public bool AutoPlay
	{
		[Token(Token = "0x600104A")]
		[Address(RVA = "0xAD4F24", Offset = "0xAD4F24", VA = "0xAD4F24")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001C8")]
	public double CurrentBet
	{
		[Token(Token = "0x600104B")]
		[Address(RVA = "0xAD4F2C", Offset = "0xAD4F2C", VA = "0xAD4F2C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600103C")]
	[Address(RVA = "0xAD4DF0", Offset = "0xAD4DF0", VA = "0xAD4DF0")]
	public MultiChoicePicker()
	{
	}

	[Token(Token = "0x600104C")]
	[Address(RVA = "0xAD4F34", Offset = "0xAD4F34", VA = "0xAD4F34", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600104D")]
	[Address(RVA = "0xAD4FD8", Offset = "0xAD4FD8", VA = "0xAD4FD8", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600104E")]
	[Address(RVA = "0xAD5080", Offset = "0xAD5080", VA = "0xAD5080", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x600104F")]
	[Address(RVA = "0xAD50B8", Offset = "0xAD50B8", VA = "0xAD50B8")]
	private void OnButtonClick(int buttonIndex, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x6001050")]
	[Address(RVA = "0xAD56B8", Offset = "0xAD56B8", VA = "0xAD56B8")]
	public PickType GetPickType(string pickName, out ChoiceData result)
	{
		return default;
	}

	[Token(Token = "0x6001051")]
	[Address(RVA = "0xAD5804", Offset = "0xAD5804", VA = "0xAD5804")]
	public void DisplayButtonPick(Button button, PickType pickType, long pickValue)
	{
	}
}
