using System;
using System.Reflection;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x20005AF")]
public class DebugSectionTournaments : DebugSection
{
	[Token(Token = "0x400214E")]
	[FieldOffset(Offset = "0x20")]
	[DebugString]
	public string CurrentTournamentId;

	[Token(Token = "0x400214F")]
	[FieldOffset(Offset = "0x28")]
	[DebugString]
	public string CurrentTournamentRank;

	[Token(Token = "0x4002150")]
	[FieldOffset(Offset = "0x30")]
	[DebugString]
	public string CurrentPrizePool;

	[Token(Token = "0x4002151")]
	[FieldOffset(Offset = "0x38")]
	[DebugAction]
	public Action ClaimAllPendingRewards;

	[Token(Token = "0x4002152")]
	[FieldOffset(Offset = "0x40")]
	[DebugAction]
	public Action ClearSavedTournamentsAndLeaderboards;

	[Token(Token = "0x4002153")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "DebugIntAttribute", RVA = "0x8440E8", Offset = "0x8440E8")]
	public int ChangeTournamentRank;

	[Token(Token = "0x60020F8")]
	[Address(RVA = "0x95C000", Offset = "0x95C000", VA = "0x95C000")]
	public DebugSectionTournaments()
	{
	}

	[Token(Token = "0x60020F9")]
	[Address(RVA = "0x95C008", Offset = "0x95C008", VA = "0x95C008", Slot = "5")]
	public override void OnValueChanged(FieldInfo fieldInfo)
	{
	}
}
