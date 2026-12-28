using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000013")]
public class AchievementManager : ManagerSingleton<AchievementManager>
{
	[Token(Token = "0x2000014")]
	public class AchievementContent
	{
		[Token(Token = "0x4000067")]
		[FieldOffset(Offset = "0x10")]
		public string AchievementID;

		[Token(Token = "0x4000068")]
		[FieldOffset(Offset = "0x18")]
		public string Icon;

		[Token(Token = "0x4000069")]
		[FieldOffset(Offset = "0x20")]
		public string Title;

		[Token(Token = "0x400006A")]
		[FieldOffset(Offset = "0x28")]
		public string Description;

		[Token(Token = "0x400006B")]
		[FieldOffset(Offset = "0x30")]
		public bool Completed;

		[Token(Token = "0x400006C")]
		[FieldOffset(Offset = "0x38")]
		public string RewardID;

		[Token(Token = "0x400006D")]
		[FieldOffset(Offset = "0x40")]
		public TrackerProgression LiveTracker;

		[Token(Token = "0x600009A")]
		[Address(RVA = "0x1976404", Offset = "0x1976404", VA = "0x1976404")]
		public AchievementContent()
		{
		}
	}

	[Token(Token = "0x4000066")]
	[FieldOffset(Offset = "0x18")]
	private List<List<AchievementContent>> _achievements;

	[Token(Token = "0x1700001A")]
	public List<List<AchievementContent>> Achievements
	{
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x1975E1C", Offset = "0x1975E1C", VA = "0x1975E1C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x1975DAC", Offset = "0x1975DAC", VA = "0x1975DAC")]
	public AchievementManager()
	{
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1975E24", Offset = "0x1975E24", VA = "0x1975E24")]
	public void InitializeAchievements()
	{
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x197640C", Offset = "0x197640C", VA = "0x197640C")]
	private void OnAchievementCompleted(TrackerProgression completedAchievement)
	{
	}

	[Token(Token = "0x6000098")]
	[Address(RVA = "0x1976A30", Offset = "0x1976A30", VA = "0x1976A30")]
	private void LoadAchievements()
	{
	}

	[Token(Token = "0x6000099")]
	[Address(RVA = "0x1976A94", Offset = "0x1976A94", VA = "0x1976A94")]
	private void SaveAchievements()
	{
	}
}
