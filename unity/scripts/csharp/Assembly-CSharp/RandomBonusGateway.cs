using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20002AF")]
public class RandomBonusGateway : BonusGame
{
	[Serializable]
	[Token(Token = "0x20002B0")]
	public class Choice
	{
		[Token(Token = "0x400102A")]
		[FieldOffset(Offset = "0x10")]
		public string PickValue;

		[Token(Token = "0x400102B")]
		[FieldOffset(Offset = "0x18")]
		public BonusGame Handler;

		[Token(Token = "0x400102C")]
		[FieldOffset(Offset = "0x20")]
		public string[] TextLocalizedStringParams;

		[Token(Token = "0x60010C1")]
		[Address(RVA = "0x99DED4", Offset = "0x99DED4", VA = "0x99DED4")]
		public Choice()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20002B1")]
	public class ChoiceButton
	{
		[Token(Token = "0x400102D")]
		[FieldOffset(Offset = "0x10")]
		public Button Button;

		[Token(Token = "0x400102E")]
		[FieldOffset(Offset = "0x18")]
		public Text Text;

		[Token(Token = "0x400102F")]
		[FieldOffset(Offset = "0x20")]
		public string OnPickedBool;

		[Token(Token = "0x4001030")]
		[FieldOffset(Offset = "0x28")]
		public string ButtonPickedAnimEndState;

		[Token(Token = "0x60010C2")]
		[Address(RVA = "0x99DF40", Offset = "0x99DF40", VA = "0x99DF40")]
		public ChoiceButton()
		{
		}
	}

	[Token(Token = "0x2000BE6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D984", Offset = "0x82D984")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B9E")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B9F")]
		[FieldOffset(Offset = "0x18")]
		internal RandomBonusGateway _0024this;

