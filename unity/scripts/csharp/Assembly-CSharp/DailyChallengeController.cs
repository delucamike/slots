using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000072")]
public class DailyChallengeController : ChallengeController
{
	[Token(Token = "0x40002FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _challengeLinePrefab;

	[Token(Token = "0x40002FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform _dailyChallengeBars;

	[Token(Token = "0x4000300")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[SerializeField]
	private DailyChallengesPanel _panel;

	[Token(Token = "0x4000301")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private List<Challenge> _challenges;

	[Token(Token = "0x4000302")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C73C", Offset = "0x81C73C")]
	private static Func<Challenge, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6000426")]
	[Address(RVA = "0x954420", Offset = "0x954420", VA = "0x954420")]
	public DailyChallengeController()
	{
	}

	[Token(Token = "0x6000427")]
	[Address(RVA = "0x954488", Offset = "0x954488", VA = "0x954488")]
	private void Start()
	{
	}

	[Token(Token = "0x6000428")]
	[Address(RVA = "0x9547F4", Offset = "0x9547F4", VA = "0x9547F4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000429")]
	[Address(RVA = "0x9549AC", Offset = "0x9549AC", VA = "0x9549AC")]
	private void UpdateDailyChallengesList()
	{
	}

	[Token(Token = "0x600042A")]
	[Address(RVA = "0x954B60", Offset = "0x954B60", VA = "0x954B60")]
	private void OnLoadScene(ChallengeLine dailyChallenge)
	{
	}

	[Token(Token = "0x600042B")]
	[Address(RVA = "0x954600", Offset = "0x954600", VA = "0x954600")]
	private void LoadResourcesAndPopulateList()
	{
	}

	[Token(Token = "0x600042C")]
	[Address(RVA = "0x954CE4", Offset = "0x954CE4", VA = "0x954CE4")]
	public static void PopulateChallengesList(IEnumerable<Challenge> challenges, GameObject challengePrefab, Transform parent, [Optional] Action<ChallengeLine> onChallengeAdded, [Optional] Action<ChallengeLine> onLoadScene)
	{
	}

	[Token(Token = "0x600042D")]
	[Address(RVA = "0x954E10", Offset = "0x954E10", VA = "0x954E10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C74C", Offset = "0x81C74C")]
	private static bool _003CPopulateChallengesList_003Em__0(Challenge challenge)
	{
		return default;
	}
}
