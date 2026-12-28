using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200028E")]
public class GateawayPicker : BonusGame
{
	[Serializable]
	[Token(Token = "0x200028F")]
	public class ChoiceData
	{
		[Token(Token = "0x4000EBB")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4000EBC")]
		[FieldOffset(Offset = "0x18")]
		public int Value;

		[Token(Token = "0x6001002")]
		[Address(RVA = "0x19066D0", Offset = "0x19066D0", VA = "0x19066D0")]
		public ChoiceData()
		{
		}
	}

	[Token(Token = "0x2000BAE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B9F0", Offset = "0x82B9F0")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A5D")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A5E")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A5F")]
		[FieldOffset(Offset = "0x20")]
		internal GateawayPicker _0024this;

		[Token(Token = "0x4003A60")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003A61")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A62")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A9D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F00")]
			[Address(RVA = "0x19059E4", Offset = "0x19059E4", VA = "0x19059E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A9E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F01")]
			[Address(RVA = "0x19059EC", Offset = "0x19059EC", VA = "0x19059EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EFE")]
		[Address(RVA = "0x1904EF8", Offset = "0x1904EF8", VA = "0x1904EF8")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004EFF")]
		[Address(RVA = "0x1905608", Offset = "0x1905608", VA = "0x1905608", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F02")]
		[Address(RVA = "0x19059F4", Offset = "0x19059F4", VA = "0x19059F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F03")]
		[Address(RVA = "0x19059F8", Offset = "0x19059F8", VA = "0x19059F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BAF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82BA50", Offset = "0x82BA50")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BB1")]
		private sealed class _003CHandleBonusGame_003Ec__AnonStorey3
		{
			[Token(Token = "0x4003A75")]
			[FieldOffset(Offset = "0x10")]
			internal BonusGameOutcome outcome;

			[Token(Token = "0x4003A76")]
			[FieldOffset(Offset = "0x18")]
			internal BonusGameParameters parameters;

			[Token(Token = "0x4003A77")]
			[FieldOffset(Offset = "0x20")]
			internal _003CHandleBonusGame_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004F10")]
			[Address(RVA = "0x1905500", Offset = "0x1905500", VA = "0x1905500")]
			public _003CHandleBonusGame_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x6004F11")]
			[Address(RVA = "0x1905590", Offset = "0x1905590", VA = "0x1905590")]
			internal void _003C_003Em__0(string name, GameObject choice)
			{
			}
		}

		[Token(Token = "0x4003A63")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A64")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A65")]
		[FieldOffset(Offset = "0x20")]
		internal GateawayPicker _0024this;

		[Token(Token = "0x4003A66")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003A67")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A68")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4003A69")]
		[FieldOffset(Offset = "0x38")]
		private _003CHandleBonusGame_003Ec__AnonStorey3 _0024locvar0;

		[Token(Token = "0x17000A9F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F06")]
			[Address(RVA = "0x1905508", Offset = "0x1905508", VA = "0x1905508", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AA0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F07")]
			[Address(RVA = "0x1905510", Offset = "0x1905510", VA = "0x1905510", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F04")]
		[Address(RVA = "0x1904F9C", Offset = "0x1904F9C", VA = "0x1904F9C")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F05")]
		[Address(RVA = "0x19050F8", Offset = "0x19050F8", VA = "0x19050F8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F08")]
		[Address(RVA = "0x1905518", Offset = "0x1905518", VA = "0x1905518", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F09")]
		[Address(RVA = "0x190552C", Offset = "0x190552C", VA = "0x190552C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82BAB0", Offset = "0x82BAB0")]
	private sealed class _003COnPickDoneRoutine_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BB2")]
		private sealed class _003COnPickDoneRoutine_003Ec__AnonStorey4
		{
			[Token(Token = "0x4003A78")]
			[FieldOffset(Offset = "0x10")]
			internal string rollResult;

			[Token(Token = "0x4003A79")]
			[FieldOffset(Offset = "0x18")]
			internal _003COnPickDoneRoutine_003Ec__Iterator2 _003C_003Ef__ref_00242;

			[Token(Token = "0x6004F12")]
			[Address(RVA = "0x1906390", Offset = "0x1906390", VA = "0x1906390")]
			public _003COnPickDoneRoutine_003Ec__AnonStorey4()
			{
			}

			[Token(Token = "0x6004F13")]
			[Address(RVA = "0x19065B8", Offset = "0x19065B8", VA = "0x19065B8")]
			internal bool _003C_003Em__0(ChoiceData x)
			{
				return default;
			}

			[Token(Token = "0x6004F14")]
			[Address(RVA = "0x1906644", Offset = "0x1906644", VA = "0x1906644")]
			internal bool _003C_003Em__1(ChoiceData x)
			{
				return default;
			}
		}

		[Token(Token = "0x4003A6A")]
		[FieldOffset(Offset = "0x10")]
		internal PickPaytableSection _003Csection_003E__1;

		[Token(Token = "0x4003A6B")]
		[FieldOffset(Offset = "0x18")]
		internal Text _003Ctext_003E__0;

		[Token(Token = "0x4003A6C")]
		[FieldOffset(Offset = "0x20")]
		internal GameObject choice;

		[Token(Token = "0x4003A6D")]
		[FieldOffset(Offset = "0x28")]
		internal ChoiceData _003Cresult_003E__0;

		[Token(Token = "0x4003A6E")]
		[FieldOffset(Offset = "0x30")]
		internal Animator _003Canimator_003E__2;

		[Token(Token = "0x4003A6F")]
		[FieldOffset(Offset = "0x38")]
		internal string nameChoice;

		[Token(Token = "0x4003A70")]
		[FieldOffset(Offset = "0x40")]
		internal GateawayPicker _0024this;

		[Token(Token = "0x4003A71")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003A72")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A73")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x4003A74")]
		[FieldOffset(Offset = "0x58")]
		private _003COnPickDoneRoutine_003Ec__AnonStorey4 _0024locvar0;

		[Token(Token = "0x17000AA1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F0C")]
			[Address(RVA = "0x1906530", Offset = "0x1906530", VA = "0x1906530", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AA2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F0D")]
			[Address(RVA = "0x1906538", Offset = "0x1906538", VA = "0x1906538", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F0A")]
		[Address(RVA = "0x19050F0", Offset = "0x19050F0", VA = "0x19050F0")]
		[DebuggerHidden]
		public _003COnPickDoneRoutine_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004F0B")]
		[Address(RVA = "0x1905A5C", Offset = "0x1905A5C", VA = "0x1905A5C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F0E")]
		[Address(RVA = "0x1906540", Offset = "0x1906540", VA = "0x1906540", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F0F")]
		[Address(RVA = "0x1906554", Offset = "0x1906554", VA = "0x1906554", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000EA2")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private string _pickPaytableSectionName;

	[Token(Token = "0x4000EA3")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private string _extraPickPaytableSectionName;

	[Token(Token = "0x4000EA4")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private int _thresholdTriggerExtraPick;

	[Token(Token = "0x4000EA5")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private List<ChoiceData> _pickIncreases;

	[Token(Token = "0x4000EA6")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private List<ChoiceData> _spinIncreases;

	[Token(Token = "0x4000EA7")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private BonusGame _bonusGameHandler;

	[Token(Token = "0x4000EA8")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private PickerSpawner _pickersSpawner;

	[Token(Token = "0x4000EA9")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private string _pickerPressedTrigger;

	[Token(Token = "0x4000EAA")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private string _pickerEndState;

	[Token(Token = "0x4000EAB")]
	[FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82B84C", Offset = "0x82B84C")]
	[ReadOnly]
	[SerializeField]
	private string _extraPicksUniqueLocalizationKey;

	[Token(Token = "0x4000EAC")]
	[FieldOffset(Offset = "0xE0")]
	[ReadOnly]
	[SerializeField]
	private string _extraPicksMultipleLocalizationKey;

	[Token(Token = "0x4000EAD")]
	[FieldOffset(Offset = "0xE8")]
	[ReadOnly]
	[SerializeField]
	private string _extraFreeSpinsUniqueLocalizationKey;

	[Token(Token = "0x4000EAE")]
	[FieldOffset(Offset = "0xF0")]
	[ReadOnly]
	[SerializeField]
	private string _extraFreeSpinsMultipleLocalizationKey;

	[Token(Token = "0x4000EAF")]
	[FieldOffset(Offset = "0xF8")]
	[ReadOnly]
	[SerializeField]
	private string _pickInstructionKey;

	[Token(Token = "0x4000EB0")]
	[FieldOffset(Offset = "0x100")]
	[ReadOnly]
	[SerializeField]
	private string _pickDescriptionKey;

	[Token(Token = "0x4000EB1")]
	[FieldOffset(Offset = "0x108")]
	private int _picksLeft;

	[Token(Token = "0x4000EB2")]
	[FieldOffset(Offset = "0x10C")]
	private int _picksDone;

	[Token(Token = "0x4000EB3")]
	[FieldOffset(Offset = "0x110")]
	private int _extraPicksSelections;

	[Token(Token = "0x4000EB4")]
	[FieldOffset(Offset = "0x114")]
	private int _freeSpins;

	[Token(Token = "0x4000EB5")]
	[FieldOffset(Offset = "0x118")]
	private int _pickerEndStateHash;

	[Token(Token = "0x4000EB6")]
	[FieldOffset(Offset = "0x11C")]
	private int _maxPicks;

	[Token(Token = "0x4000EB7")]
	[FieldOffset(Offset = "0x120")]
	private Paytable _mainTable;

	[Token(Token = "0x4000EB8")]
	[FieldOffset(Offset = "0x128")]
	private GateawayPickerUIHandler _uiHandler;

	[Token(Token = "0x4000EB9")]
	[FieldOffset(Offset = "0x130")]
	private SimpleRoutine _pickDoneRoutine;

	[Token(Token = "0x4000EBA")]
	[FieldOffset(Offset = "0x138")]
	private bool _autoPlay;

	[Token(Token = "0x6000FFC")]
	[Address(RVA = "0x1904D6C", Offset = "0x1904D6C", VA = "0x1904D6C")]
	public GateawayPicker()
	{
	}

	[Token(Token = "0x6000FFD")]
	[Address(RVA = "0x1904E54", Offset = "0x1904E54", VA = "0x1904E54", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}

	[Token(Token = "0x6000FFE")]
	[Address(RVA = "0x1904E5C", Offset = "0x1904E5C", VA = "0x1904E5C", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000FFF")]
	[Address(RVA = "0x1904F00", Offset = "0x1904F00", VA = "0x1904F00", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001000")]
	[Address(RVA = "0x1904FA4", Offset = "0x1904FA4", VA = "0x1904FA4")]
	private void OnPickDone(BonusGameOutcome outcome, double bet, string nameChoice, GameObject choice)
	{
	}

	[Token(Token = "0x6001001")]
	[Address(RVA = "0x1905050", Offset = "0x1905050", VA = "0x1905050")]
	[DebuggerHidden]
	private IEnumerator OnPickDoneRoutine(BonusGameOutcome outcome, double bet, string nameChoice, GameObject choice)
	{
		return null;
	}
}