		[Token(Token = "0x4003BA0")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003BA1")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BA2")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000ADD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FF2")]
			[Address(RVA = "0x99DDB4", Offset = "0x99DDB4", VA = "0x99DDB4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ADE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FF3")]
			[Address(RVA = "0x99DDBC", Offset = "0x99DDBC", VA = "0x99DDBC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FF0")]
		[Address(RVA = "0x99CADC", Offset = "0x99CADC", VA = "0x99CADC")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004FF1")]
		[Address(RVA = "0x99D930", Offset = "0x99D930", VA = "0x99D930", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FF4")]
		[Address(RVA = "0x99DDC4", Offset = "0x99DDC4", VA = "0x99DDC4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FF5")]
		[Address(RVA = "0x99DDC8", Offset = "0x99DDC8", VA = "0x99DDC8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BE7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D9E4", Offset = "0x82D9E4")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BA3")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters _003CbonusParams_003E__0;

		[Token(Token = "0x4003BA4")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003BA5")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003BA6")]
		[FieldOffset(Offset = "0x28")]
		internal RandomBonusGateway _0024this;

		[Token(Token = "0x4003BA7")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003BA8")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BA9")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000ADF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FF8")]
			[Address(RVA = "0x99D8A8", Offset = "0x99D8A8", VA = "0x99D8A8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AE0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FF9")]
			[Address(RVA = "0x99D8B0", Offset = "0x99D8B0", VA = "0x99D8B0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FF6")]
		[Address(RVA = "0x99CB80", Offset = "0x99CB80", VA = "0x99CB80")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004FF7")]
		[Address(RVA = "0x99D2E0", Offset = "0x99D2E0", VA = "0x99D2E0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FFA")]
		[Address(RVA = "0x99D8B8", Offset = "0x99D8B8", VA = "0x99D8B8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FFB")]
		[Address(RVA = "0x99D8CC", Offset = "0x99D8CC", VA = "0x99D8CC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DA44", Offset = "0x82DA44")]
	private sealed class _003CButtonChosenRoutine_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BAA")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Ccount_003E__0;

		[Token(Token = "0x4003BAB")]
		[FieldOffset(Offset = "0x14")]
		internal int _003Cindex_003E__0;

		[Token(Token = "0x4003BAC")]
		[FieldOffset(Offset = "0x18")]
		internal ChoiceButton cBtn;

		[Token(Token = "0x4003BAD")]
		[FieldOffset(Offset = "0x20")]
		internal ChoiceButton[] _0024locvar0;

		[Token(Token = "0x4003BAE")]
		[FieldOffset(Offset = "0x28")]
		internal int _0024locvar1;

		[Token(Token = "0x4003BAF")]
		[FieldOffset(Offset = "0x2C")]
		internal int _003CendAnimHash_003E__1;

		[Token(Token = "0x4003BB0")]
		[FieldOffset(Offset = "0x30")]
		internal RandomBonusGateway _0024this;

		[Token(Token = "0x4003BB1")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003BB2")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BB3")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000AE1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FFE")]
			[Address(RVA = "0x99D258", Offset = "0x99D258", VA = "0x99D258", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AE2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FFF")]
			[Address(RVA = "0x99D260", Offset = "0x99D260", VA = "0x99D260", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FFC")]
		[Address(RVA = "0x99CCD0", Offset = "0x99CCD0", VA = "0x99CCD0")]
		[DebuggerHidden]
		public _003CButtonChosenRoutine_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004FFD")]
		[Address(RVA = "0x99CD0C", Offset = "0x99CD0C", VA = "0x99CD0C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005000")]
		[Address(RVA = "0x99D268", Offset = "0x99D268", VA = "0x99D268", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005001")]
		[Address(RVA = "0x99D27C", Offset = "0x99D27C", VA = "0x99D27C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400101B")]
	[FieldOffset(Offset = "0x90")]
	public string PickedTextLocalizedString;

	[Token(Token = "0x400101C")]
	[FieldOffset(Offset = "0x98")]
	public string NotPickedTextLocalizedString;

	[Token(Token = "0x400101D")]
	[FieldOffset(Offset = "0xA0")]
	public Action<Choice> OnChoice;

	[Token(Token = "0x400101E")]
	[FieldOffset(Offset = "0xA8")]
	public string RandomBonusSectionName;

	[Token(Token = "0x400101F")]
	[FieldOffset(Offset = "0xB0")]
	public Choice[] Choices;

	[Token(Token = "0x4001020")]
	[FieldOffset(Offset = "0xB8")]
	public ChoiceButton[] ChoiceButtons;

	[Token(Token = "0x4001021")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4001022")]
	[FieldOffset(Offset = "0xC8")]
	private CurrencyLoggingCategory _lastChoiceCurrency;

	[Token(Token = "0x4001023")]
	[FieldOffset(Offset = "0xD0")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001024")]
	[FieldOffset(Offset = "0xD8")]
	private bool _picked;

	[Token(Token = "0x4001025")]
	[FieldOffset(Offset = "0xD9")]
	private bool _pickable;

	[Token(Token = "0x4001026")]
	[FieldOffset(Offset = "0xDA")]
	private bool _pickedAnimEnded;

	[Token(Token = "0x4001027")]
	[FieldOffset(Offset = "0xE0")]
	private Choice _choice;

	[Token(Token = "0x4001028")]
	[FieldOffset(Offset = "0xE8")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4001029")]
	[FieldOffset(Offset = "0xF0")]
	private bool _autoplay;

	[Token(Token = "0x60010BA")]
	[Address(RVA = "0x99C820", Offset = "0x99C820", VA = "0x99C820")]
	public RandomBonusGateway()
	{
	}

	[Token(Token = "0x60010BB")]
	[Address(RVA = "0x99C878", Offset = "0x99C878", VA = "0x99C878")]
	private void Awake()
	{
	}

	[Token(Token = "0x60010BC")]
	[Address(RVA = "0x99CA50", Offset = "0x99CA50", VA = "0x99CA50", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010BD")]
	[Address(RVA = "0x99CAE4", Offset = "0x99CAE4", VA = "0x99CAE4", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010BE")]
	[Address(RVA = "0x99CB88", Offset = "0x99CB88", VA = "0x99CB88")]
	private void OnChoiceBtn(ChoiceButton cBtn)
	{
	}

	[Token(Token = "0x60010BF")]
	[Address(RVA = "0x99CC44", Offset = "0x99CC44", VA = "0x99CC44")]
	[DebuggerHidden]
	private IEnumerator ButtonChosenRoutine(ChoiceButton cBtn)
	{
		return null;
	}

	[Token(Token = "0x60010C0")]
	[Address(RVA = "0x99CCD8", Offset = "0x99CCD8", VA = "0x99CCD8", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
