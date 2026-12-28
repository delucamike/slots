using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000082")]
public class MilestoneCollectibleThresholdsDatabase : BaseDatabase
{
	[Serializable]
	[Token(Token = "0x2000083")]
	public class MilestoneCollectibleThresholdData
	{
		[Token(Token = "0x4000330")]
		[FieldOffset(Offset = "0x10")]
		public int VFXQuantity;

		[Token(Token = "0x4000331")]
		[FieldOffset(Offset = "0x14")]
		public float CollectiblesThreshold;

		[Token(Token = "0x6000464")]
		[Address(RVA = "0x18A6070", Offset = "0x18A6070", VA = "0x18A6070")]
		public MilestoneCollectibleThresholdData()
		{
		}
	}

	[Token(Token = "0x400032F")]
	[FieldOffset(Offset = "0x18")]
	public List<MilestoneCollectibleThresholdData> CollectibleThresholds;

	[Token(Token = "0x6000463")]
	[Address(RVA = "0x18A6068", Offset = "0x18A6068", VA = "0x18A6068")]
	public MilestoneCollectibleThresholdsDatabase()
	{
	}
}
