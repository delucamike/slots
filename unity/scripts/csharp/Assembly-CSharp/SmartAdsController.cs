using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using DeltaDNA;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001AF")]
public class SmartAdsController : IDeltaDNAListener
{
	[Token(Token = "0x2000AFC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821724", Offset = "0x821724")]
	private sealed class _003CWaitForConsentAndShowAd_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AFD")]
		private sealed class _003CWaitForConsentAndShowAd_003Ec__AnonStorey1
		{
			[Token(Token = "0x400367A")]
			[FieldOffset(Offset = "0x10")]
			internal bool waitingForConsent;

			[Token(Token = "0x400367B")]
			[FieldOffset(Offset = "0x18")]
			internal _003CWaitForConsentAndShowAd_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004B6F")]
			[Address(RVA = "0xA830F4", Offset = "0xA830F4", VA = "0xA830F4")]
			public _003CWaitForConsentAndShowAd_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6004B70")]
			[Address(RVA = "0xA83184", Offset = "0xA83184", VA = "0xA83184")]
			internal void _003C_003Em__0()
			{
			}

			[Token(Token = "0x6004B71")]
			[Address(RVA = "0xA8318C", Offset = "0xA8318C", VA = "0xA8318C")]
			internal bool _003C_003Em__1()
			{
				return default;
			}
		}

		[Token(Token = "0x4003674")]
		[FieldOffset(Offset = "0x10")]
		internal GDPR.Consent _003CconsentAds_003E__0;

		[Token(Token = "0x4003675")]
		[FieldOffset(Offset = "0x18")]
		internal SmartAdsController _0024this;

