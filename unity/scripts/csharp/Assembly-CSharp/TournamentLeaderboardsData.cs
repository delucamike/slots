using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200010F")]
public class TournamentLeaderboardsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000110")]
	public class TournamentLeaderboardDefinitionDictionaryValue : SerializedDictionary.Data<string, TournamentLeaderboardDefinition>
	{
		[Serializable]
		[Token(Token = "0x2000111")]
		public new class Dictionary : Dictionary<TournamentLeaderboardDefinitionDictionaryValue>
		{
			[Token(Token = "0x60005AF")]
			[Address(RVA = "0xAFB3AC", Offset = "0xAFB3AC", VA = "0xAFB3AC")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60005AE")]
		[Address(RVA = "0xAFB50C", Offset = "0xAFB50C", VA = "0xAFB50C")]
		public TournamentLeaderboardDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000112")]
	public struct TournamentLeaderboardDefinition
	{
		[Token(Token = "0x4000505")]
		[FieldOffset(Offset = "0x0")]
		public string TournamentLeaderboardId;

		[Token(Token = "0x4000506")]
		[FieldOffset(Offset = "0x8")]
		public int MinRankRequirement;

		[Token(Token = "0x4000507")]
		[FieldOffset(Offset = "0xC")]
		public int RoomSizeMax;

		[Token(Token = "0x4000508")]
		[FieldOffset(Offset = "0x10")]
		public int PromotionThreshold;

		[Token(Token = "0x4000509")]
		[FieldOffset(Offset = "0x14")]
		public int RelegationThreshold;

		[Token(Token = "0x400050A")]
		[FieldOffset(Offset = "0x18")]
		public int MinPlayersForPromotionAndRelegation;

		[Token(Token = "0x400050B")]
		[FieldOffset(Offset = "0x1C")]
		public float PrizePoolRewardRatio;

		[Token(Token = "0x400050C")]
		[FieldOffset(Offset = "0x20")]
		public long MaxPrizePool;

		[Token(Token = "0x400050D")]
		[FieldOffset(Offset = "0x28")]
		public string[] PromotionPositionsId;

		[Token(Token = "0x400050E")]
		[FieldOffset(Offset = "0x30")]
		public string[] RelegationPositionsId;
	}

	[Token(Token = "0x4000504")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private TournamentLeaderboardDefinitionDictionaryValue.Dictionary _tournamentLeaderboardDefinitions;

	[Token(Token = "0x60005AC")]
	[Address(RVA = "0xAFB348", Offset = "0xAFB348", VA = "0xAFB348")]
	public TournamentLeaderboardsData()
	{
	}

	[Token(Token = "0x60005AD")]
	[Address(RVA = "0xAFB3FC", Offset = "0xAFB3FC", VA = "0xAFB3FC")]
	public bool TryGetTournamentLeaderboard(string tournamentLeaderboardId, out TournamentLeaderboardDefinition tournamentLeaderboard)
	{
		return default;
	}
}
