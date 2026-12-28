using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000575")]
public class ChallengeRewardEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FAC")]
	[FieldOffset(Offset = "0x20")]
	public string ChallengeID;

	[Token(Token = "0x4001FAD")]
	[FieldOffset(Offset = "0x28")]
	public string ChallengeSpecifier;

	[Token(Token = "0x4001FAE")]
	[FieldOffset(Offset = "0x30")]
	public string ChallengeLocation;

	[Token(Token = "0x4001FAF")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsChallenge;

	[Token(Token = "0x600207A")]
	[Address(RVA = "0x18CAEB4", Offset = "0x18CAEB4", VA = "0x18CAEB4")]
	public ChallengeRewardEvent(string name, string specifier, string location)
	{
	}

	[Token(Token = "0x600207B")]
	[Address(RVA = "0x18CAEF4", Offset = "0x18CAEF4", VA = "0x18CAEF4", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
