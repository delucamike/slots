using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001FD")]
public class SerializedTournaments : SerializedParent<SerializedTournaments>
{
	[Token(Token = "0x4000AB3")]
	[FieldOffset(Offset = "0x24")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823D14", Offset = "0x823D14")]
	[SerializeField]
	private int _tournamentsGlobalRank;

	[Token(Token = "0x4000AB4")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823D60", Offset = "0x823D60")]
	[SerializeField]
	private List<string> _activeTournamentEventIds;

	[Token(Token = "0x4000AB5")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823DAC", Offset = "0x823DAC")]
	[SerializeField]
	private List<string> _krakenLeaderboardsUserIsAllowedToPlayIn;

	[Token(Token = "0x4000AB6")]
	[FieldOffset(Offset = "0x38")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823DF8", Offset = "0x823DF8")]
	[SerializeField]
	private List<string> _krakenLeaderboardsUserHasPostedTo;

	[Token(Token = "0x1700012A")]
	public int TournamentsGlobalRank
	{
		[Token(Token = "0x6000B99")]
		[Address(RVA = "0x976BC4", Offset = "0x976BC4", VA = "0x976BC4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B9A")]
		[Address(RVA = "0x976BCC", Offset = "0x976BCC", VA = "0x976BCC")]
		set
		{
		}
	}

	[Token(Token = "0x1700012B")]
	public List<string> ActiveTournamentEventIds
	{
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0x976BE8", Offset = "0x976BE8", VA = "0x976BE8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700012C")]
	public List<string> KrakenLeaderboardsUserIsAllowedToPlayIn
	{
		[Token(Token = "0x6000B9F")]
		[Address(RVA = "0x976DC4", Offset = "0x976DC4", VA = "0x976DC4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700012D")]
	public List<string> KrakenLeaderboardsUserHasPostedTo
	{
		[Token(Token = "0x6000BA3")]
		[Address(RVA = "0x976FA0", Offset = "0x976FA0", VA = "0x976FA0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000B98")]
	[Address(RVA = "0x976AC8", Offset = "0x976AC8", VA = "0x976AC8")]
	public SerializedTournaments()
	{
	}

	[Token(Token = "0x6000B9C")]
	[Address(RVA = "0x976BF0", Offset = "0x976BF0", VA = "0x976BF0")]
	public void AddTournamentEvent(string id)
	{
	}

	[Token(Token = "0x6000B9D")]
	[Address(RVA = "0x976C94", Offset = "0x976C94", VA = "0x976C94")]
	public void RemoveTournamentEvent(string tournamentEventId)
	{
	}

	[Token(Token = "0x6000B9E")]
	[Address(RVA = "0x976D34", Offset = "0x976D34", VA = "0x976D34")]
	public void ClearTournamentEventsList()
	{
	}

	[Token(Token = "0x6000BA0")]
	[Address(RVA = "0x976DCC", Offset = "0x976DCC", VA = "0x976DCC")]
	public void AddQualifiedLeaderboardId(string id)
	{
	}

	[Token(Token = "0x6000BA1")]
	[Address(RVA = "0x976E70", Offset = "0x976E70", VA = "0x976E70")]
	public void RemoveQualifiedLeaderboardFromList(string krakenLeaderboardId)
	{
	}

	[Token(Token = "0x6000BA2")]
	[Address(RVA = "0x976F10", Offset = "0x976F10", VA = "0x976F10")]
	public void ClearQualifiedLeaderboardIdsList()
	{
	}

	[Token(Token = "0x6000BA4")]
	[Address(RVA = "0x976FA8", Offset = "0x976FA8", VA = "0x976FA8")]
	public void AddPlayedLeaderboardId(string id)
	{
	}

	[Token(Token = "0x6000BA5")]
	[Address(RVA = "0x9771E8", Offset = "0x9771E8", VA = "0x9771E8")]
	public void RemoveLeaderboardParticipationFromList(string krakenLeaderboardId)
	{
	}

	[Token(Token = "0x6000BA6")]
	[Address(RVA = "0x977424", Offset = "0x977424", VA = "0x977424")]
	public void ClearPlayedLeaderboardIdsList()
	{
	}

	[Token(Token = "0x6000BA7")]
	[Address(RVA = "0x977658", Offset = "0x977658", VA = "0x977658", Slot = "9")]
	protected override void CreateDefault()
	{
	}
}
