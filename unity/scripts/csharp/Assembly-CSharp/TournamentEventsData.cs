using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200010B")]
public class TournamentEventsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x200010C")]
	public class TournamentEventDefinitionDictionaryValue : SerializedDictionary.Data<string, TournamentEventDefinition>
	{
		[Serializable]
		[Token(Token = "0x200010D")]
		public new class Dictionary : Dictionary<TournamentEventDefinitionDictionaryValue>
		{
			[Token(Token = "0x60005AB")]
			[Address(RVA = "0xAF25E4", Offset = "0xAF25E4", VA = "0xAF25E4")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60005AA")]
		[Address(RVA = "0xAF27A8", Offset = "0xAF27A8", VA = "0xAF27A8")]
		public TournamentEventDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200010E")]
	public struct TournamentEventDefinition
	{
		[Token(Token = "0x40004F9")]
		[FieldOffset(Offset = "0x0")]
		public string TournamentId;

		[Token(Token = "0x40004FA")]
		[FieldOffset(Offset = "0x8")]
		public int NbOfCycles;

		[Token(Token = "0x40004FB")]
		[FieldOffset(Offset = "0x10")]
		public string[] LeaderboardsPerCycle;

		[Token(Token = "0x40004FC")]
		[FieldOffset(Offset = "0x18")]
		public int StartDateUnixTimestamp;

		[Token(Token = "0x40004FD")]
		[FieldOffset(Offset = "0x1C")]
		public int EndDateUnixTimestamp;

		[Token(Token = "0x40004FE")]
		[FieldOffset(Offset = "0x20")]
		public int ExpirationDateUnixTimestamp;

		[Token(Token = "0x40004FF")]
		[FieldOffset(Offset = "0x24")]
		public int CyclesDuration;

		[Token(Token = "0x4000500")]
		[FieldOffset(Offset = "0x28")]
		public int CooldownBetweenCycles;

		[Token(Token = "0x4000501")]
		[FieldOffset(Offset = "0x30")]
		public long MinPrizePool;

		[Token(Token = "0x4000502")]
		[FieldOffset(Offset = "0x38")]
		public int ExpirationDelay;

		[Token(Token = "0x4000503")]
		[FieldOffset(Offset = "0x3C")]
		public int SlotsQualifyingBet;
	}

	[Token(Token = "0x40004F7")]
	public const int kEarliestValidDateUnixTimestamp = 1514764800;

	[Token(Token = "0x40004F8")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private TournamentEventDefinitionDictionaryValue.Dictionary _tournamentEventDefinitions;

	[Token(Token = "0x60005A7")]
	[Address(RVA = "0xAF2580", Offset = "0xAF2580", VA = "0xAF2580")]
	public TournamentEventsData()
	{
	}

	[Token(Token = "0x60005A8")]
	[Address(RVA = "0xAF2634", Offset = "0xAF2634", VA = "0xAF2634")]
	public static DateTime UnixTimestampToDateTime(double timestamp)
	{
		return default;
	}

	[Token(Token = "0x60005A9")]
	[Address(RVA = "0xAF269C", Offset = "0xAF269C", VA = "0xAF269C")]
	public bool TryGetTournament(string tournamentId, out TournamentEventDefinition tournament)
	{
		return default;
	}
}
