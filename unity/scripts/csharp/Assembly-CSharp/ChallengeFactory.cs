using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200006B")]
public class ChallengeFactory
{
	[Token(Token = "0x200006C")]
	public enum Locations
	{
		[Token(Token = "0x40002D7")]
		Invalid,
		[Token(Token = "0x40002D8")]
		Slots,
		[Token(Token = "0x40002D9")]
		World,
		[Token(Token = "0x40002DA")]
		None
	}

	[Token(Token = "0x200006D")]
	public struct ChallengeData
	{
		[Token(Token = "0x40002DB")]
		[FieldOffset(Offset = "0x0")]
		public string ChallengeID;

		[Token(Token = "0x40002DC")]
		[FieldOffset(Offset = "0x8")]
		public string Icon;

		[Token(Token = "0x40002DD")]
		[FieldOffset(Offset = "0x10")]
		public string Title;

		[Token(Token = "0x40002DE")]
		[FieldOffset(Offset = "0x18")]
		public string Description;

		[Token(Token = "0x40002DF")]
		[FieldOffset(Offset = "0x20")]
		public TrackerManager.TrackerType Type;

		[Token(Token = "0x40002E0")]
		[FieldOffset(Offset = "0x28")]
		public string Specifier;

		[Token(Token = "0x40002E1")]
		[FieldOffset(Offset = "0x30")]
		public string Location;

		[Token(Token = "0x40002E2")]
		[FieldOffset(Offset = "0x38")]
		public string RewardId;

		[Token(Token = "0x40002E3")]
		[FieldOffset(Offset = "0x40")]
		public long Goal;

		[Token(Token = "0x40002E4")]
		[FieldOffset(Offset = "0x48")]
		public bool TrackValue;

		[Token(Token = "0x40002E5")]
		[FieldOffset(Offset = "0x50")]
		public long TriggerCount;
	}

	[Token(Token = "0x40002D2")]
	[FieldOffset(Offset = "0x10")]
	private List<ChallengeData> _challengeData;

	[Token(Token = "0x40002D3")]
	[FieldOffset(Offset = "0x18")]
	private List<string> _challengeIds;

	[Token(Token = "0x40002D4")]
	[FieldOffset(Offset = "0x20")]
	private List<string> _unlockedSlots;

	[Token(Token = "0x40002D5")]
	[FieldOffset(Offset = "0x28")]
	private List<string> _unusedSlots;

	[Token(Token = "0x60003F8")]
	[Address(RVA = "0xA67720", Offset = "0xA67720", VA = "0xA67720")]
	public ChallengeFactory()
	{
	}

	[Token(Token = "0x60003F9")]
	[Address(RVA = "0xA67804", Offset = "0xA67804", VA = "0xA67804")]
	public ChallengeFactory(List<string> challengeIds)
	{
	}

	[Token(Token = "0x60003FA")]
	[Address(RVA = "0xA67748", Offset = "0xA67748", VA = "0xA67748")]
	private void InitFactory()
	{
	}

	[Token(Token = "0x60003FB")]
	[Address(RVA = "0xA67838", Offset = "0xA67838", VA = "0xA67838")]
	public List<ChallengeData> CreateRandomChallenges()
	{
		return null;
	}

	[Token(Token = "0x60003FC")]
	[Address(RVA = "0xA67C70", Offset = "0xA67C70", VA = "0xA67C70")]
	public List<ChallengeData> CreateCollectionsChallenges()
	{
		return null;
	}

	[Token(Token = "0x60003FD")]
	[Address(RVA = "0xA6826C", Offset = "0xA6826C", VA = "0xA6826C")]
	public List<ChallengeData> CreateNextCollectionChallenge(string slotId)
	{
		return null;
	}

	[Token(Token = "0x60003FE")]
	[Address(RVA = "0xA679D4", Offset = "0xA679D4", VA = "0xA679D4")]
	public List<ChallengeData> CreateChallenges()
	{
		return null;
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0xA6785C", Offset = "0xA6785C", VA = "0xA6785C")]
	private void SelectRandomChallengeDatas()
	{
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0xA68528", Offset = "0xA68528", VA = "0xA68528")]
	private void PopulateChallengeData()
	{
	}

	[Token(Token = "0x6000401")]
	[Address(RVA = "0xA6896C", Offset = "0xA6896C", VA = "0xA6896C")]
	private void ModifyChallengeIfNeeded(ref ChallengeData challenge)
	{
	}

	[Token(Token = "0x6000402")]
	[Address(RVA = "0xA6876C", Offset = "0xA6876C", VA = "0xA6876C")]
	private string GenerateLocation(string locationData, string specifier)
	{
		return null;
	}

	[Token(Token = "0x6000403")]
	[Address(RVA = "0xA68ACC", Offset = "0xA68ACC", VA = "0xA68ACC")]
	private string GenerateRandomSlot(string specifier)
	{
		return null;
	}

	[Token(Token = "0x6000404")]
	[Address(RVA = "0xA68EB0", Offset = "0xA68EB0", VA = "0xA68EB0")]
	private string GenerateRandomWorld()
	{
		return null;
	}
}
