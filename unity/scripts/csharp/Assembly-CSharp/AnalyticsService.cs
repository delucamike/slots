using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20005A1")]
public class AnalyticsService : UnityService<AnalyticsService>
{
	[Token(Token = "0x40020D2")]
	[FieldOffset(Offset = "0x18")]
	private List<BaseAnalyticsAdapter> _adapters;

	[Token(Token = "0x60020B1")]
	[Address(RVA = "0x18CF5FC", Offset = "0x18CF5FC", VA = "0x18CF5FC")]
	public AnalyticsService()
	{
	}

	[Token(Token = "0x60020B2")]
	[Address(RVA = "0x18CF674", Offset = "0x18CF674", VA = "0x18CF674")]
	public void RegisterAdapter(BaseAnalyticsAdapter adapter)
	{
	}

	[Token(Token = "0x60020B3")]
	public T GetAdapter<T>() where T : BaseAnalyticsAdapter
	{
		return null;
	}

	[Token(Token = "0x60020B4")]
	public List<T> GetAdapters<T>() where T : BaseAnalyticsAdapter
	{
		return null;
	}

	[Token(Token = "0x60020B5")]
	[Address(RVA = "0x18CD0F4", Offset = "0x18CD0F4", VA = "0x18CD0F4")]
	public void LogEvent(IAnalyticsEvent analyticEvent)
	{
	}

	[Token(Token = "0x60020B6")]
	[Address(RVA = "0x18CF6E0", Offset = "0x18CF6E0", VA = "0x18CF6E0")]
	public void ForceSendQueuedAnalytics()
	{
	}

	[Token(Token = "0x60020B7")]
	[Address(RVA = "0x18CF7F0", Offset = "0x18CF7F0", VA = "0x18CF7F0", Slot = "11")]
	public override void Update()
	{
	}

	[Token(Token = "0x60020B8")]
	[Address(RVA = "0x18CF8FC", Offset = "0x18CF8FC", VA = "0x18CF8FC")]
	public void SwitchAdapterStatus(bool enable)
	{
	}
}
