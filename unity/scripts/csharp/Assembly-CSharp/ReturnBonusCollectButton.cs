using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20001DA")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x822614", Offset = "0x822614")]
public class ReturnBonusCollectButton : MonoBehaviour
{
	[Token(Token = "0x2000B0D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822734", Offset = "0x822734")]
	private sealed class _003CCheckForConsentAndShowAd_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000B0E")]
		private sealed class _003CCheckForConsentAndShowAd_003Ec__AnonStorey1
		{
			[Token(Token = "0x40036DC")]
			[FieldOffset(Offset = "0x10")]
			internal bool waitingForConsent;

			[Token(Token = "0x6004BC8")]
			[Address(RVA = "0xA281A8", Offset = "0xA281A8", VA = "0xA281A8")]
			public _003CCheckForConsentAndShowAd_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6004BC9")]
			[Address(RVA = "0xA28238", Offset = "0xA28238", VA = "0xA28238")]
			internal void _003C_003Em__0()
			{
			}

			[Token(Token = "0x6004BCA")]
			[Address(RVA = "0xA28240", Offset = "0xA28240", VA = "0xA28240")]
			internal bool _003C_003Em__1()
			{
				return default;
			}
		}

		[Token(Token = "0x40036D6")]
		[FieldOffset(Offset = "0x10")]
		internal GDPR.Consent _003CconsentAds_003E__0;

		[Token(Token = "0x40036D7")]
		[FieldOffset(Offset = "0x18")]
		internal ReturnBonusCollectButton _0024this;

