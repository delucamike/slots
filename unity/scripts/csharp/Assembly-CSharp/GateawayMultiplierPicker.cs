using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200028C")]
public class GateawayMultiplierPicker : BonusGame
{
	[Token(Token = "0x200028D")]
	private enum GateawayMultiplierPickerStep
	{
		[Token(Token = "0x4000E9F")]
		None,
		[Token(Token = "0x4000EA0")]
		FreeSpinsSelected,
		[Token(Token = "0x4000EA1")]
		MultiplierSelected
	}

	[Token(Token = "0x2000BAA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B68C", Offset = "0x82B68C")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A42")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A43")]
		[FieldOffset(Offset = "0x18")]
		internal GateawayMultiplierPicker _0024this;

		[Token(Token = "0x4003A44")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003A45")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A46")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A97")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EEC")]
			[Address(RVA = "0x1904CF4", Offset = "0x1904CF4", VA = "0x1904CF4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A98")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EED")]
			[Address(RVA = "0x1904CFC", Offset = "0x1904CFC", VA = "0x1904CFC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EEA")]
		[Address(RVA = "0x19026E4", Offset = "0x19026E4", VA = "0x19026E4")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004EEB")]
		[Address(RVA = "0x1904640", Offset = "0x1904640", VA = "0x1904640", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EEE")]
		[Address(RVA = "0x1904D04", Offset = "0x1904D04", VA = "0x1904D04", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EEF")]
		[Address(RVA = "0x1904D08", Offset = "0x1904D08", VA = "0x1904D08", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BAB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B6EC", Offset = "0x82B6EC")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A47")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A48")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A49")]
		[FieldOffset(Offset = "0x20")]
		internal GateawayMultiplierPicker _0024this;

		[Token(Token = "0x4003A4A")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003A4B")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A4C")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A99")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EF2")]
			[Address(RVA = "0x19045B8", Offset = "0x19045B8", VA = "0x19045B8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A9A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EF3")]
			[Address(RVA = "0x19045C0", Offset = "0x19045C0", VA = "0x19045C0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EF0")]
		[Address(RVA = "0x1902788", Offset = "0x1902788", VA = "0x1902788")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004EF1")]
		[Address(RVA = "0x1903870", Offset = "0x1903870", VA = "0x1903870", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EF4")]
		[Address(RVA = "0x19045C8", Offset = "0x19045C8", VA = "0x19045C8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EF5")]
		[Address(RVA = "0x19045DC", Offset = "0x19045DC", VA = "0x19045DC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BAC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B74C", Offset = "0x82B74C")]
	private sealed class _003CDisplayOtherChoices_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A4D")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Cindex_003E__0;

		[Token(Token = "0x4003A4E")]
		[FieldOffset(Offset = "0x18")]
		internal Button[] buttons;

		[Token(Token = "0x4003A4F")]
		[FieldOffset(Offset = "0x20")]
		internal Button[] _0024locvar0;

		[Token(Token = "0x4003A50")]
		[FieldOffset(Offset = "0x28")]
		internal int _0024locvar1;

		[Token(Token = "0x4003A51")]
		[FieldOffset(Offset = "0x30")]
		internal Button _003Cbutton_003E__1;

		[Token(Token = "0x4003A52")]
		[FieldOffset(Offset = "0x38")]
		internal Button selectedButton;

		[Token(Token = "0x4003A53")]
		[FieldOffset(Offset = "0x40")]
		internal int[] values;

		[Token(Token = "0x4003A54")]
		[FieldOffset(Offset = "0x48")]
		internal int _003Cvalue_003E__2;

		[Token(Token = "0x4003A55")]
		[FieldOffset(Offset = "0x4C")]
		internal int selectedValue;

		[Token(Token = "0x4003A56")]
		[FieldOffset(Offset = "0x50")]
		internal string formatText;

		[Token(Token = "0x4003A57")]
		[FieldOffset(Offset = "0x58")]
		internal GateawayMultiplierPicker _0024this;

		[Token(Token = "0x4003A58")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003A59")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A5A")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000A9B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EF8")]
			[Address(RVA = "0x19037E8", Offset = "0x19037E8", VA = "0x19037E8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A9C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EF9")]
			[Address(RVA = "0x19037F0", Offset = "0x19037F0", VA = "0x19037F0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EF6")]
		[Address(RVA = "0x1902A5C", Offset = "0x1902A5C", VA = "0x1902A5C")]
		[DebuggerHidden]
		public _003CDisplayOtherChoices_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004EF7")]
		[Address(RVA = "0x19035A8", Offset = "0x19035A8", VA = "0x19035A8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EFA")]
		[Address(RVA = "0x19037F8", Offset = "0x19037F8", VA = "0x19037F8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EFB")]
		[Address(RVA = "0x190380C", Offset = "0x190380C", VA = "0x190380C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E79")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82B410", Offset = "0x82B410")]
	[SerializeField]
	private string _freeSpinsPaytableSectionName;

	[Token(Token = "0x4000E7A")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private string _multipliersPaytableSectionName;

	[Token(Token = "0x4000E7B")]
	[FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82B46C", Offset = "0x82B46C")]
	[SerializeField]
	private GameObject _freeSpinsButtonsGroup;

	[Token(Token = "0x4000E7C")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private GameObject _multipliersButtonsGroup;

	[Token(Token = "0x4000E7D")]
	[FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82B4C8", Offset = "0x82B4C8")]
	[SerializeField]
	private GameObject _vfxFreeSpins;

	[Token(Token = "0x4000E7E")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private GameObject _vfxMultipliers;

	[Token(Token = "0x4000E7F")]
	[FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x82B524", Offset = "0x82B524")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4000E80")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private string _notPickedAnimBoolName;

	[Token(Token = "0x4000E81")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private float _timeBetweenDisableButtons;

	[Token(Token = "0x4000E82")]
	[FieldOffset(Offset = "0xD4")]
	[SerializeField]
	private float _timeBeforeResetButtons;

	[Token(Token = "0x4000E83")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private BonusGame _bonusGameHandler;

	[Token(Token = "0x4000E84")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _bonusMultiplierText;

	[Token(Token = "0x4000E85")]
	[FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82B5C0", Offset = "0x82B5C0")]
	[SerializeField]
	private string _freeSpinsLocalizationKey;

	[Token(Token = "0x4000E86")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private string _multiplierLocalizationKey;

	[Token(Token = "0x4000E87")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private string _freespinsDesc1Key;

	[Token(Token = "0x4000E88")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private string _freespinsDesc2Key;

	[Token(Token = "0x4000E89")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private string _instructionKey;

	[Token(Token = "0x4000E8A")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private string _bonusMultiplierKey;

	[Token(Token = "0x4000E8B")]
	[FieldOffset(Offset = "0x118")]
	private GateawayMultiplierPickerStep _step;

	[Token(Token = "0x4000E8C")]
	[FieldOffset(Offset = "0x120")]
	private Button[] _freeSpinButtons;

	[Token(Token = "0x4000E8D")]
	[FieldOffset(Offset = "0x128")]
	private Button[] _multiplierButtons;

	[Token(Token = "0x4000E8E")]
	[FieldOffset(Offset = "0x130")]
	private Button _selectedFreeSpinButton;

	[Token(Token = "0x4000E8F")]
	[FieldOffset(Offset = "0x138")]
	private Button _selectedMultiplierButton;

	[Token(Token = "0x4000E90")]
	[FieldOffset(Offset = "0x140")]
	private int _freeSpins;

	[Token(Token = "0x4000E91")]
	[FieldOffset(Offset = "0x144")]
	private int _multiplier;

	[Token(Token = "0x4000E92")]
	[FieldOffset(Offset = "0x148")]
	private int[] _freeSpinsValues;

	[Token(Token = "0x4000E93")]
	[FieldOffset(Offset = "0x150")]
	private int[] _multiplierValues;

	[Token(Token = "0x4000E94")]
	[FieldOffset(Offset = "0x158")]
	private Paytable _mainTable;

	[Token(Token = "0x4000E95")]
	[FieldOffset(Offset = "0x160")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000E96")]
	[FieldOffset(Offset = "0x168")]
	private PickPaytableSection _freeSpinSection;

	[Token(Token = "0x4000E97")]
	[FieldOffset(Offset = "0x170")]
	private PickPaytableSection _multiplierSection;

	[Token(Token = "0x4000E98")]
	[FieldOffset(Offset = "0x178")]
	private GateawayPickerUIHandler _uiHandler;

	[Token(Token = "0x4000E99")]
	[FieldOffset(Offset = "0x180")]
	private CurrencyLoggingCategory _lastChoiceCurrency;

	[Token(Token = "0x4000E9A")]
	[FieldOffset(Offset = "0x184")]
	private bool _autoPlay;

	[Token(Token = "0x4000E9B")]
	[FieldOffset(Offset = "0x185")]
	private bool _isPicking;

	[Token(Token = "0x4000E9C")]
	private const int _kNbMaxPicks = 2;

	[Token(Token = "0x4000E9D")]
	[FieldOffset(Offset = "0x188")]
	private int _picksDone;

	[Token(Token = "0x170001BA")]
	public int Multiplier
	{
		[Token(Token = "0x6000FEA")]
		[Address(RVA = "0x1902550", Offset = "0x1902550", VA = "0x1902550")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000FE9")]
	[Address(RVA = "0x190245C", Offset = "0x190245C", VA = "0x190245C")]
	public GateawayMultiplierPicker()
	{
	}

	[Token(Token = "0x6000FEB")]
	[Address(RVA = "0x1902558", Offset = "0x1902558", VA = "0x1902558")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FEC")]
	[Address(RVA = "0x1902658", Offset = "0x1902658", VA = "0x1902658", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000FED")]
	[Address(RVA = "0x19026EC", Offset = "0x19026EC", VA = "0x19026EC", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000FEE")]
	[Address(RVA = "0x1902790", Offset = "0x1902790", VA = "0x1902790")]
	private void RecoverPickValues(PickPaytableSection section, ref int[] values)
	{
	}

	[Token(Token = "0x6000FEF")]
	[Address(RVA = "0x1902978", Offset = "0x1902978", VA = "0x1902978")]
	[DebuggerHidden]
	private IEnumerator DisplayOtherChoices(string formatText, int selectedValue, int[] values, Button selectedButton, Button[] buttons)
	{
		return null;
	}

	[Token(Token = "0x6000FF0")]
	[Address(RVA = "0x1902A64", Offset = "0x1902A64", VA = "0x1902A64")]
	private void ClickARandomButton()
	{
	}

	[Token(Token = "0x6000FF1")]
	[Address(RVA = "0x1902A6C", Offset = "0x1902A6C", VA = "0x1902A6C")]
	private void OnButtonClick(Button button)
	{
	}

	[Token(Token = "0x6000FF2")]
	[Address(RVA = "0x1902D08", Offset = "0x1902D08", VA = "0x1902D08")]
	private void OnButtonChange(Button button, string formatTextButton, int value, string state, bool interactable)
	{
	}

	[Token(Token = "0x6000FF3")]
	[Address(RVA = "0x1902D4C", Offset = "0x1902D4C", VA = "0x1902D4C")]
	private void UpdateButtonText(Button button, string formatTextButton, int value)
	{
	}

	[Token(Token = "0x6000FF4")]
	[Address(RVA = "0x1902FA8", Offset = "0x1902FA8", VA = "0x1902FA8")]
	private void UpdateButtonState(Button button, string state, bool interactable)
	{
	}

	[Token(Token = "0x6000FF5")]
	[Address(RVA = "0x19030F4", Offset = "0x19030F4", VA = "0x19030F4")]
	private void ResetButtons(Button[] buttons)
	{
	}

	[Token(Token = "0x6000FF6")]
	[Address(RVA = "0x1903300", Offset = "0x1903300", VA = "0x1903300")]
	private void AddButtonsListener(Button[] buttons)
	{
	}

	[Token(Token = "0x6000FF7")]
	[Address(RVA = "0x1902C54", Offset = "0x1902C54", VA = "0x1902C54")]
	private void RemoveButtonsListener(Button[] buttons)
	{
	}

	[Token(Token = "0x6000FF8")]
	[Address(RVA = "0x19034D0", Offset = "0x19034D0", VA = "0x19034D0")]
	private void DisableButtons(Button[] buttons)
	{
	}

	[Token(Token = "0x6000FF9")]
	[Address(RVA = "0x1903554", Offset = "0x1903554", VA = "0x1903554")]
	private void OnButtonFreeSpinSelected(long value)
	{
	}

	[Token(Token = "0x6000FFA")]
	[Address(RVA = "0x1903564", Offset = "0x1903564", VA = "0x1903564")]
	private void OnButtonMultiplierSelected(long value)
	{
	}

	[Token(Token = "0x6000FFB")]
	[Address(RVA = "0x1903574", Offset = "0x1903574", VA = "0x1903574", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
