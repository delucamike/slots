using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000296")]
public class Match3Picker : BonusGame
{
	[Token(Token = "0x2000BBF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C300", Offset = "0x82C300")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003ABF")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003AC0")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003AC1")]
		[FieldOffset(Offset = "0x20")]
		internal Match3Picker _0024this;

		[Token(Token = "0x4003AC2")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003AC3")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003AC4")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000AB1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F4A")]
			[Address(RVA = "0x194AFF0", Offset = "0x194AFF0", VA = "0x194AFF0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AB2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F4B")]
			[Address(RVA = "0x194AFF8", Offset = "0x194AFF8", VA = "0x194AFF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F48")]
		[Address(RVA = "0x194928C", Offset = "0x194928C", VA = "0x194928C")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F49")]
		[Address(RVA = "0x194AA74", Offset = "0x194AA74", VA = "0x194AA74", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F4C")]
		[Address(RVA = "0x194B000", Offset = "0x194B000", VA = "0x194B000", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F4D")]
		[Address(RVA = "0x194B004", Offset = "0x194B004", VA = "0x194B004", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C360", Offset = "0x82C360")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003AC5")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003AC6")]
		[FieldOffset(Offset = "0x18")]
		internal PickerItem[] _0024locvar0;

		[Token(Token = "0x4003AC7")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4003AC8")]
		[FieldOffset(Offset = "0x28")]
		internal List<PickerItem>.Enumerator _0024locvar2;

		[Token(Token = "0x4003AC9")]
		[FieldOffset(Offset = "0x40")]
		internal long _003Ctotal_003E__1;

		[Token(Token = "0x4003ACA")]
		[FieldOffset(Offset = "0x48")]
		internal Match3Picker _0024this;

		[Token(Token = "0x4003ACB")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003ACC")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003ACD")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000AB3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F50")]
			[Address(RVA = "0x194A86C", Offset = "0x194A86C", VA = "0x194A86C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AB4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F51")]
			[Address(RVA = "0x194A874", Offset = "0x194A874", VA = "0x194A874", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F4E")]
		[Address(RVA = "0x1949320", Offset = "0x1949320", VA = "0x1949320")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F4F")]
		[Address(RVA = "0x194A3CC", Offset = "0x194A3CC", VA = "0x194A3CC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F52")]
		[Address(RVA = "0x194A87C", Offset = "0x194A87C", VA = "0x194A87C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F53")]
		[Address(RVA = "0x194A890", Offset = "0x194A890", VA = "0x194A890", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BC1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82C3C0", Offset = "0x82C3C0")]
	private sealed class _003CHandleEndGame_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003ACE")]
		[FieldOffset(Offset = "0x10")]
		internal Match3Picker _0024this;

		[Token(Token = "0x4003ACF")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003AD0")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003AD1")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000AB5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F56")]
			[Address(RVA = "0x194A9EC", Offset = "0x194A9EC", VA = "0x194A9EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AB6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F57")]
			[Address(RVA = "0x194A9F4", Offset = "0x194A9F4", VA = "0x194A9F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F54")]
		[Address(RVA = "0x194A258", Offset = "0x194A258", VA = "0x194A258")]
		[DebuggerHidden]
		public _003CHandleEndGame_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004F55")]
		[Address(RVA = "0x194A8F4", Offset = "0x194A8F4", VA = "0x194A8F4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F58")]
		[Address(RVA = "0x194A9FC", Offset = "0x194A9FC", VA = "0x194A9FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F59")]
		[Address(RVA = "0x194AA10", Offset = "0x194AA10", VA = "0x194AA10", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000EF8")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82C128", Offset = "0x82C128")]
	[SerializeField]
	private GameObject _content;

	[Token(Token = "0x4000EF9")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private string _bonusOddsSectionName;

	[Token(Token = "0x4000EFA")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private string _mlpPicksSectionName;

	[Token(Token = "0x4000EFB")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private string _picksPayoutSectionName;

	[Token(Token = "0x4000EFC")]
	[FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82C194", Offset = "0x82C194")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4000EFD")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private string _colorIndexAnimParamName;

	[Token(Token = "0x4000EFE")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private float _postRevealDelay;

	[Token(Token = "0x4000EFF")]
	[FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82C200", Offset = "0x82C200")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4000F00")]
	[FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82C24C", Offset = "0x82C24C")]
	[ReadOnly]
	[SerializeField]
	private string _skipString;

	[Token(Token = "0x4000F01")]
	[FieldOffset(Offset = "0xD8")]
	[ReadOnly]
	[SerializeField]
	private string _bonusActivationPickName;

	[Token(Token = "0x4000F02")]
	[FieldOffset(Offset = "0xE0")]
	private PickerItem[] _pickerItems;

	[Token(Token = "0x4000F03")]
	[FieldOffset(Offset = "0xE8")]
	private bool _isBonusGameInProgress;

	[Token(Token = "0x4000F04")]
	[FieldOffset(Offset = "0xF0")]
	private BonusGameOutcome _bonusOutcome;

	[Token(Token = "0x4000F05")]
	[FieldOffset(Offset = "0xF8")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000F06")]
	[FieldOffset(Offset = "0x100")]
	private int _currentPickCount;

	[Token(Token = "0x4000F07")]
	[FieldOffset(Offset = "0x108")]
	private List<Pick> _gamePicks;

	[Token(Token = "0x4000F08")]
	[FieldOffset(Offset = "0x110")]
	private List<Pick> _remainingPicks;

	[Token(Token = "0x4000F09")]
	[FieldOffset(Offset = "0x118")]
	private List<PickerItem> _remainingPickerItems;

	[Token(Token = "0x4000F0A")]
	[FieldOffset(Offset = "0x120")]
	private string _winningSymbol;

	[Token(Token = "0x4000F0B")]
	[FieldOffset(Offset = "0x128")]
	private List<PickerItem> _matchedItems;

	[Token(Token = "0x4000F0C")]
	[FieldOffset(Offset = "0x130")]
	private BonusGameParameters _bonusParams;

	[Token(Token = "0x4000F0D")]
	[FieldOffset(Offset = "0x138")]
	private PickPaytableSection _bonusOddsSection;

	[Token(Token = "0x4000F0E")]
	[FieldOffset(Offset = "0x140")]
	private PickPaytableSection _mlpPicksSection;

	[Token(Token = "0x4000F0F")]
	[FieldOffset(Offset = "0x148")]
	private PickPaytableSection _picksPayoutSection;

	[Token(Token = "0x4000F10")]
	[FieldOffset(Offset = "0x150")]
	private Dictionary<string, Pick> _symbolPicks;

	[Token(Token = "0x4000F11")]
	[FieldOffset(Offset = "0x158")]
	private Dictionary<string, int> _symbolIndexes;

	[Token(Token = "0x4000F12")]
	[FieldOffset(Offset = "0x160")]
	private SpinController _spinController;

	[Token(Token = "0x4000F13")]
	private const float kPreVfxDelay = 0f;

	[Token(Token = "0x4000F14")]
	private const float kPostVfxDelay = 0.5f;

	[Token(Token = "0x4000F15")]
	private const int kRequiredMatchedItems = 3;

	[Token(Token = "0x170001BB")]
	private bool ShouldTriggerBonusGame
	{
		[Token(Token = "0x6001025")]
		[Address(RVA = "0x19490A0", Offset = "0x19490A0", VA = "0x19490A0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001024")]
	[Address(RVA = "0x1948FD0", Offset = "0x1948FD0", VA = "0x1948FD0")]
	public Match3Picker()
	{
	}

	[Token(Token = "0x6001026")]
	[Address(RVA = "0x1949144", Offset = "0x1949144", VA = "0x1949144")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001027")]
	[Address(RVA = "0x1949148", Offset = "0x1949148", VA = "0x1949148")]
	private void Start()
	{
	}

	[Token(Token = "0x6001028")]
	[Address(RVA = "0x19491EC", Offset = "0x19491EC", VA = "0x19491EC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001029")]
	[Address(RVA = "0x19491F0", Offset = "0x19491F0", VA = "0x19491F0", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600102A")]
	[Address(RVA = "0x1949294", Offset = "0x1949294", VA = "0x1949294", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600102B")]
	[Address(RVA = "0x1949328", Offset = "0x1949328", VA = "0x1949328", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x600102C")]
	[Address(RVA = "0x1949670", Offset = "0x1949670", VA = "0x1949670")]
	private void InitializeBonusGame(BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x600102D")]
	[Address(RVA = "0x19493B0", Offset = "0x19493B0", VA = "0x19493B0")]
	private void ResetPickerItems()
	{
	}

	[Token(Token = "0x600102E")]
	[Address(RVA = "0x1949A78", Offset = "0x1949A78", VA = "0x1949A78")]
	private void OnItemSelectedHandler(PickerItem itemPicked)
	{
	}

	[Token(Token = "0x600102F")]
	[Address(RVA = "0x194A1EC", Offset = "0x194A1EC", VA = "0x194A1EC")]
	[DebuggerHidden]
	private IEnumerator HandleEndGame()
	{
		return null;
	}

	[Token(Token = "0x6001030")]
	[Address(RVA = "0x1949FB0", Offset = "0x1949FB0", VA = "0x1949FB0")]
	private void ShowRemainingPicks()
	{
	}

	[Token(Token = "0x6001031")]
	[Address(RVA = "0x194A260", Offset = "0x194A260", VA = "0x194A260")]
	private void ReleaseBonusGameData()
	{
	}

	[Token(Token = "0x6001032")]
	[Address(RVA = "0x1949F60", Offset = "0x1949F60", VA = "0x1949F60")]
	private long GetAdjustedPickWinValue(PickWin pickWin)
	{
		return default;
	}
}
