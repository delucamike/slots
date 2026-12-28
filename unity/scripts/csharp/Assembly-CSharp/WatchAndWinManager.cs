using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20001A8")]
public class WatchAndWinManager
{
	[Token(Token = "0x20001A9")]
	public enum Status
	{
		[Token(Token = "0x40007F1")]
		DidNotParticipate,
		[Token(Token = "0x40007F2")]
		Won,
		[Token(Token = "0x40007F3")]
		Lost
	}

	[Token(Token = "0x40007EC")]
	[FieldOffset(Offset = "0x0")]
	private static WatchAndWinManager _instance;

	[Token(Token = "0x40007ED")]
	[FieldOffset(Offset = "0x10")]
	private WatchAndWinEventsData _eventsData;

	[Token(Token = "0x40007EE")]
	[FieldOffset(Offset = "0x18")]
	private WatchAndWinEventSlotsData _eventSlotsData;

	[Token(Token = "0x40007EF")]
	[FieldOffset(Offset = "0x20")]
	private WatchAndWinEventsData.WatchAndWinEventDefinition _eventDefinition;

	[Token(Token = "0x170000E1")]
	public static WatchAndWinManager Instance
	{
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0x9D87B4", Offset = "0x9D87B4", VA = "0x9D87B4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60008E6")]
	[Address(RVA = "0x9D86D8", Offset = "0x9D86D8", VA = "0x9D86D8")]
	public WatchAndWinManager()
	{
	}

	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x9D8874", Offset = "0x9D8874", VA = "0x9D8874")]
	public void InitializeSweepstakes(string eventId)
	{
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0x9D89F4", Offset = "0x9D89F4", VA = "0x9D89F4")]
	public List<WatchAndWinEventSlotsData.WatchAndWinEventSlotDefinition> GetConfigurations()
	{
		return null;
	}

	[Token(Token = "0x60008EA")]
	[Address(RVA = "0x9D8B14", Offset = "0x9D8B14", VA = "0x9D8B14")]
	public string GetWinningConfigurationId()
	{
		return null;
	}

	[Token(Token = "0x60008EB")]
	[Address(RVA = "0x9D8B2C", Offset = "0x9D8B2C", VA = "0x9D8B2C")]
	public WatchAndWinEventSlotsData.WatchAndWinEventSlotDefinition GetWinningConfiguration()
	{
		return null;
	}

	[Token(Token = "0x60008EC")]
	[Address(RVA = "0x9D8B84", Offset = "0x9D8B84", VA = "0x9D8B84")]
	public void ClearSave()
	{
	}
}
