using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000588")]
public class KochavaAttributionDataEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002018")]
	[FieldOffset(Offset = "0x10")]
	public int? InstallId;

	[Token(Token = "0x4002019")]
	[FieldOffset(Offset = "0x18")]
	public string KochavaDeviceId;

	[Token(Token = "0x400201A")]
	[FieldOffset(Offset = "0x20")]
	public string DeviceId;

	[Token(Token = "0x400201B")]
	[FieldOffset(Offset = "0x28")]
	public string AdvertisingId;

	[Token(Token = "0x400201C")]
	[FieldOffset(Offset = "0x30")]
	public string KrakenId;

	[Token(Token = "0x400201D")]
	[FieldOffset(Offset = "0x38")]
	public string AcquisitionChannel;

	[Token(Token = "0x400201E")]
	[FieldOffset(Offset = "0x40")]
	public string AttributionAdId;

	[Token(Token = "0x400201F")]
	[FieldOffset(Offset = "0x48")]
	public string AttributionClickId;

	[Token(Token = "0x4002020")]
	[FieldOffset(Offset = "0x50")]
	public string AttributionCreativeId;

	[Token(Token = "0x4002021")]
	[FieldOffset(Offset = "0x58")]
	public string AttributionEventName;

	[Token(Token = "0x4002022")]
	[FieldOffset(Offset = "0x60")]
	public string AttributionSiteId;

	[Token(Token = "0x4002023")]
	[FieldOffset(Offset = "0x68")]
	public string AttributionTimestamp;

	[Token(Token = "0x4002024")]
	[FieldOffset(Offset = "0x70")]
	public string AttributionTrackingPartner;

	[Token(Token = "0x6002092")]
	[Address(RVA = "0x18CC2B0", Offset = "0x18CC2B0", VA = "0x18CC2B0")]
	public KochavaAttributionDataEvent()
	{
	}
}
