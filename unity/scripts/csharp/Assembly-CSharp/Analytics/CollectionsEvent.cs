using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200057F")]
public class CollectionsEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FE4")]
	[FieldOffset(Offset = "0x20")]
	public int CollectionID;

	[Token(Token = "0x4001FE5")]
	[FieldOffset(Offset = "0x24")]
	public bool CollectionCompleted;

	[Token(Token = "0x4001FE6")]
	[FieldOffset(Offset = "0x28")]
	public int Tier;

	[Token(Token = "0x4001FE7")]
	[FieldOffset(Offset = "0x2C")]
	public int UserLevel;

	[Token(Token = "0x4001FE8")]
	[FieldOffset(Offset = "0x30")]
	public long CreditsCollection;

	[Token(Token = "0x4001FE9")]
	[FieldOffset(Offset = "0x38")]
	public string SlotID;

	[Token(Token = "0x4001FEA")]
	[FieldOffset(Offset = "0x40")]
	public int PuzzlePiecesLeftBeforeNextTier;

	[Token(Token = "0x4001FEB")]
	[FieldOffset(Offset = "0x48")]
	public string CollectionChallengeId;

	[Token(Token = "0x6002088")]
	[Address(RVA = "0x18CB018", Offset = "0x18CB018", VA = "0x18CB018")]
	public CollectionsEvent(int id, bool completed, int tier, int userLevel, string slotID, int numberOfPiecesToNextTier, string challengeId)
	{
	}

	[Token(Token = "0x6002089")]
	[Address(RVA = "0x18CB08C", Offset = "0x18CB08C", VA = "0x18CB08C", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
