using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200006A")]
public class ChallengeController : MonoBehaviour
{
	[Token(Token = "0x40002CD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static string _sPartyXpText;

	[Token(Token = "0x40002CE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static string _sPartyXPRewardLocKey;

	[Token(Token = "0x40002CF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static string _sCreditsRewardLocKey;

	[Token(Token = "0x40002D0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static string _sEllenPointsRewardLocKey;

	[Token(Token = "0x40002D1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	protected List<ChallengeLine> _challengesList;

	[Token(Token = "0x60003F3")]
	[Address(RVA = "0xA65E3C", Offset = "0xA65E3C", VA = "0xA65E3C")]
	public ChallengeController()
	{
	}

	[Token(Token = "0x60003F4")]
	[Address(RVA = "0xA65EAC", Offset = "0xA65EAC", VA = "0xA65EAC")]
	protected void ClearChallengeList()
	{
	}

	[Token(Token = "0x60003F5")]
	[Address(RVA = "0xA6606C", Offset = "0xA6606C", VA = "0xA6606C")]
	protected void OnChallengeAdded(ChallengeLine challengeLine)
	{
	}

	[Token(Token = "0x60003F6")]
	[Address(RVA = "0xA660D8", Offset = "0xA660D8", VA = "0xA660D8")]
	public static void CreateChallengesList(IEnumerable<Challenge> challenges, GameObject challengePrefab, Transform parent, [Optional] Action<ChallengeLine> onChallengeAdded, [Optional] Action<ChallengeLine> onLoadScene)
	{
	}
}
