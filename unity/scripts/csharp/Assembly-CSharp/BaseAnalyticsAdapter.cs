using System;
using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x20005A2")]
public abstract class BaseAnalyticsAdapter
{
	[Token(Token = "0x20005A3")]
	public struct Event
	{
		[Token(Token = "0x40020D6")]
		[FieldOffset(Offset = "0x0")]
		public string Name;

		[Token(Token = "0x40020D7")]
		[FieldOffset(Offset = "0x8")]
		public Dictionary<string, object> Parameters;

		[Token(Token = "0x60020C1")]
		[Address(RVA = "0x1910550", Offset = "0x1910550", VA = "0x1910550")]
		public Event(string name, Dictionary<string, object> parameters)
		{
		}
	}

	[Token(Token = "0x40020D3")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<Type, Delegate> _eventToDelegateMap;

	[Token(Token = "0x40020D4")]
	[FieldOffset(Offset = "0x18")]
	private Queue<Tuple<IAnalyticsEvent, DateTime>> _asyncQueue;

	[Token(Token = "0x40020D5")]
	[FieldOffset(Offset = "0x20")]
	private bool _enabled;

	[Token(Token = "0x170002E9")]
	public bool Enabled
	{
		[Token(Token = "0x60020BA")]
		[Address(RVA = "0x1910178", Offset = "0x1910178", VA = "0x1910178")]
		get
		{
			return default;
		}
		[Token(Token = "0x60020BB")]
		[Address(RVA = "0x1910180", Offset = "0x1910180", VA = "0x1910180")]
		set
		{
		}
	}

	[Token(Token = "0x60020B9")]
	[Address(RVA = "0x19100D8", Offset = "0x19100D8", VA = "0x19100D8")]
	protected BaseAnalyticsAdapter()
	{
	}

	[Token(Token = "0x60020BC")]
	[Address(RVA = "0x191018C", Offset = "0x191018C", VA = "0x191018C")]
	public void LogEvent(IAnalyticsEvent analyticEvent)
	{
	}

	[Token(Token = "0x60020BD")]
	[Address(RVA = "0x19102C0", Offset = "0x19102C0", VA = "0x19102C0")]
	public void UpdateDeferredEvents()
	{
	}

	[Token(Token = "0x60020BE")]
	public abstract void ForceSendQueuedAnalytics();

	[Token(Token = "0x60020BF")]
	protected abstract bool CanCreateEvent();

	[Token(Token = "0x60020C0")]
	protected void MapEventType<T>(Action<T, DateTime> action)
	{
	}
}
