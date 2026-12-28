using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000076")]
public class RawChallengeData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000077")]
	public struct ChallengeData
	{
		[Token(Token = "0x400030F")]
		[FieldOffset(Offset = "0x0")]
		public string Id;

		[Token(Token = "0x4000310")]
		[FieldOffset(Offset = "0x8")]
		public string Title;

		[Token(Token = "0x4000311")]
		[FieldOffset(Offset = "0x10")]
		public string Description;

		[Token(Token = "0x4000312")]
		[FieldOffset(Offset = "0x18")]
		public TrackerManager.TrackerType ChallengeType;

		[Token(Token = "0x4000313")]
		[FieldOffset(Offset = "0x20")]
		public string TriggerSpecifier;

		[Token(Token = "0x4000314")]
		[FieldOffset(Offset = "0x28")]
		public string IconId;

		[Token(Token = "0x4000315")]
		[FieldOffset(Offset = "0x30")]
		public long TriggerValue;

		[Token(Token = "0x4000316")]
		[FieldOffset(Offset = "0x38")]
		public long TriggerCount;

		[Token(Token = "0x4000317")]
		[FieldOffset(Offset = "0x40")]
		public bool TrackTriggerValue;

		[Token(Token = "0x4000318")]
		[FieldOffset(Offset = "0x48")]
		public string RewardId;

		[Token(Token = "0x4000319")]
		[FieldOffset(Offset = "0x50")]
		public string Location;

		[Token(Token = "0x400031A")]
		[FieldOffset(Offset = "0x58")]
		public float ToasterDisplayRatio;
	}

	[Serializable]
	[Token(Token = "0x2000078")]
	public class ChallengeDictionary : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x2000079")]
		public new class Dictionary : Dictionary<ChallengeDictionary>
		{
			[Token(Token = "0x600044A")]
			[Address(RVA = "0x9A3658", Offset = "0x9A3658", VA = "0x9A3658")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x400031B")]
		[FieldOffset(Offset = "0x18")]
		[ReadOnly]
		public ChallengeData challengeData;

		[Token(Token = "0x6000449")]
		[Address(RVA = "0x9A37A0", Offset = "0x9A37A0", VA = "0x9A37A0")]
		public ChallengeDictionary()
		{
		}
	}

	[Token(Token = "0x400030E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[ReadOnly]
	private ChallengeDictionary.Dictionary _challengeData;

	[Token(Token = "0x6000447")]
	[Address(RVA = "0x9A35F4", Offset = "0x9A35F4", VA = "0x9A35F4")]
	public RawChallengeData()
	{
	}

	[Token(Token = "0x6000448")]
	[Address(RVA = "0x9A36A8", Offset = "0x9A36A8", VA = "0x9A36A8")]
	public bool GetChallengeData(string challengeId, out ChallengeData challengeData)
	{
		return default;
	}
}
