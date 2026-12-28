using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000270")]
public class MultiJackpot : MetaFeature
{
	[Token(Token = "0x2000271")]
	public class MultiJackpotOutcome : MetaFeatureOutcome
	{
		[Token(Token = "0x4000DE8")]
		[FieldOffset(Offset = "0x40")]
		public bool IsMaxLevel;

		[Token(Token = "0x4000DE9")]
		[FieldOffset(Offset = "0x44")]
		public int Level;

		[Token(Token = "0x4000DEA")]
		[FieldOffset(Offset = "0x48")]
		public float Percentage;

		[Token(Token = "0x6000F56")]
		[Address(RVA = "0xADAAD0", Offset = "0xADAAD0", VA = "0xADAAD0")]
		public MultiJackpotOutcome()
		{
		}
	}

	[Token(Token = "0x2000272")]
	public enum JackpotType
	{
		[Token(Token = "0x4000DEC")]
		MinorJackpot,
		[Token(Token = "0x4000DED")]
		MajorJackpot,
		[Token(Token = "0x4000DEE")]
		GrandJackpot
	}

	[Serializable]
	[Token(Token = "0x2000273")]
	public class JackpotTier
	{
		[Token(Token = "0x4000DEF")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4000DF0")]
		[FieldOffset(Offset = "0x18")]
		public string InfoSectionName;

		[Token(Token = "0x4000DF1")]
		[FieldOffset(Offset = "0x20")]
		public string TriggerSectionName;

		[Token(Token = "0x4000DF2")]
		[FieldOffset(Offset = "0x28")]
		public JackpotType Type;

		[NonSerialized]
		[Token(Token = "0x4000DF3")]
		[FieldOffset(Offset = "0x30")]
		public JackpotSingleton.Jackpot Jackpot;

		[Token(Token = "0x4000DF4")]
		[FieldOffset(Offset = "0x38")]
		[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82A184", Offset = "0x82A184")]
		public Cheat JackpotTierCheat;

		[Token(Token = "0x6000F57")]
		[Address(RVA = "0xADAAC8", Offset = "0xADAAC8", VA = "0xADAAC8")]
		public JackpotTier()
		{
		}
	}

	[Token(Token = "0x2000B93")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A1BC", Offset = "0x82A1BC")]
	private sealed class _003COnHandleSpinStarted_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003977")]
		[FieldOffset(Offset = "0x10")]
		internal long _003CtotalBet_003E__1;

		[Token(Token = "0x4003978")]
		[FieldOffset(Offset = "0x18")]
		internal JackpotTier[] _0024locvar0;

		[Token(Token = "0x4003979")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x400397A")]
		[FieldOffset(Offset = "0x24")]
		internal int _003Cindex_003E__1;

		[Token(Token = "0x400397B")]
		[FieldOffset(Offset = "0x28")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x400397C")]
		[FieldOffset(Offset = "0x30")]
		internal JackpotTier _003Ctier_003E__3;

		[Token(Token = "0x400397D")]
		[FieldOffset(Offset = "0x38")]
		internal PickPaytableSection _003CtriggerSection_003E__3;

		[Token(Token = "0x400397E")]
		[FieldOffset(Offset = "0x40")]
		internal Pick _003Cpick_003E__3;

		[Token(Token = "0x400397F")]
		[FieldOffset(Offset = "0x48")]
		internal SpinSequenceOutcome outcome;

		[Token(Token = "0x4003980")]
		[FieldOffset(Offset = "0x50")]
		internal MultiJackpotOutcome _003CmetaOutcome_003E__4;

		[Token(Token = "0x4003981")]
		[FieldOffset(Offset = "0x58")]
		internal MultiJackpot _0024this;

		[Token(Token = "0x4003982")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003983")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003984")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000A6D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E6A")]
			[Address(RVA = "0xADAA40", Offset = "0xADAA40", VA = "0xADAA40", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A6E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E6B")]
			[Address(RVA = "0xADAA48", Offset = "0xADAA48", VA = "0xADAA48", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E68")]
		[Address(RVA = "0xAD95A0", Offset = "0xAD95A0", VA = "0xAD95A0")]
		[DebuggerHidden]
		public _003COnHandleSpinStarted_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E69")]
		[Address(RVA = "0xADA444", Offset = "0xADA444", VA = "0xADA444", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E6C")]
		[Address(RVA = "0xADAA50", Offset = "0xADAA50", VA = "0xADAA50", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E6D")]
		[Address(RVA = "0xADAA64", Offset = "0xADAA64", VA = "0xADAA64", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B94")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A21C", Offset = "0x82A21C")]
	private sealed class _003CCreateJackpotPopup_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003985")]
		[FieldOffset(Offset = "0x10")]
		internal JackpotPanel _003CjackpotRoot_003E__0;

		[Token(Token = "0x4003986")]
		[FieldOffset(Offset = "0x18")]
		internal Animator _003CpanelAnimator_003E__0;

		[Token(Token = "0x4003987")]
		[FieldOffset(Offset = "0x20")]
		internal string _003CendingStateName_003E__0;

		[Token(Token = "0x4003988")]
		[FieldOffset(Offset = "0x28")]
		internal JackpotTier tier;

		[Token(Token = "0x4003989")]
		[FieldOffset(Offset = "0x30")]
		internal long amount;

		[Token(Token = "0x400398A")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400398B")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400398C")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000A6F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E70")]
			[Address(RVA = "0xADA3BC", Offset = "0xADA3BC", VA = "0xADA3BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A70")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E71")]
			[Address(RVA = "0xADA3C4", Offset = "0xADA3C4", VA = "0xADA3C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E6E")]
		[Address(RVA = "0xAD9BC4", Offset = "0xAD9BC4", VA = "0xAD9BC4")]
		[DebuggerHidden]
		public _003CCreateJackpotPopup_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004E6F")]
		[Address(RVA = "0xAD9F30", Offset = "0xAD9F30", VA = "0xAD9F30", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E72")]
		[Address(RVA = "0xADA3CC", Offset = "0xADA3CC", VA = "0xADA3CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E73")]
		[Address(RVA = "0xADA3E0", Offset = "0xADA3E0", VA = "0xADA3E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000DDB")]
	private const string _kValidation = "Yes";

	[Token(Token = "0x4000DDC")]
	private const string _kIncrementPickName = "Increment (cr/sec)";

	[Token(Token = "0x4000DDD")]
	private const string _kSeedName = "seed x bet";

	[Token(Token = "0x4000DDE")]
	private const string _kMinorJackpot = "Jackpot_Minor";

	[Token(Token = "0x4000DDF")]
	private const string _kMajorJackpot = "Jackpot_Major";

	[Token(Token = "0x4000DE0")]
	private const string _kGrandJackpot = "Jackpot_Grand";

	[Token(Token = "0x4000DE1")]
	private const string _kMinorOutro = "JackpotWin_Outro_Minor";

	[Token(Token = "0x4000DE2")]
	private const string _kMajorOutro = "JackpotWin_Outro_Major";

	[Token(Token = "0x4000DE3")]
	private const string _kGrandOutro = "JackpotWin_Outro_Grand";

	[Token(Token = "0x4000DE4")]
	private const string _kOutTrigger = "Out";

	[Token(Token = "0x4000DE5")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private float _botSpinInterval;

	[Token(Token = "0x4000DE6")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x82A150", Offset = "0x82A150")]
	public JackpotTier[] Tiers;

	[Token(Token = "0x4000DE7")]
	[FieldOffset(Offset = "0x90")]
	private MultiJackpotPanel _panel;

	[Token(Token = "0x170001AA")]
	public override Type FeatureType
	{
		[Token(Token = "0x6000F4C")]
		[Address(RVA = "0xAD8EA0", Offset = "0xAD8EA0", VA = "0xAD8EA0", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001AB")]
	protected override MetaFeaturePanel Panel
	{
		[Token(Token = "0x6000F4D")]
		[Address(RVA = "0xAD8EA8", Offset = "0xAD8EA8", VA = "0xAD8EA8", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000F4B")]
	[Address(RVA = "0xAD8E90", Offset = "0xAD8E90", VA = "0xAD8E90")]
	public MultiJackpot()
	{
	}

	[Token(Token = "0x6000F4E")]
	[Address(RVA = "0xAD8EB0", Offset = "0xAD8EB0", VA = "0xAD8EB0", Slot = "7")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000F4F")]
	[Address(RVA = "0xAD91E8", Offset = "0xAD91E8", VA = "0xAD91E8", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000F50")]
	[Address(RVA = "0xAD9314", Offset = "0xAD9314", VA = "0xAD9314")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F51")]
	[Address(RVA = "0xAD9514", Offset = "0xAD9514", VA = "0xAD9514", Slot = "9")]
	[DebuggerHidden]
	protected override IEnumerator OnHandleSpinStarted(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F52")]
	[Address(RVA = "0xAD95A8", Offset = "0xAD95A8", VA = "0xAD95A8", Slot = "11")]
	protected override void ShowInitialBetPopup(bool openedByPlayer)
	{
	}

	[Token(Token = "0x6000F53")]
	[Address(RVA = "0xAD99BC", Offset = "0xAD99BC", VA = "0xAD99BC", Slot = "12")]
	protected override void OnBetChanged(long bet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6000F54")]
	[Address(RVA = "0xAD9B38", Offset = "0xAD9B38", VA = "0xAD9B38")]
	[DebuggerHidden]
	private IEnumerator CreateJackpotPopup(JackpotTier tier, long amount)
	{
		return null;
	}

	[Token(Token = "0x6000F55")]
	[Address(RVA = "0xAD9BCC", Offset = "0xAD9BCC", VA = "0xAD9BCC")]
	private long GetStatisticDefaultIncrement(JackpotTier tier)
	{
		return default;
	}
}
