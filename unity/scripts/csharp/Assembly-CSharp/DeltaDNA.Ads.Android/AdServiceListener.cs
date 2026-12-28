using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA.Ads.Android;

[Token(Token = "0x20007F4")]
internal class AdServiceListener : AndroidJavaProxy
{
	[Token(Token = "0x4002891")]
	[FieldOffset(Offset = "0x20")]
	private SmartAds ads;

	[Token(Token = "0x6002D5D")]
	[Address(RVA = "0x95EA70", Offset = "0x95EA70", VA = "0x95EA70")]
	internal AdServiceListener(SmartAds ads)
	{
	}

	[Token(Token = "0x6002D5E")]
	[Address(RVA = "0x95EAF8", Offset = "0x95EAF8", VA = "0x95EAF8")]
	private void onRegisteredForInterstitialAds()
	{
	}

	[Token(Token = "0x6002D5F")]
	[Address(RVA = "0x95EB24", Offset = "0x95EB24", VA = "0x95EB24")]
	private void onFailedToRegisterForInterstitialAds(string reason)
	{
	}

	[Token(Token = "0x6002D60")]
	[Address(RVA = "0x95EB58", Offset = "0x95EB58", VA = "0x95EB58")]
	private void onRegisteredForRewardedAds()
	{
	}

	[Token(Token = "0x6002D61")]
	[Address(RVA = "0x95EB84", Offset = "0x95EB84", VA = "0x95EB84")]
	private void onFailedToRegisterForRewardedAds(string reason)
	{
	}

	[Token(Token = "0x6002D62")]
	[Address(RVA = "0x95EBB8", Offset = "0x95EBB8", VA = "0x95EBB8")]
	private void onInterstitialAdOpened()
	{
	}

	[Token(Token = "0x6002D63")]
	[Address(RVA = "0x95EBE4", Offset = "0x95EBE4", VA = "0x95EBE4")]
	private void onInterstitialAdFailedToOpen(string reason)
	{
	}

	[Token(Token = "0x6002D64")]
	[Address(RVA = "0x95EC18", Offset = "0x95EC18", VA = "0x95EC18")]
	private void onInterstitialAdClosed()
	{
	}

	[Token(Token = "0x6002D65")]
	[Address(RVA = "0x95EC44", Offset = "0x95EC44", VA = "0x95EC44")]
	private void onRewardedAdLoaded()
	{
	}

	[Token(Token = "0x6002D66")]
	[Address(RVA = "0x95EC70", Offset = "0x95EC70", VA = "0x95EC70")]
	private void onRewardedAdOpened(string decisionPoint)
	{
	}

	[Token(Token = "0x6002D67")]
	[Address(RVA = "0x95ECA4", Offset = "0x95ECA4", VA = "0x95ECA4")]
	private void onRewardedAdFailedToOpen(string reason)
	{
	}

	[Token(Token = "0x6002D68")]
	[Address(RVA = "0x95ECD8", Offset = "0x95ECD8", VA = "0x95ECD8")]
	private void onRewardedAdClosed(bool completed)
	{
	}

	[Token(Token = "0x6002D69")]
	[Address(RVA = "0x95EDA4", Offset = "0x95EDA4", VA = "0x95EDA4")]
	private void onRecordEvent(string eventName, string eventParamsJson)
	{
	}
}
