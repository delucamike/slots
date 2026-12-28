using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000414")]
public class ChallengeToaster : ToasterPopupPanel
{
	[Token(Token = "0x2000D01")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839D24", Offset = "0x839D24")]
	private sealed class _003COnIdle_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004105")]
		[FieldOffset(Offset = "0x10")]
		internal ChallengeIconsDatabase _003CchallengeIconsDb_003E__1;

		[Token(Token = "0x4004106")]
		[FieldOffset(Offset = "0x18")]
		internal Sprite _003Csprite_003E__1;

		[Token(Token = "0x4004107")]
		[FieldOffset(Offset = "0x20")]
		internal ChallengeToaster _0024this;

		[Token(Token = "0x4004108")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004109")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400410A")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x400410B")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<CreditsUpdateVfxData> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x400410C")]
		[FieldOffset(Offset = "0x8")]
		private static Predicate<CreditsUpdateVfxData> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x400410D")]
		[FieldOffset(Offset = "0x10")]
		private static Predicate<CreditsUpdateVfxData> _003C_003Ef__am_0024cache2;

		[Token(Token = "0x400410E")]
		[FieldOffset(Offset = "0x18")]
		private static Predicate<CreditsUpdateVfxData> _003C_003Ef__am_0024cache3;

		[Token(Token = "0x17000C41")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600551C")]
			[Address(RVA = "0xA6D160", Offset = "0xA6D160", VA = "0xA6D160", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C42")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600551D")]
			[Address(RVA = "0xA6D168", Offset = "0xA6D168", VA = "0xA6D168", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600551A")]
		[Address(RVA = "0xA6C80C", Offset = "0xA6C80C", VA = "0xA6C80C")]
		[DebuggerHidden]
		public _003COnIdle_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600551B")]
		[Address(RVA = "0xA6C814", Offset = "0xA6C814", VA = "0xA6C814", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600551E")]
		[Address(RVA = "0xA6D170", Offset = "0xA6D170", VA = "0xA6D170", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600551F")]
		[Address(RVA = "0xA6D184", Offset = "0xA6D184", VA = "0xA6D184", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005520")]
		[Address(RVA = "0xA6D1E8", Offset = "0xA6D1E8", VA = "0xA6D1E8")]
		private static bool _003C_003Em__0(CreditsUpdateVfxData x)
		{
			return default;
		}

		[Token(Token = "0x6005521")]
		[Address(RVA = "0xA6D1F8", Offset = "0xA6D1F8", VA = "0xA6D1F8")]
		private static bool _003C_003Em__1(CreditsUpdateVfxData x)
		{
			return default;
		}

		[Token(Token = "0x6005522")]
		[Address(RVA = "0xA6D208", Offset = "0xA6D208", VA = "0xA6D208")]
		private static bool _003C_003Em__2(CreditsUpdateVfxData x)
		{
			return default;
		}

		[Token(Token = "0x6005523")]
		[Address(RVA = "0xA6D218", Offset = "0xA6D218", VA = "0xA6D218")]
		private static bool _003C_003Em__3(CreditsUpdateVfxData x)
		{
			return default;
		}
	}

	[Token(Token = "0x4001847")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Image _iconImage;

	[Token(Token = "0x4001848")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private TextMeshProUGUI _iconText;

	[Token(Token = "0x4001849")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private string TargetTextFormat;

	[Token(Token = "0x400184A")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private Text _targetText;

	[Token(Token = "0x400184B")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private Image _progressBar;

	[Token(Token = "0x400184C")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private Text _rewardText;

	[Token(Token = "0x400184D")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private Color _creditsRewardTextColor;

	[Token(Token = "0x400184E")]
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	private Color _ellenPointsRewardTextColor;

	[Token(Token = "0x400184F")]
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	private List<CreditsUpdateVfxData> _creditsVfxDataList;

	[Token(Token = "0x4001850")]
	[FieldOffset(Offset = "0x158")]
	private RewardsData.RewardDefinition _rewardDefinition;

	[Token(Token = "0x4001851")]
	[FieldOffset(Offset = "0x160")]
	[SerializeField]
	private string _completeTrigger;

	[Token(Token = "0x4001852")]
	[FieldOffset(Offset = "0x168")]
	[SerializeField]
	private string _dualRewardsTrigger;

	[Token(Token = "0x4001853")]
	[FieldOffset(Offset = "0x170")]
	[SerializeField]
	private float _completeTime;

	[Token(Token = "0x4001854")]
	private const string _kEllenPointsIconName = "Icon_Challenge_EllenPoints";

	[Token(Token = "0x4001855")]
	[FieldOffset(Offset = "0x174")]
	private bool _isComplete;

	[Token(Token = "0x4001856")]
	[FieldOffset(Offset = "0x175")]
	private bool _isRewardGivingOnlyEllenPoints;

	[Token(Token = "0x4001857")]
	[FieldOffset(Offset = "0x178")]
	private long _creditsReward;

	[Token(Token = "0x4001858")]
	[FieldOffset(Offset = "0x180")]
	private long _ellenPointsReward;

	[Token(Token = "0x4001859")]
	[FieldOffset(Offset = "0x188")]
	private long _loyaltyPointsReward;

	[Token(Token = "0x400185A")]
	[FieldOffset(Offset = "0x190")]
	private bool _isChallengeFromCollections;

	[Token(Token = "0x6001943")]
	[Address(RVA = "0xA6C648", Offset = "0xA6C648", VA = "0xA6C648")]
	public ChallengeToaster()
	{
	}

	[Token(Token = "0x6001944")]
	[Address(RVA = "0xA6BC50", Offset = "0xA6BC50", VA = "0xA6BC50")]
	public void DefineChallenge(Challenge challenge)
	{
	}

	[Token(Token = "0x6001945")]
	[Address(RVA = "0xA6C7A0", Offset = "0xA6C7A0", VA = "0xA6C7A0", Slot = "22")]
	[DebuggerHidden]
	protected override IEnumerator OnIdle()
	{
		return null;
	}
}
