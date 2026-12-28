using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002B5")]
public class RedCarpetGateway : BonusGame
{
	[Serializable]
	[Token(Token = "0x20002B6")]
	private class GatewayChoice
	{
		[Token(Token = "0x4001044")]
		[FieldOffset(Offset = "0x10")]
		public string TriggerName;

		[Token(Token = "0x4001045")]
		[FieldOffset(Offset = "0x18")]
		public BonusGame Handler;

		[Token(Token = "0x60010D8")]
		[Address(RVA = "0x9A58B4", Offset = "0x9A58B4", VA = "0x9A58B4")]
		public GatewayChoice()
		{
		}
	}

	[Token(Token = "0x2000BEC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DD68", Offset = "0x82DD68")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BC4")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003BC5")]
		[FieldOffset(Offset = "0x18")]
		internal RedCarpetGateway _0024this;

		[Token(Token = "0x4003BC6")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003BC7")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BC8")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000AE7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005012")]
			[Address(RVA = "0x9A583C", Offset = "0x9A583C", VA = "0x9A583C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AE8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005013")]
			[Address(RVA = "0x9A5844", Offset = "0x9A5844", VA = "0x9A5844", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005010")]
		[Address(RVA = "0x9A5058", Offset = "0x9A5058", VA = "0x9A5058")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005011")]
		[Address(RVA = "0x9A560C", Offset = "0x9A560C", VA = "0x9A560C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005014")]
		[Address(RVA = "0x9A584C", Offset = "0x9A584C", VA = "0x9A584C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005015")]
		[Address(RVA = "0x9A5850", Offset = "0x9A5850", VA = "0x9A5850", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BED")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82DDC8", Offset = "0x82DDC8")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BC9")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003BCA")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003CisAutoPlay_003E__0;

		[Token(Token = "0x4003BCB")]
		[FieldOffset(Offset = "0x20")]
		internal GatewayChoice _003CtriggerableBonusGame_003E__0;

		[Token(Token = "0x4003BCC")]
		[FieldOffset(Offset = "0x28")]
		internal SubSymbolHandler _003CsubSymbolHandler_003E__0;

		[Token(Token = "0x4003BCD")]
		[FieldOffset(Offset = "0x30")]
		internal PickWin _003CpickWin_003E__0;

		[Token(Token = "0x4003BCE")]
		[FieldOffset(Offset = "0x38")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003BCF")]
		[FieldOffset(Offset = "0x40")]
		internal RedCarpetGateway _0024this;

		[Token(Token = "0x4003BD0")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003BD1")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BD2")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000AE9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005018")]
			[Address(RVA = "0x9A54D0", Offset = "0x9A54D0", VA = "0x9A54D0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AEA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005019")]
			[Address(RVA = "0x9A54D8", Offset = "0x9A54D8", VA = "0x9A54D8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005016")]
		[Address(RVA = "0x9A5100", Offset = "0x9A5100", VA = "0x9A5100")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005017")]
		[Address(RVA = "0x9A5108", Offset = "0x9A5108", VA = "0x9A5108", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600501A")]
		[Address(RVA = "0x9A54E0", Offset = "0x9A54E0", VA = "0x9A54E0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600501B")]
		[Address(RVA = "0x9A54F4", Offset = "0x9A54F4", VA = "0x9A54F4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600501C")]
		[Address(RVA = "0x9A5558", Offset = "0x9A5558", VA = "0x9A5558")]
		internal bool _003C_003Em__0(GatewayChoice info)
		{
			return default;
		}
	}

	[Token(Token = "0x400103E")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82DCA0", Offset = "0x82DCA0")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82DCA0", Offset = "0x82DCA0")]
	[SerializeField]
	private string _gatewayPickerSectionName;

	[Token(Token = "0x400103F")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private LW01S01BonusGameAnimation _bonusPickerAnimationHandler;

	[Token(Token = "0x4001040")]
	[FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x82DD0C", Offset = "0x82DD0C")]
	[SerializeField]
	private List<GatewayChoice> _triggerableBonusGames;

	[Token(Token = "0x4001041")]
	[FieldOffset(Offset = "0xA8")]
	private PickPaytableSection _gatewayPickerSection;

	[Token(Token = "0x4001042")]
	[FieldOffset(Offset = "0xB0")]
	private CurrencyLoggingCategory _currencyLoggingCategory;

	[Token(Token = "0x4001043")]
	[FieldOffset(Offset = "0xB8")]
	private Pick _pick;

	[Token(Token = "0x60010D4")]
	[Address(RVA = "0x9A4FBC", Offset = "0x9A4FBC", VA = "0x9A4FBC")]
	public RedCarpetGateway()
	{
	}

	[Token(Token = "0x60010D5")]
	[Address(RVA = "0x9A4FC4", Offset = "0x9A4FC4", VA = "0x9A4FC4", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}

	[Token(Token = "0x60010D6")]
	[Address(RVA = "0x9A4FCC", Offset = "0x9A4FCC", VA = "0x9A4FCC", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010D7")]
	[Address(RVA = "0x9A5060", Offset = "0x9A5060", VA = "0x9A5060", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}
}