		[Token(Token = "0x40036D8")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40036D9")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40036DA")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x40036DB")]
		[FieldOffset(Offset = "0x30")]
		private _003CCheckForConsentAndShowAd_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x170009A7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BC4")]
			[Address(RVA = "0xA281B0", Offset = "0xA281B0", VA = "0xA281B0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009A8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BC5")]
			[Address(RVA = "0xA281B8", Offset = "0xA281B8", VA = "0xA281B8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BC2")]
		[Address(RVA = "0xA27DF0", Offset = "0xA27DF0", VA = "0xA27DF0")]
		[DebuggerHidden]
		public _003CCheckForConsentAndShowAd_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004BC3")]
		[Address(RVA = "0xA27E80", Offset = "0xA27E80", VA = "0xA27E80", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BC6")]
		[Address(RVA = "0xA281C0", Offset = "0xA281C0", VA = "0xA281C0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BC7")]
		[Address(RVA = "0xA281D4", Offset = "0xA281D4", VA = "0xA281D4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40009ED")]
	[FieldOffset(Offset = "0x18")]
	public Text ButtonText;

	[Token(Token = "0x40009EE")]
	[FieldOffset(Offset = "0x20")]
	public Text RewardAmount;

	[Token(Token = "0x40009EF")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent OnOpenReturnBonus;

	[Token(Token = "0x40009F0")]
	private const float _kDlayBetweenTimerUpdates = 1f;

	[Token(Token = "0x40009F1")]
	[FieldOffset(Offset = "0x30")]
	private DateTime _nextCollectDateTime;

	[Token(Token = "0x40009F2")]
	[FieldOffset(Offset = "0x40")]
	private TimeSpan _timeRemaining;

	[Token(Token = "0x40009F3")]
	[FieldOffset(Offset = "0x48")]
	private Button _claimButton;

	[Token(Token = "0x40009F4")]
	[FieldOffset(Offset = "0x50")]
	private long _returnBonusCoins;

	[Token(Token = "0x40009F5")]
	[FieldOffset(Offset = "0x58")]
	private bool _canCollectBonus;

	[Token(Token = "0x40009F6")]
	[FieldOffset(Offset = "0x59")]
	private bool _adAvailable;

	[Token(Token = "0x40009F7")]
	[FieldOffset(Offset = "0x60")]
	private Animator _animator;

	[Token(Token = "0x40009F8")]
	[FieldOffset(Offset = "0x68")]
	private float _elapsedTime;

	[Token(Token = "0x40009F9")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _canWatchAdParam;

	[Token(Token = "0x40009FA")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _canCollectBonusParam;

	[Token(Token = "0x40009FB")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _onPressedParam;

	[Token(Token = "0x40009FC")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private string _videoPressedState;

	[Token(Token = "0x40009FD")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private CreditsUpdateVfxData _adRewardVfx;

	[Token(Token = "0x40009FE")]
	[FieldOffset(Offset = "0xB0")]
	private ReturnBonusManager _returnBonusManager;

	[Token(Token = "0x170000F5")]
	[field: Token(Token = "0x40009EC")]
	[field: FieldOffset(Offset = "0x0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822678", Offset = "0x822678")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x822678", Offset = "0x822678")]
	public static ReturnBonusCollectButton Instance
	{
		[Token(Token = "0x6000A4C")]
		[Address(RVA = "0xA26990", Offset = "0xA26990", VA = "0xA26990")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822704", Offset = "0x822704")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0xA269E0", Offset = "0xA269E0", VA = "0xA269E0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822714", Offset = "0x822714")]
		private set
		{
		}
	}

	[Token(Token = "0x170000F6")]
	private ReturnBonusManager returnBonusManager
	{
		[Token(Token = "0x6000A4E")]
		[Address(RVA = "0xA26A34", Offset = "0xA26A34", VA = "0xA26A34")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000A4B")]
	[Address(RVA = "0xA26908", Offset = "0xA26908", VA = "0xA26908")]
	public ReturnBonusCollectButton()
	{
	}

	[Token(Token = "0x6000A4F")]
	[Address(RVA = "0xA26AF4", Offset = "0xA26AF4", VA = "0xA26AF4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000A50")]
	[Address(RVA = "0xA26B48", Offset = "0xA26B48", VA = "0xA26B48")]
	private void Start()
	{
	}

	[Token(Token = "0x6000A51")]
	[Address(RVA = "0xA272A4", Offset = "0xA272A4", VA = "0xA272A4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000A52")]
	[Address(RVA = "0xA273D8", Offset = "0xA273D8", VA = "0xA273D8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000A53")]
	[Address(RVA = "0xA27214", Offset = "0xA27214", VA = "0xA27214")]
	private void OnAdAvailabilityChanged(bool available)
	{
	}

	[Token(Token = "0x6000A54")]
	[Address(RVA = "0xA274C8", Offset = "0xA274C8", VA = "0xA274C8")]
	private void OnAdWatched()
	{
	}

	[Token(Token = "0x6000A55")]
	[Address(RVA = "0xA2755C", Offset = "0xA2755C", VA = "0xA2755C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000A56")]
	[Address(RVA = "0xA27800", Offset = "0xA27800", VA = "0xA27800")]
	public void OnCollectButtonPressed()
	{
	}

	[Token(Token = "0x6000A57")]
	[Address(RVA = "0xA27D84", Offset = "0xA27D84", VA = "0xA27D84")]
	[DebuggerHidden]
	private IEnumerator CheckForConsentAndShowAd()
	{
		return null;
	}

	[Token(Token = "0x6000A58")]
	[Address(RVA = "0xA27770", Offset = "0xA27770", VA = "0xA27770")]
	private void SetCanCollectBonus(bool canCollectBonus)
	{
	}

	[Token(Token = "0x6000A59")]
	[Address(RVA = "0xA27DF8", Offset = "0xA27DF8", VA = "0xA27DF8")]
	private void OnReturnBonusPressedOnPopupPanel()
	{
	}

	[Token(Token = "0x6000A5A")]
	[Address(RVA = "0xA27E00", Offset = "0xA27E00", VA = "0xA27E00")]
	private void ReturnBonusPopupClosed()
	{
	}

	[Token(Token = "0x6000A5B")]
	[Address(RVA = "0xA26E60", Offset = "0xA26E60", VA = "0xA26E60")]
	private void UpdateTimeRemaining()
	{
	}
}
