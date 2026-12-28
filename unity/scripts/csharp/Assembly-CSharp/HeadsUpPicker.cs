using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000290")]
public class HeadsUpPicker : BonusGame
{
	[Serializable]
	[Token(Token = "0x2000291")]
	private class ChoiceData
	{
		[Token(Token = "0x4000ECC")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4000ECD")]
		[FieldOffset(Offset = "0x18")]
		public int Value;

		[Token(Token = "0x600100A")]
		[Address(RVA = "0x9B2418", Offset = "0x9B2418", VA = "0x9B2418")]
		public ChoiceData()
		{
		}
	}

	[Token(Token = "0x2000BB3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82BBF8", Offset = "0x82BBF8")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A7A")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A7B")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A7C")]
		[FieldOffset(Offset = "0x20")]
		internal HeadsUpPicker _0024this;

		[Token(Token = "0x4003A7D")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003A7E")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A7F")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000AA3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F17")]
			[Address(RVA = "0x9B2314", Offset = "0x9B2314", VA = "0x9B2314", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AA4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F18")]
			[Address(RVA = "0x9B231C", Offset = "0x9B231C", VA = "0x9B231C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F15")]
		[Address(RVA = "0x9B0CC8", Offset = "0x9B0CC8", VA = "0x9B0CC8")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F16")]
		[Address(RVA = "0x9B1CF0", Offset = "0x9B1CF0", VA = "0x9B1CF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F19")]
		[Address(RVA = "0x9B2324", Offset = "0x9B2324", VA = "0x9B2324", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F1A")]
		[Address(RVA = "0x9B2328", Offset = "0x9B2328", VA = "0x9B2328", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BB4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82BC58", Offset = "0x82BC58")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000BB6")]
		private sealed class _003CHandleBonusGame_003Ec__AnonStorey3
		{
			[Token(Token = "0x4003A89")]
			[FieldOffset(Offset = "0x10")]
			internal BonusGameOutcome outcome;

			[Token(Token = "0x4003A8A")]
			[FieldOffset(Offset = "0x18")]
			internal BonusGameParameters parameters;

			[Token(Token = "0x4003A8B")]
			[FieldOffset(Offset = "0x20")]
			internal _003CHandleBonusGame_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004F23")]
			[Address(RVA = "0x9B1BC8", Offset = "0x9B1BC8", VA = "0x9B1BC8")]
			public _003CHandleBonusGame_003Ec__AnonStorey3()
			{
			}
		}

		[Token(Token = "0x4003A80")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A81")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A82")]
		[FieldOffset(Offset = "0x20")]
		internal List<Button>.Enumerator _0024locvar0;

		[Token(Token = "0x4003A83")]
		[FieldOffset(Offset = "0x38")]
		internal HeadsUpPicker _0024this;

		[Token(Token = "0x4003A84")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003A85")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A86")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x4003A87")]
		[FieldOffset(Offset = "0x50")]
		private _003CHandleBonusGame_003Ec__AnonStorey3 _0024locvar1;

		[Token(Token = "0x17000AA5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F1D")]
			[Address(RVA = "0x9B1BD8", Offset = "0x9B1BD8", VA = "0x9B1BD8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AA6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F1E")]
			[Address(RVA = "0x9B1BE0", Offset = "0x9B1BE0", VA = "0x9B1BE0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F1B")]
		[Address(RVA = "0x9B0D6C", Offset = "0x9B0D6C", VA = "0x9B0D6C")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F1C")]
		[Address(RVA = "0x9B1604", Offset = "0x9B1604", VA = "0x9B1604", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F1F")]
		[Address(RVA = "0x9B1BE8", Offset = "0x9B1BE8", VA = "0x9B1BE8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F20")]
		[Address(RVA = "0x9B1BFC", Offset = "0x9B1BFC", VA = "0x9B1BFC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000EBD")]
	[FieldOffset(Offset = "0x90")]
	public string MainSectionName;

	[Token(Token = "0x4000EBE")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private List<ChoiceData> _multipliers;

	[Token(Token = "0x4000EBF")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4000EC0")]
	[FieldOffset(Offset = "0xA8")]
	public List<Button> ChoiceButtons;

	[Token(Token = "0x4000EC1")]
	[FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82BB30", Offset = "0x82BB30")]
	[SerializeField]
	private string _descriptionLocalizationKey;

	[Token(Token = "0x4000EC2")]
	[FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82BB7C", Offset = "0x82BB7C")]
	[SerializeField]
	private string _pickLocalizationKey;

	[Token(Token = "0x4000EC3")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private float _postRevealDelay;

	[Token(Token = "0x4000EC4")]
	[FieldOffset(Offset = "0xC8")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000EC5")]
	[FieldOffset(Offset = "0xD0")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000EC6")]
	[FieldOffset(Offset = "0xD8")]
	private bool _picked;

	[Token(Token = "0x4000EC7")]
	[FieldOffset(Offset = "0xD9")]
	private bool _autoPlay;

	[Token(Token = "0x4000EC8")]
	[FieldOffset(Offset = "0xE0")]
	private List<int> _unusedButtons;

	[Token(Token = "0x4000EC9")]
	[FieldOffset(Offset = "0xE8")]
	private long _credits;

	[Token(Token = "0x4000ECA")]
	[FieldOffset(Offset = "0xF0")]
	private CurrencyLoggingCategory _loggingCategory;

	[Token(Token = "0x4000ECB")]
	[FieldOffset(Offset = "0xF8")]
	private System.Random _randomButton;

	[Token(Token = "0x6001003")]
	[Address(RVA = "0x9B0B54", Offset = "0x9B0B54", VA = "0x9B0B54")]
	public HeadsUpPicker()
	{
	}

	[Token(Token = "0x6001004")]
	[Address(RVA = "0x9B0C2C", Offset = "0x9B0C2C", VA = "0x9B0C2C", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001005")]
	[Address(RVA = "0x9B0CD0", Offset = "0x9B0CD0", VA = "0x9B0CD0", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001006")]
	[Address(RVA = "0x9B0D74", Offset = "0x9B0D74", VA = "0x9B0D74", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x6001007")]
	[Address(RVA = "0x9B0DAC", Offset = "0x9B0DAC", VA = "0x9B0DAC", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}

	[Token(Token = "0x6001008")]
	[Address(RVA = "0x9B0DB4", Offset = "0x9B0DB4", VA = "0x9B0DB4")]
	private int GetRandomButtonIndex()
	{
		return default;
	}

	[Token(Token = "0x6001009")]
	[Address(RVA = "0x9B0E98", Offset = "0x9B0E98", VA = "0x9B0E98")]
	private void OnButtonClick(int i, BonusGameOutcome outcome, double bet, bool firstPick, bool picked)
	{
	}
}