		[Token(Token = "0x4003676")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003677")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003678")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x4003679")]
		[FieldOffset(Offset = "0x30")]
		private _003CWaitForConsentAndShowAd_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x1700098D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B6B")]
			[Address(RVA = "0xA830FC", Offset = "0xA830FC", VA = "0xA830FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700098E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B6C")]
			[Address(RVA = "0xA83104", Offset = "0xA83104", VA = "0xA83104", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B69")]
		[Address(RVA = "0xA82494", Offset = "0xA82494", VA = "0xA82494")]
		[DebuggerHidden]
		public _003CWaitForConsentAndShowAd_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B6A")]
		[Address(RVA = "0xA82EE0", Offset = "0xA82EE0", VA = "0xA82EE0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B6D")]
		[Address(RVA = "0xA8310C", Offset = "0xA8310C", VA = "0xA8310C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B6E")]
		[Address(RVA = "0xA83120", Offset = "0xA83120", VA = "0xA83120", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400082A")]
	[FieldOffset(Offset = "0x0")]
	public static Bhvr.Debug.ToggleLogStyle SmartAdsLog;

	[Token(Token = "0x400082B")]
	private const string _kAdRewardId = "Reward_Ads_01";

	[Token(Token = "0x400082C")]
	private const string _kDDNAAdParamCooldown = "cooldown";

	[Token(Token = "0x400082D")]
	private const string _kDDNAAdParamMaxViews = "maxViews";

	[Token(Token = "0x400082E")]
	private const string _kDDNAAdParamShowPoint = "adShowPoint";

	[Token(Token = "0x400082F")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82167C", Offset = "0x82167C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82167C", Offset = "0x82167C")]
	private Action m_OnAdWatched;

	[Token(Token = "0x4000830")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8216B8", Offset = "0x8216B8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8216B8", Offset = "0x8216B8")]
	private Action<bool> m_OnAdsAvailabilityChanged;

	[Token(Token = "0x4000831")]
	[FieldOffset(Offset = "0x20")]
	private int _adCooldown;

	[Token(Token = "0x4000832")]
	[FieldOffset(Offset = "0x24")]
	private int _maxAdViews;

	[Token(Token = "0x4000833")]
	[FieldOffset(Offset = "0x28")]
	private bool _available;

	[Token(Token = "0x4000834")]
	[FieldOffset(Offset = "0x30")]
	private RewardedAd _loadedAd;

	[Token(Token = "0x4000835")]
	[FieldOffset(Offset = "0x38")]
	private Canvas _adsBackground;

	[Token(Token = "0x170000E7")]
	public bool IsAdAvailable
	{
		[Token(Token = "0x600095F")]
		[Address(RVA = "0xA814EC", Offset = "0xA814EC", VA = "0xA814EC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x14000063")]
	public event Action OnAdWatched
	{
		[Token(Token = "0x600095B")]
		[Address(RVA = "0xA8166C", Offset = "0xA8166C", VA = "0xA8166C")]
		add
		{
		}
		[Token(Token = "0x600095C")]
		[Address(RVA = "0xA81754", Offset = "0xA81754", VA = "0xA81754")]
		remove
		{
		}
	}

	[Token(Token = "0x14000064")]
	public event Action<bool> OnAdsAvailabilityChanged
	{
		[Token(Token = "0x600095D")]
		[Address(RVA = "0xA8183C", Offset = "0xA8183C", VA = "0xA8183C")]
		add
		{
		}
		[Token(Token = "0x600095E")]
		[Address(RVA = "0xA81924", Offset = "0xA81924", VA = "0xA81924")]
		remove
		{
		}
	}

	[Token(Token = "0x600095A")]
	[Address(RVA = "0xA81274", Offset = "0xA81274", VA = "0xA81274")]
	public SmartAdsController()
	{
	}

	[Token(Token = "0x6000960")]
	[Address(RVA = "0xA81A0C", Offset = "0xA81A0C", VA = "0xA81A0C")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6000961")]
	[Address(RVA = "0xA81534", Offset = "0xA81534", VA = "0xA81534")]
	public void RefreshAdStatus()
	{
	}

	[Token(Token = "0x6000962")]
	[Address(RVA = "0xA81ABC", Offset = "0xA81ABC", VA = "0xA81ABC", Slot = "5")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}

	[Token(Token = "0x6000963")]
	[Address(RVA = "0xA81AC0", Offset = "0xA81AC0", VA = "0xA81AC0", Slot = "4")]
	public void OnEngagementRequestSucceeded(Engagement engagement)
	{
	}

	[Token(Token = "0x6000964")]
	[Address(RVA = "0xA81F24", Offset = "0xA81F24", VA = "0xA81F24")]
	public bool ShowAd()
	{
		return default;
	}

	[Token(Token = "0x6000965")]
	[Address(RVA = "0xA82144", Offset = "0xA82144", VA = "0xA82144")]
	[DebuggerHidden]
	private IEnumerator WaitForConsentAndShowAd()
	{
		return null;
	}

	[Token(Token = "0x6000966")]
	[Address(RVA = "0xA821B0", Offset = "0xA821B0", VA = "0xA821B0")]
	private void PlayAd()
	{
	}

	[Token(Token = "0x6000967")]
	[Address(RVA = "0xA8249C", Offset = "0xA8249C", VA = "0xA8249C")]
	private void InitRewardAd(RewardedAd ad)
	{
	}

	[Token(Token = "0x6000968")]
	[Address(RVA = "0xA82808", Offset = "0xA82808", VA = "0xA82808")]
	private void OnAdLoaded(RewardedAd ad)
	{
	}

	[Token(Token = "0x6000969")]
	[Address(RVA = "0xA828B0", Offset = "0xA828B0", VA = "0xA828B0")]
	private void OnAdExpired(RewardedAd ad)
	{
	}

	[Token(Token = "0x600096A")]
	[Address(RVA = "0xA82958", Offset = "0xA82958", VA = "0xA82958")]
	private void OnAdOpened(RewardedAd ad)
	{
	}

	[Token(Token = "0x600096B")]
	[Address(RVA = "0xA8295C", Offset = "0xA8295C", VA = "0xA8295C")]
	private void OnAdFailedOpen(RewardedAd ad, string error)
	{
	}

	[Token(Token = "0x600096C")]
	[Address(RVA = "0xA82960", Offset = "0xA82960", VA = "0xA82960")]
	private void OnAdClosed(RewardedAd ad, bool watchedEnough)
	{
	}

	[Token(Token = "0x600096D")]
	[Address(RVA = "0xA82C60", Offset = "0xA82C60", VA = "0xA82C60")]
	private void OnLoyaltyPtsChanged(long loyaltyAmount)
	{
	}

	[Token(Token = "0x600096E")]
	[Address(RVA = "0xA82C64", Offset = "0xA82C64", VA = "0xA82C64")]
	public long GetAdsCoinsReward()
	{
		return default;
	}

	[Token(Token = "0x6000970")]
	[Address(RVA = "0xA82DB8", Offset = "0xA82DB8", VA = "0xA82DB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821704", Offset = "0x821704")]
	private void _003CSmartAdsController_003Em__0()
	{
	}

	[Token(Token = "0x6000971")]
	[Address(RVA = "0xA82ED8", Offset = "0xA82ED8", VA = "0xA82ED8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821714", Offset = "0x821714")]
	private void _003CSmartAdsController_003Em__1(string reason)
	{
	}
}
