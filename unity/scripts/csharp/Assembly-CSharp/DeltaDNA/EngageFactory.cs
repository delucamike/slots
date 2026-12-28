using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007FE")]
public class EngageFactory
{
	[Token(Token = "0x40028E4")]
	[FieldOffset(Offset = "0x10")]
	private readonly DDNABase ddna;

	[Token(Token = "0x40028E5")]
	[FieldOffset(Offset = "0x18")]
	private readonly SmartAds smartads;

	[Token(Token = "0x6002E9B")]
	[Address(RVA = "0xC78CF0", Offset = "0xC78CF0", VA = "0xC78CF0")]
	internal EngageFactory(DDNABase ddna, SmartAds smartads)
	{
	}

	[Token(Token = "0x6002E9C")]
	[Address(RVA = "0xC823A8", Offset = "0xC823A8", VA = "0xC823A8")]
	public void RequestGameParameters(string decisionPoint, Action<Dictionary<string, object>> callback)
	{
	}

	[Token(Token = "0x6002E9D")]
	[Address(RVA = "0xC823B8", Offset = "0xC823B8", VA = "0xC823B8")]
	public void RequestGameParameters(string decisionPoint, Params parameters, Action<Dictionary<string, object>> callback)
	{
	}

	[Token(Token = "0x6002E9E")]
	[Address(RVA = "0xC82620", Offset = "0xC82620", VA = "0xC82620")]
	public void RequestImageMessage(string decisionPoint, Action<ImageMessage> callback)
	{
	}

	[Token(Token = "0x6002E9F")]
	[Address(RVA = "0xC82630", Offset = "0xC82630", VA = "0xC82630")]
	public void RequestImageMessage(string decisionPoint, Params parameters, Action<ImageMessage> callback)
	{
	}

	[Token(Token = "0x6002EA0")]
	[Address(RVA = "0xC82764", Offset = "0xC82764", VA = "0xC82764")]
	public void RequestInterstitialAd(string decisionPoint, Action<InterstitialAd> callback)
	{
	}

	[Token(Token = "0x6002EA1")]
	[Address(RVA = "0xC82774", Offset = "0xC82774", VA = "0xC82774")]
	public void RequestInterstitialAd(string decisionPoint, Params parameters, Action<InterstitialAd> callback)
	{
	}

	[Token(Token = "0x6002EA2")]
	[Address(RVA = "0xC82DEC", Offset = "0xC82DEC", VA = "0xC82DEC")]
	public void RequestRewardedAd(string decisionPoint, Action<RewardedAd> callback)
	{
	}

	[Token(Token = "0x6002EA3")]
	[Address(RVA = "0xC82DFC", Offset = "0xC82DFC", VA = "0xC82DFC")]
	public void RequestRewardedAd(string decisionPoint, Params parameters, Action<RewardedAd> callback)
	{
	}

	[Token(Token = "0x6002EA4")]
	[Address(RVA = "0xC824EC", Offset = "0xC824EC", VA = "0xC824EC")]
	protected static Engagement BuildEngagement(string decisionPoint, Params parameters)
	{
		return null;
	}
}
