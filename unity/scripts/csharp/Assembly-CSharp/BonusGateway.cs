using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x2000289")]
public class BonusGateway : BonusGame
{
	[Serializable]
	[Token(Token = "0x200028A")]
	public class Choice
	{
		[Token(Token = "0x4000E6D")]
		[FieldOffset(Offset = "0x10")]
		public Button Button;

		[Token(Token = "0x4000E6E")]
		[FieldOffset(Offset = "0x18")]
		public Text SpinAmountDisplay;

		[Token(Token = "0x4000E6F")]
		[FieldOffset(Offset = "0x20")]
		public BonusGame Handler;

		[Token(Token = "0x4000E70")]
		[FieldOffset(Offset = "0x28")]
		public string PlayCountSectionName;

		[Token(Token = "0x4000E71")]
		[FieldOffset(Offset = "0x30")]
		public string PickName;

		[Token(Token = "0x4000E72")]
		[FieldOffset(Offset = "0x38")]
		public string OnPickedBool;

		[Token(Token = "0x4000E73")]
		[FieldOffset(Offset = "0x40")]
		public string ButtonPickedAnimEndState;

		[Token(Token = "0x4000E74")]
		[FieldOffset(Offset = "0x48")]
		public SchedulerEvent OnChoiceAnim;

		[NonSerialized]
		[Token(Token = "0x4000E75")]
		[FieldOffset(Offset = "0x50")]
		public Pick PlayCountPick;

		[Token(Token = "0x6000FE5")]
		[Address(RVA = "0x1972A68", Offset = "0x1972A68", VA = "0x1972A68")]
		public Choice()
		{
		}
	}

	[Token(Token = "0x2000BA6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B22C", Offset = "0x82B22C")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A29")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A2A")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGateway _0024this;

		[Token(Token = "0x4003A2B")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003A2C")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A2D")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A91")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004ED8")]
			[Address(RVA = "0x1972918", Offset = "0x1972918", VA = "0x1972918", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A92")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004ED9")]
			[Address(RVA = "0x1972920", Offset = "0x1972920", VA = "0x1972920", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004ED6")]
		[Address(RVA = "0x1971184", Offset = "0x1971184", VA = "0x1971184")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004ED7")]
		[Address(RVA = "0x1971E7C", Offset = "0x1971E7C", VA = "0x1971E7C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EDA")]
		[Address(RVA = "0x1972928", Offset = "0x1972928", VA = "0x1972928", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EDB")]
		[Address(RVA = "0x197292C", Offset = "0x197292C", VA = "0x197292C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BA7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B28C", Offset = "0x82B28C")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A2E")]
		[FieldOffset(Offset = "0x10")]
		internal Choice _003Cchoice_003E__0;

		[Token(Token = "0x4003A2F")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A30")]
		[FieldOffset(Offset = "0x20")]
		internal bool _003CautoPlay_003E__0;

		[Token(Token = "0x4003A31")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A32")]
		[FieldOffset(Offset = "0x30")]
		internal int _003CendAnimHash_003E__1;

		[Token(Token = "0x4003A33")]
		[FieldOffset(Offset = "0x38")]
		internal BonusGateway _0024this;

		[Token(Token = "0x4003A34")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003A35")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A36")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000A93")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EDE")]
			[Address(RVA = "0x1971DF4", Offset = "0x1971DF4", VA = "0x1971DF4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A94")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EDF")]
			[Address(RVA = "0x1971DFC", Offset = "0x1971DFC", VA = "0x1971DFC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EDC")]
		[Address(RVA = "0x197122C", Offset = "0x197122C", VA = "0x197122C")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004EDD")]
		[Address(RVA = "0x19713E4", Offset = "0x19713E4", VA = "0x19713E4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EE0")]
		[Address(RVA = "0x1971E04", Offset = "0x1971E04", VA = "0x1971E04", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EE1")]
		[Address(RVA = "0x1971E18", Offset = "0x1971E18", VA = "0x1971E18", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E65")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B194", Offset = "0x82B194")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82B194", Offset = "0x82B194")]
	private Action m_OnWaitForChoice;

	[Token(Token = "0x4000E66")]
	[FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B1D0", Offset = "0x82B1D0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82B1D0", Offset = "0x82B1D0")]
	private Action<Choice, BonusGameParameters, BonusGameOutcome> m_OnChoice;

	[Token(Token = "0x4000E67")]
	[FieldOffset(Offset = "0xA0")]
	public Choice[] Choices;

	[Token(Token = "0x4000E68")]
	[FieldOffset(Offset = "0xA8")]
	public string SpinAmountDisplayLocKey;

	[Token(Token = "0x4000E69")]
	[FieldOffset(Offset = "0xB0")]
	private CurrencyLoggingCategory _lastChoiceCurrency;

	[Token(Token = "0x4000E6A")]
	[FieldOffset(Offset = "0xB8")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000E6B")]
	[FieldOffset(Offset = "0xC0")]
	private Random _randomChoice;

	[Token(Token = "0x4000E6C")]
	[FieldOffset(Offset = "0xC8")]
	private int _choiceIdx;

	[Token(Token = "0x14000089")]
	public event Action OnWaitForChoice
	{
		[Token(Token = "0x6000FDC")]
		[Address(RVA = "0x1970D58", Offset = "0x1970D58", VA = "0x1970D58")]
		add
		{
		}
		[Token(Token = "0x6000FDD")]
		[Address(RVA = "0x1970E40", Offset = "0x1970E40", VA = "0x1970E40")]
		remove
		{
		}
	}

	[Token(Token = "0x1400008A")]
	public event Action<Choice, BonusGameParameters, BonusGameOutcome> OnChoice
	{
		[Token(Token = "0x6000FDE")]
		[Address(RVA = "0x1970F28", Offset = "0x1970F28", VA = "0x1970F28")]
		add
		{
		}
		[Token(Token = "0x6000FDF")]
		[Address(RVA = "0x1971010", Offset = "0x1971010", VA = "0x1971010")]
		remove
		{
		}
	}

	[Token(Token = "0x6000FDB")]
	[Address(RVA = "0x1970CDC", Offset = "0x1970CDC", VA = "0x1970CDC")]
	public BonusGateway()
	{
	}

	[Token(Token = "0x6000FE0")]
	[Address(RVA = "0x19710F8", Offset = "0x19710F8", VA = "0x19710F8", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000FE1")]
	[Address(RVA = "0x197118C", Offset = "0x197118C", VA = "0x197118C", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000FE2")]
	[Address(RVA = "0x1971234", Offset = "0x1971234", VA = "0x1971234")]
	public void ChooseOption(int choiceIdx)
	{
	}

	[Token(Token = "0x6000FE3")]
	[Address(RVA = "0x197123C", Offset = "0x197123C", VA = "0x197123C")]
	private int OnChoiceBtn(Button btn, int index)
	{
		return default;
	}

	[Token(Token = "0x6000FE4")]
	[Address(RVA = "0x19713DC", Offset = "0x19713DC", VA = "0x19713DC", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}
}
