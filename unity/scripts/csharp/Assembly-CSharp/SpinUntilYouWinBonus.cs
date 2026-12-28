using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000309")]
public class SpinUntilYouWinBonus : BonusGame
{
	[Token(Token = "0x2000C2D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8306B4", Offset = "0x8306B4")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CFD")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003CFE")]
		[FieldOffset(Offset = "0x18")]
		internal SpinUntilYouWinBonus _0024this;

		[Token(Token = "0x4003CFF")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D00")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D01")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B31")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600512C")]
			[Address(RVA = "0xA989B4", Offset = "0xA989B4", VA = "0xA989B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B32")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600512D")]
			[Address(RVA = "0xA989BC", Offset = "0xA989BC", VA = "0xA989BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600512A")]
		[Address(RVA = "0xA97BCC", Offset = "0xA97BCC", VA = "0xA97BCC")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600512B")]
		[Address(RVA = "0xA988C8", Offset = "0xA988C8", VA = "0xA988C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600512E")]
		[Address(RVA = "0xA989C4", Offset = "0xA989C4", VA = "0xA989C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600512F")]
		[Address(RVA = "0xA989C8", Offset = "0xA989C8", VA = "0xA989C8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C2E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830714", Offset = "0x830714")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D02")]
		[FieldOffset(Offset = "0x10")]
		internal long _003CtotalAmount_003E__0;

		[Token(Token = "0x4003D03")]
		[FieldOffset(Offset = "0x18")]
		internal Dictionary<int, ClassicReelParameters> _003CoriginalReelsParameters_003E__0;

		[Token(Token = "0x4003D04")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003D05")]
		[FieldOffset(Offset = "0x28")]
		internal SpinController _003CspinController_003E__0;

		[Token(Token = "0x4003D06")]
		[FieldOffset(Offset = "0x30")]
		internal bool _003CisAutoPlay_003E__0;

		[Token(Token = "0x4003D07")]
		[FieldOffset(Offset = "0x38")]
		internal SlotHUDPanel _003CslotHUD_003E__0;

		[Token(Token = "0x4003D08")]
		[FieldOffset(Offset = "0x40")]
		internal SpinButton _003CspinButton_003E__0;

		[Token(Token = "0x4003D09")]
		[FieldOffset(Offset = "0x48")]
		internal SubSymbolHandler _003CsubSymbolHandler_003E__0;

		[Token(Token = "0x4003D0A")]
		[FieldOffset(Offset = "0x50")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003D0B")]
		[FieldOffset(Offset = "0x58")]
		internal ExtraSpinOutcome _003CextraSpin_003E__0;

		[Token(Token = "0x4003D0C")]
		[FieldOffset(Offset = "0x60")]
		internal SpinOutcome _003CfirstSpinsResults_003E__0;

		[Token(Token = "0x4003D0D")]
		[FieldOffset(Offset = "0x68")]
		internal long _003CamountWonToBeRepeated_003E__0;

		[Token(Token = "0x4003D0E")]
		[FieldOffset(Offset = "0x70")]
		internal List<int> _003CstopsToRepeat_003E__0;

		[Token(Token = "0x4003D0F")]
		[FieldOffset(Offset = "0x78")]
		internal SlotMachine _003CslotMachine_003E__0;

		[Token(Token = "0x4003D10")]
		[FieldOffset(Offset = "0x80")]
		internal PickPaytableSection _003CspinUntilYouWinPickerSection_003E__0;

		[Token(Token = "0x4003D11")]
		[FieldOffset(Offset = "0x88")]
		internal Pick _003Cpick_003E__0;

		[Token(Token = "0x4003D12")]
		[FieldOffset(Offset = "0x90")]
		internal int _003CnumberOfRepeatedSpins_003E__0;

		[Token(Token = "0x4003D13")]
		[FieldOffset(Offset = "0x98")]
		internal OverrideVirtualStopsHandler _003CoverrideStopsHandler_003E__0;

		[Token(Token = "0x4003D14")]
		[FieldOffset(Offset = "0xA0")]
		internal bool _003ChandlerEnabledStatus_003E__0;

		[Token(Token = "0x4003D15")]
		[FieldOffset(Offset = "0xA4")]
		internal int _003CcurrentSpin_003E__0;

		[Token(Token = "0x4003D16")]
		[FieldOffset(Offset = "0xA8")]
		internal SpinOutcome _003C_extraSpinResults_003E__1;

		[Token(Token = "0x4003D17")]
		[FieldOffset(Offset = "0xB0")]
		internal SpinUntilYouWinBonus _0024this;

		[Token(Token = "0x4003D18")]
		[FieldOffset(Offset = "0xB8")]
		internal object _0024current;

		[Token(Token = "0x4003D19")]
		[FieldOffset(Offset = "0xC0")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D1A")]
		[FieldOffset(Offset = "0xC4")]
		internal int _0024PC;

		[Token(Token = "0x17000B33")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005132")]
			[Address(RVA = "0xA98840", Offset = "0xA98840", VA = "0xA98840", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B34")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005133")]
			[Address(RVA = "0xA98848", Offset = "0xA98848", VA = "0xA98848", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005130")]
		[Address(RVA = "0xA97C74", Offset = "0xA97C74", VA = "0xA97C74")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005131")]
		[Address(RVA = "0xA97CB4", Offset = "0xA97CB4", VA = "0xA97CB4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005134")]
		[Address(RVA = "0xA98850", Offset = "0xA98850", VA = "0xA98850", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005135")]
		[Address(RVA = "0xA98864", Offset = "0xA98864", VA = "0xA98864", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011C8")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x830638", Offset = "0x830638")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x830638", Offset = "0x830638")]
	public ClassicReelParameters ReelParameters;

	[Token(Token = "0x40011C9")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private string _spinUntilYouWinPickerSectionName;

	[Token(Token = "0x40011CA")]
	[FieldOffset(Offset = "0xA0")]
	public UnityEvent OnFirstWin;

	[Token(Token = "0x40011CB")]
	[FieldOffset(Offset = "0xA8")]
	private BigWinController _bigWinController;

	[Token(Token = "0x40011CC")]
	[FieldOffset(Offset = "0xB0")]
	private bool _previousIsInBaseGame;

	[Token(Token = "0x60012BA")]
	[Address(RVA = "0xA97B38", Offset = "0xA97B38", VA = "0xA97B38")]
	public SpinUntilYouWinBonus()
	{
	}

	[Token(Token = "0x60012BB")]
	[Address(RVA = "0xA97B40", Offset = "0xA97B40", VA = "0xA97B40", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60012BC")]
	[Address(RVA = "0xA97BD4", Offset = "0xA97BD4", VA = "0xA97BD4", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60012BD")]
	[Address(RVA = "0xA97C7C", Offset = "0xA97C7C", VA = "0xA97C7C", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}
}
