using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20002AB")]
public class RacePicker : BonusGame
{
	[Token(Token = "0x2000BE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D76C", Offset = "0x82D76C")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B7E")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B7F")]
		[FieldOffset(Offset = "0x18")]
		internal RacePicker _0024this;

		[Token(Token = "0x4003B80")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003B81")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B82")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000AD7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FDB")]
			[Address(RVA = "0x99C7A8", Offset = "0x99C7A8", VA = "0x99C7A8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AD8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FDC")]
			[Address(RVA = "0x99C7B0", Offset = "0x99C7B0", VA = "0x99C7B0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FD9")]
		[Address(RVA = "0x99B18C", Offset = "0x99B18C", VA = "0x99B18C")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004FDA")]
		[Address(RVA = "0x99C0EC", Offset = "0x99C0EC", VA = "0x99C0EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FDD")]
		[Address(RVA = "0x99C7B8", Offset = "0x99C7B8", VA = "0x99C7B8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FDE")]
		[Address(RVA = "0x99C7BC", Offset = "0x99C7BC", VA = "0x99C7BC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BE1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D7CC", Offset = "0x82D7CC")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BE2")]
		private sealed class _003CHandleBonusGame_003Ec__AnonStorey3
		{
			[Token(Token = "0x4003B8D")]
			[FieldOffset(Offset = "0x10")]
			internal BonusGameOutcome outcome;

			[Token(Token = "0x4003B8E")]
			[FieldOffset(Offset = "0x18")]
			internal BonusGameParameters parameters;

			[Token(Token = "0x4003B8F")]
			[FieldOffset(Offset = "0x20")]
			internal _003CHandleBonusGame_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004FE5")]
			[Address(RVA = "0x99BFCC", Offset = "0x99BFCC", VA = "0x99BFCC")]
			public _003CHandleBonusGame_003Ec__AnonStorey3()
			{
			}
		}

		[Token(Token = "0x4003B83")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003B84")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B85")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CautoplayIndex_003E__0;

		[Token(Token = "0x4003B86")]
		[FieldOffset(Offset = "0x28")]
		internal List<Button>.Enumerator _0024locvar1;

		[Token(Token = "0x4003B87")]
		[FieldOffset(Offset = "0x40")]
		internal long _003Cresult_003E__1;

		[Token(Token = "0x4003B88")]
		[FieldOffset(Offset = "0x48")]
		internal RacePicker _0024this;

		[Token(Token = "0x4003B89")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003B8A")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B8B")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x4003B8C")]
		[FieldOffset(Offset = "0x60")]
		private _003CHandleBonusGame_003Ec__AnonStorey3 _0024locvar2;

		[Token(Token = "0x17000AD9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FE1")]
			[Address(RVA = "0x99BFDC", Offset = "0x99BFDC", VA = "0x99BFDC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ADA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FE2")]
			[Address(RVA = "0x99BFE4", Offset = "0x99BFE4", VA = "0x99BFE4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FDF")]
		[Address(RVA = "0x99B230", Offset = "0x99B230", VA = "0x99B230")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004FE0")]
		[Address(RVA = "0x99B678", Offset = "0x99B678", VA = "0x99B678", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FE3")]
		[Address(RVA = "0x99BFEC", Offset = "0x99BFEC", VA = "0x99BFEC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FE4")]
		[Address(RVA = "0x99C000", Offset = "0x99C000", VA = "0x99C000", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000FF7")]
	[FieldOffset(Offset = "0x90")]
	public int StartingNumberOfPicks;

	[Token(Token = "0x4000FF8")]
	[FieldOffset(Offset = "0x98")]
	public string MainSectionName;

	[Token(Token = "0x4000FF9")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4000FFA")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private string _goAnimBoolName;

	[Token(Token = "0x4000FFB")]
	[FieldOffset(Offset = "0xB0")]
	public List<Button> ChoiceButtons;

	[Token(Token = "0x4000FFC")]
	[FieldOffset(Offset = "0xB8")]
	public BaseRacePickerVisual VisualRacingComponent;

	[Token(Token = "0x4000FFD")]
	[FieldOffset(Offset = "0xC0")]
	public SchedulerEvent OnRaceStartAnim;

	[Token(Token = "0x4000FFE")]
	[FieldOffset(Offset = "0xC8")]
	public SchedulerEvent OnRaceEndAnim;

	[Token(Token = "0x4000FFF")]
	[FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82D6C8", Offset = "0x82D6C8")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4001000")]
	[FieldOffset(Offset = "0xD8")]
	[ReadOnly]
	[SerializeField]
	private string _picksLeftLocalizationKey;

	[Token(Token = "0x4001001")]
	[FieldOffset(Offset = "0xE0")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4001002")]
	[FieldOffset(Offset = "0xE8")]
	private Paytable _mainTable;

	[Token(Token = "0x4001003")]
	[FieldOffset(Offset = "0xF0")]
	private PickPaytableSection _currentGameSection;

	[Token(Token = "0x4001004")]
	[FieldOffset(Offset = "0xF8")]
	private int _picksLeft;

	[Token(Token = "0x4001005")]
	[FieldOffset(Offset = "0xFC")]
	private bool _autoPlay;

	[Token(Token = "0x4001006")]
	[FieldOffset(Offset = "0x100")]
	private List<uint> _usedPicks;

	[Token(Token = "0x4001007")]
	[FieldOffset(Offset = "0x108")]
	private List<long> _results;

	[Token(Token = "0x60010AB")]
	[Address(RVA = "0x99B010", Offset = "0x99B010", VA = "0x99B010")]
	public RacePicker()
	{
	}

	[Token(Token = "0x60010AC")]
	[Address(RVA = "0x99B100", Offset = "0x99B100", VA = "0x99B100", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010AD")]
	[Address(RVA = "0x99B194", Offset = "0x99B194", VA = "0x99B194", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010AE")]
	[Address(RVA = "0x99B238", Offset = "0x99B238", VA = "0x99B238", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x60010AF")]
	[Address(RVA = "0x99B270", Offset = "0x99B270", VA = "0x99B270")]
	private void OnButtonClick(int i, BonusGameOutcome outcome, double bet)
	{
	}
}
