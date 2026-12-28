using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace DeltaDNA;

[Token(Token = "0x2000802")]
public class SmartAdsExample : MonoBehaviour
{
	[Token(Token = "0x40028FD")]
	[FieldOffset(Offset = "0x18")]
	private InterstitialAd interstitialAd;

	[Token(Token = "0x40028FE")]
	[FieldOffset(Offset = "0x20")]
	private RewardedAd rewardedAd1;

	[Token(Token = "0x40028FF")]
	[FieldOffset(Offset = "0x28")]
	private RewardedAd rewardedAd2;

	[Token(Token = "0x4002900")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform cubeObj;

	[Token(Token = "0x4002901")]
	[FieldOffset(Offset = "0x38")]
	private Button interstitialBtn;

	[Token(Token = "0x4002902")]
	[FieldOffset(Offset = "0x40")]
	private Button rewarded1Btn;

	[Token(Token = "0x4002903")]
	[FieldOffset(Offset = "0x48")]
	private Button rewarded2Btn;

	[Token(Token = "0x4002904")]
	[FieldOffset(Offset = "0x50")]
	private Text interstitialMsg;

	[Token(Token = "0x4002905")]
	[FieldOffset(Offset = "0x58")]
	private Text interstitialStats;

	[Token(Token = "0x4002906")]
	[FieldOffset(Offset = "0x60")]
	private Text rewarded1Msg;

	[Token(Token = "0x4002907")]
	[FieldOffset(Offset = "0x68")]
	private Text rewarded1Stats;

	[Token(Token = "0x4002908")]
	[FieldOffset(Offset = "0x70")]
	private Text rewarded2Msg;

	[Token(Token = "0x4002909")]
	[FieldOffset(Offset = "0x78")]
	private Text rewarded2Stats;

	[Token(Token = "0x400290A")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D7DC", Offset = "0x84D7DC")]
	private static Predicate<Button> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x400290B")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D7EC", Offset = "0x84D7EC")]
	private static Predicate<Button> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x400290C")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D7FC", Offset = "0x84D7FC")]
	private static Predicate<Button> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x400290D")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D80C", Offset = "0x84D80C")]
	private static Predicate<Text> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x400290E")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D81C", Offset = "0x84D81C")]
	private static Predicate<Text> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x400290F")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D82C", Offset = "0x84D82C")]
	private static Predicate<Text> _003C_003Ef__am_0024cache5;

	[Token(Token = "0x4002910")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D83C", Offset = "0x84D83C")]
	private static Predicate<Text> _003C_003Ef__am_0024cache6;

	[Token(Token = "0x4002911")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D84C", Offset = "0x84D84C")]
	private static Predicate<Text> _003C_003Ef__am_0024cache7;

	[Token(Token = "0x4002912")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D85C", Offset = "0x84D85C")]
	private static Predicate<Text> _003C_003Ef__am_0024cache8;

	[Token(Token = "0x6002ED5")]
	[Address(RVA = "0x91A178", Offset = "0x91A178", VA = "0x91A178")]
	public SmartAdsExample()
	{
	}

	[Token(Token = "0x6002ED6")]
	[Address(RVA = "0x91A180", Offset = "0x91A180", VA = "0x91A180")]
	private void Start()
	{
	}

	[Token(Token = "0x6002ED7")]
	[Address(RVA = "0x91AA18", Offset = "0x91AA18", VA = "0x91AA18")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6002ED8")]
	[Address(RVA = "0x91B108", Offset = "0x91B108", VA = "0x91B108")]
	public void OnInterstitialBtn_Clicked()
	{
	}

	[Token(Token = "0x6002ED9")]
	[Address(RVA = "0x91B120", Offset = "0x91B120", VA = "0x91B120")]
	public void OnRewarded1Btn_Clicked()
	{
	}

	[Token(Token = "0x6002EDA")]
	[Address(RVA = "0x91B178", Offset = "0x91B178", VA = "0x91B178")]
	public void OnRewarded2Btn_Clicked()
	{
	}

	[Token(Token = "0x6002EDB")]
	[Address(RVA = "0x91B1D0", Offset = "0x91B1D0", VA = "0x91B1D0")]
	public void OnNewSessionBtn_Clicked()
	{
	}

	[Token(Token = "0x6002EDC")]
	[Address(RVA = "0x91B3F4", Offset = "0x91B3F4", VA = "0x91B3F4")]
	public void OnGdprToggle_ValueChanged(bool value)
	{
	}

	[Token(Token = "0x6002EDD")]
	[Address(RVA = "0x91AB80", Offset = "0x91AB80", VA = "0x91AB80")]
	private void UpdateStats(Ad action, Text view)
	{
	}

	[Token(Token = "0x6002EDE")]
	[Address(RVA = "0x91B4AC", Offset = "0x91B4AC", VA = "0x91B4AC")]
	private void OnInterstitialAdOpened(InterstitialAd ad)
	{
	}

	[Token(Token = "0x6002EDF")]
	[Address(RVA = "0x91B514", Offset = "0x91B514", VA = "0x91B514")]
	private void OnInterstitialAdFailedToOpen(InterstitialAd ad, string reason)
	{
	}

	[Token(Token = "0x6002EE0")]
	[Address(RVA = "0x91B5C0", Offset = "0x91B5C0", VA = "0x91B5C0")]
	private void OnInterstitialAdClosed(InterstitialAd ad)
	{
	}

	[Token(Token = "0x6002EE1")]
	[Address(RVA = "0x91B5C4", Offset = "0x91B5C4", VA = "0x91B5C4")]
	private void OnRewardedAdLoaded(RewardedAd ad)
	{
	}

	[Token(Token = "0x6002EE2")]
	[Address(RVA = "0x91B6A4", Offset = "0x91B6A4", VA = "0x91B6A4")]
	private void OnRewardedAdExpired(RewardedAd ad)
	{
	}

	[Token(Token = "0x6002EE3")]
	[Address(RVA = "0x91B784", Offset = "0x91B784", VA = "0x91B784")]
	private void OnRewardedAdOpened(RewardedAd ad)
	{
	}

	[Token(Token = "0x6002EE4")]
	[Address(RVA = "0x91B864", Offset = "0x91B864", VA = "0x91B864")]
	private void OnRewardedAdFailedToOpen(RewardedAd ad, string reason)
	{
	}

	[Token(Token = "0x6002EE5")]
	[Address(RVA = "0x91B988", Offset = "0x91B988", VA = "0x91B988")]
	private void OnRewardedAdClosed(RewardedAd ad, bool completed)
	{
	}

	[Token(Token = "0x6002EE6")]
	[Address(RVA = "0x91BB08", Offset = "0x91BB08", VA = "0x91BB08")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D86C", Offset = "0x84D86C")]
	private static bool _003CStart_003Em__0(Button e)
	{
		return default;
	}

	[Token(Token = "0x6002EE7")]
	[Address(RVA = "0x91BB9C", Offset = "0x91BB9C", VA = "0x91BB9C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D87C", Offset = "0x84D87C")]
	private static bool _003CStart_003Em__1(Button e)
	{
		return default;
	}

	[Token(Token = "0x6002EE8")]
	[Address(RVA = "0x91BC30", Offset = "0x91BC30", VA = "0x91BC30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D88C", Offset = "0x84D88C")]
	private static bool _003CStart_003Em__2(Button e)
	{
		return default;
	}

	[Token(Token = "0x6002EE9")]
	[Address(RVA = "0x91BCC4", Offset = "0x91BCC4", VA = "0x91BCC4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D89C", Offset = "0x84D89C")]
	private static bool _003CStart_003Em__3(Text e)
	{
		return default;
	}

	[Token(Token = "0x6002EEA")]
	[Address(RVA = "0x91BD58", Offset = "0x91BD58", VA = "0x91BD58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D8AC", Offset = "0x84D8AC")]
	private static bool _003CStart_003Em__4(Text e)
	{
		return default;
	}

	[Token(Token = "0x6002EEB")]
	[Address(RVA = "0x91BDEC", Offset = "0x91BDEC", VA = "0x91BDEC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D8BC", Offset = "0x84D8BC")]
	private static bool _003CStart_003Em__5(Text e)
	{
		return default;
	}

	[Token(Token = "0x6002EEC")]
	[Address(RVA = "0x91BE80", Offset = "0x91BE80", VA = "0x91BE80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D8CC", Offset = "0x84D8CC")]
	private static bool _003CStart_003Em__6(Text e)
	{
		return default;
	}

	[Token(Token = "0x6002EED")]
	[Address(RVA = "0x91BF14", Offset = "0x91BF14", VA = "0x91BF14")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D8DC", Offset = "0x84D8DC")]
	private static bool _003CStart_003Em__7(Text e)
	{
		return default;
	}

	[Token(Token = "0x6002EEE")]
	[Address(RVA = "0x91BFA8", Offset = "0x91BFA8", VA = "0x91BFA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D8EC", Offset = "0x84D8EC")]
	private static bool _003CStart_003Em__8(Text e)
	{
		return default;
	}

	[Token(Token = "0x6002EEF")]
	[Address(RVA = "0x91C03C", Offset = "0x91C03C", VA = "0x91C03C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D8FC", Offset = "0x84D8FC")]
	private void _003CStart_003Em__9()
	{
	}

	[Token(Token = "0x6002EF0")]
	[Address(RVA = "0x91C168", Offset = "0x91C168", VA = "0x91C168")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D90C", Offset = "0x84D90C")]
	private void _003CStart_003Em__A(string reason)
	{
	}

	[Token(Token = "0x6002EF1")]
	[Address(RVA = "0x91C274", Offset = "0x91C274", VA = "0x91C274")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D91C", Offset = "0x84D91C")]
	private void _003CStart_003Em__B()
	{
	}

	[Token(Token = "0x6002EF2")]
	[Address(RVA = "0x91C428", Offset = "0x91C428", VA = "0x91C428")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D92C", Offset = "0x84D92C")]
	private void _003CStart_003Em__C(string reason)
	{
	}

	[Token(Token = "0x6002EF3")]
	[Address(RVA = "0x91C574", Offset = "0x91C574", VA = "0x91C574")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D93C", Offset = "0x84D93C")]
	private void _003CStart_003Em__D(InterstitialAd action)
	{
	}

	[Token(Token = "0x6002EF4")]
	[Address(RVA = "0x91C6F8", Offset = "0x91C6F8", VA = "0x91C6F8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D94C", Offset = "0x84D94C")]
	private void _003CStart_003Em__E(RewardedAd action)
	{
	}

	[Token(Token = "0x6002EF5")]
	[Address(RVA = "0x91C914", Offset = "0x91C914", VA = "0x91C914")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D95C", Offset = "0x84D95C")]
	private void _003CStart_003Em__F(RewardedAd action)
	{
	}
}
