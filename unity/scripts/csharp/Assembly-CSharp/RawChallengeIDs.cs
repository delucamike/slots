using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200007A")]
public class RawChallengeIDs : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x200007B")]
	public class ListOfIDs
	{
		[Token(Token = "0x400031E")]
		[FieldOffset(Offset = "0x10")]
		public int LoyaltyTier;

		[Token(Token = "0x400031F")]
		[FieldOffset(Offset = "0x18")]
		public List<string> ids;

		[Token(Token = "0x600044D")]
		[Address(RVA = "0x9A3D50", Offset = "0x9A3D50", VA = "0x9A3D50")]
		public ListOfIDs()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200007C")]
	public class ChallengeIDDictionary : SerializedDictionary.Data<int>
	{
		[Serializable]
		[Token(Token = "0x200007D")]
		public new class Dictionary : Dictionary<ChallengeIDDictionary>
		{
			[Token(Token = "0x600044F")]
			[Address(RVA = "0x9A3A04", Offset = "0x9A3A04", VA = "0x9A3A04")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x4000320")]
		[FieldOffset(Offset = "0x18")]
		public List<ListOfIDs> ChallengeIDsGroupings;

		[Token(Token = "0x600044E")]
		[Address(RVA = "0x9A3D00", Offset = "0x9A3D00", VA = "0x9A3D00")]
		public ChallengeIDDictionary()
		{
		}
	}

	[Token(Token = "0x400031C")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[ReadOnly]
	private ChallengeIDDictionary.Dictionary _challengesByLevel;

	[Token(Token = "0x400031D")]
	[FieldOffset(Offset = "0x20")]
	private ChallengeIDDictionary _value;

	[Token(Token = "0x600044B")]
	[Address(RVA = "0x9A39A0", Offset = "0x9A39A0", VA = "0x9A39A0")]
	public RawChallengeIDs()
	{
	}

	[Token(Token = "0x600044C")]
	[Address(RVA = "0x9A3A54", Offset = "0x9A3A54", VA = "0x9A3A54")]
	public List<ListOfIDs> GetChallengeDatas(int playerLevel, int playerLoyaltyTier)
	{
		return null;
	}
}
