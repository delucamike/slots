using System;
using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x200035D")]
public class MilestoneEventDailyChallenge : ChallengeLine
{
	[Token(Token = "0x40014A3")]
	[FieldOffset(Offset = "0x80")]
	public Text ChallengeTimer;

	[Token(Token = "0x40014A4")]
	private const float _delayBetweenUpdates = 1f;

	[Token(Token = "0x40014A5")]
	[FieldOffset(Offset = "0x88")]
	private TimeSpan _timeRemain;

	[Token(Token = "0x40014A6")]
	[FieldOffset(Offset = "0x90")]
	private float _elapsedTime;

	[Token(Token = "0x6001577")]
	[Address(RVA = "0x18A773C", Offset = "0x18A773C", VA = "0x18A773C")]
	public MilestoneEventDailyChallenge()
	{
	}

	[Token(Token = "0x6001578")]
	[Address(RVA = "0x18A7744", Offset = "0x18A7744", VA = "0x18A7744")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001579")]
	[Address(RVA = "0x18A7890", Offset = "0x18A7890", VA = "0x18A7890")]
	private void Update()
	{
	}

	[Token(Token = "0x600157A")]
	[Address(RVA = "0x18A7748", Offset = "0x18A7748", VA = "0x18A7748")]
	private void UpdateTimer()
	{
	}
}
