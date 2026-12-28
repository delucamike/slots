using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000393")]
public class CoinsTracker : SlotParentTracker
{
	[Token(Token = "0x2000394")]
	public enum CoinSpecifier
	{
		[Token(Token = "0x40015D6")]
		Bet,
		[Token(Token = "0x40015D7")]
		Earn,
		[Token(Token = "0x40015D8")]
		EarnFreeSpins,
		[Token(Token = "0x40015D9")]
		EarnMetaGame,
		[Token(Token = "0x40015DA")]
		EarnWheel,
		[Token(Token = "0x40015DB")]
		EarnJackpot,
		[Token(Token = "0x40015DC")]
		EarnBox,
		[Token(Token = "0x40015DD")]
		EarnBigWin,
		[Token(Token = "0x40015DE")]
		EarnMegaWin,
		[Token(Token = "0x40015DF")]
		EarnEpicWin,
		[Token(Token = "0x40015E0")]
		EarnPhenomenalWin,
		[Token(Token = "0x40015E1")]
		Spend,
		[Token(Token = "0x40015E2")]
		Total,
		[Token(Token = "0x40015E3")]
		Missing,
		[Token(Token = "0x40015E4")]
		Payout
	}

	[Token(Token = "0x40015D0")]
	[FieldOffset(Offset = "0x10")]
	private MetaFeature[] _metaFeatures;

	[Token(Token = "0x40015D1")]
	[FieldOffset(Offset = "0x18")]
	private TriggerHandler[] _triggerHandlers;

	[Token(Token = "0x40015D2")]
	[FieldOffset(Offset = "0x20")]
	private BonusGameController[] _bonusGameControllers;

	[Token(Token = "0x40015D3")]
	[FieldOffset(Offset = "0x28")]
	private List<BigWinController> _baseGameBigWinControllers;

	[Token(Token = "0x40015D4")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836AA0", Offset = "0x836AA0")]
	private static Predicate<BaseOutcome> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x17000257")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x60016E2")]
		[Address(RVA = "0xA737E8", Offset = "0xA737E8", VA = "0xA737E8", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60016E3")]
		[Address(RVA = "0xA73848", Offset = "0xA73848", VA = "0xA73848", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x60016E1")]
	[Address(RVA = "0xA73778", Offset = "0xA73778", VA = "0xA73778")]
	public CoinsTracker()
	{
	}

	[Token(Token = "0x60016E4")]
	[Address(RVA = "0xA738AC", Offset = "0xA738AC", VA = "0xA738AC", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x60016E5")]
	[Address(RVA = "0xA73910", Offset = "0xA73910", VA = "0xA73910", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x60016E6")]
	[Address(RVA = "0xA73984", Offset = "0xA73984", VA = "0xA73984", Slot = "8")]
	public override void EnableTracker()
	{
	}

	[Token(Token = "0x60016E7")]
	[Address(RVA = "0xA73A94", Offset = "0xA73A94", VA = "0xA73A94", Slot = "13")]
	protected override void SetListeners(GameObject container)
	{
	}

	[Token(Token = "0x60016E8")]
	[Address(RVA = "0xA73DF8", Offset = "0xA73DF8", VA = "0xA73DF8", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x60016E9")]
	[Address(RVA = "0xA74200", Offset = "0xA74200", VA = "0xA74200")]
	private void OnCoinsWon(long change)
	{
	}

	[Token(Token = "0x60016EA")]
	[Address(RVA = "0xA74300", Offset = "0xA74300", VA = "0xA74300")]
	private void OnCoinsSpent(long change)
	{
	}

	[Token(Token = "0x60016EB")]
	[Address(RVA = "0xA74418", Offset = "0xA74418", VA = "0xA74418")]
	private void OnMetaFeatureOutcome(MetaFeature.MetaFeatureOutcome outcome)
	{
	}

	[Token(Token = "0x60016EC")]
	[Address(RVA = "0xA74750", Offset = "0xA74750", VA = "0xA74750")]
	private void OnBonusGameOutcome(BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x60016ED")]
	[Address(RVA = "0xA74918", Offset = "0xA74918", VA = "0xA74918")]
	private bool HasFreeSpinOutcomeParent(BaseOutcome baseOutcome)
	{
		return default;
	}

	[Token(Token = "0x60016EE")]
	[Address(RVA = "0xA749FC", Offset = "0xA749FC", VA = "0xA749FC")]
	private void OnBigWinOutcome(BigWinController.BigWinOutcome outcome)
	{
	}

	[Token(Token = "0x60016EF")]
	[Address(RVA = "0xA745D4", Offset = "0xA745D4", VA = "0xA745D4")]
	private void FindAndAddBigWinProgression(BaseOutcome outcome)
	{
	}

	[Token(Token = "0x60016F0")]
	[Address(RVA = "0xA74D78", Offset = "0xA74D78", VA = "0xA74D78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836AB0", Offset = "0x836AB0")]
	private static bool _003COnBonusGameOutcome_003Em__0(BaseOutcome innerOutcome)
	{
		return default;
	}
}
