using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Analytics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001B2")]
public class KochavaAnalyticsAdapter : BaseAnalyticsAdapter
{
	[Token(Token = "0x2000AFE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821820", Offset = "0x821820")]
	private sealed class _003CLogUnAttributedEvents_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400367C")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CtimeOut_003E__0;

		[Token(Token = "0x400367D")]
		[FieldOffset(Offset = "0x18")]
		internal KochavaAnalyticsAdapter _0024this;

		[Token(Token = "0x400367E")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400367F")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003680")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x1700098F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B74")]
			[Address(RVA = "0x90D39C", Offset = "0x90D39C", VA = "0x90D39C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000990")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B75")]
			[Address(RVA = "0x90D3A4", Offset = "0x90D3A4", VA = "0x90D3A4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B72")]
		[Address(RVA = "0x90C4FC", Offset = "0x90C4FC", VA = "0x90C4FC")]
		[DebuggerHidden]
		public _003CLogUnAttributedEvents_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B73")]
		[Address(RVA = "0x90D1B0", Offset = "0x90D1B0", VA = "0x90D1B0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B76")]
		[Address(RVA = "0x90D3AC", Offset = "0x90D3AC", VA = "0x90D3AC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B77")]
		[Address(RVA = "0x90D3C0", Offset = "0x90D3C0", VA = "0x90D3C0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000842")]
	private const string _kNetworkKey = "network_key";

	[Token(Token = "0x4000843")]
	private const string _kTrackerId = "tracker_id";

	[Token(Token = "0x4000844")]
	private const string _kCreativeId = "creative_id";

	[Token(Token = "0x4000845")]
	private const string _kAttributionAction = "attribution_action";

	[Token(Token = "0x4000846")]
	private const string _kSiteId = "site_id";

	[Token(Token = "0x4000847")]
	private const string _kDate = "date";

	[Token(Token = "0x4000848")]
	private const string _kNetwork = "network";

	[Token(Token = "0x4000849")]
	private const string _kClickId = "click_id";

	[Token(Token = "0x400084A")]
	private const string _kDeviceId = "device_id";

	[Token(Token = "0x400084B")]
	private const int _kAttributionTimeOut = 5;

	[Token(Token = "0x400084C")]
	private const string _kUnattributed = "Unattributed";

	[Token(Token = "0x400084D")]
	[FieldOffset(Offset = "0x24")]
	private int _numberOfSpins;

	[Token(Token = "0x400084E")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int _spinsForGameplayEvent;

	[Token(Token = "0x400084F")]
	[FieldOffset(Offset = "0x30")]
	private string _advertisingId;

	[Token(Token = "0x4000850")]
	[FieldOffset(Offset = "0x38")]
	private bool _attributed;

	[Token(Token = "0x60009AD")]
	[Address(RVA = "0x90C210", Offset = "0x90C210", VA = "0x90C210")]
	public KochavaAnalyticsAdapter()
	{
	}

	[Token(Token = "0x60009AE")]
	[Address(RVA = "0x90C3C8", Offset = "0x90C3C8", VA = "0x90C3C8")]
	public void BindAttributionEvent()
	{
	}

	[Token(Token = "0x60009AF")]
	[Address(RVA = "0x90C490", Offset = "0x90C490", VA = "0x90C490")]
	[DebuggerHidden]
	public IEnumerator LogUnAttributedEvents()
	{
		return null;
	}

	[Token(Token = "0x60009B0")]
	[Address(RVA = "0x90C504", Offset = "0x90C504", VA = "0x90C504", Slot = "4")]
	public override void ForceSendQueuedAnalytics()
	{
	}

	[Token(Token = "0x60009B1")]
	[Address(RVA = "0x90C508", Offset = "0x90C508", VA = "0x90C508", Slot = "5")]
	protected override bool CanCreateEvent()
	{
		return default;
	}

	[Token(Token = "0x60009B2")]
	[Address(RVA = "0x90C6E0", Offset = "0x90C6E0", VA = "0x90C6E0")]
	private void OnAttributionDataReceived(string attributionData)
	{
	}

	[Token(Token = "0x60009B3")]
	[Address(RVA = "0x90CDA4", Offset = "0x90CDA4", VA = "0x90CDA4")]
	private void LogGameStartedEvent(GameStartedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60009B4")]
	[Address(RVA = "0x90CFD8", Offset = "0x90CFD8", VA = "0x90CFD8")]
	private void LogChangeSceneEvent(ChangeSceneEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60009B5")]
	[Address(RVA = "0x90D114", Offset = "0x90D114", VA = "0x90D114")]
	private void LogSpinEvent(SpinOutcomeEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60009B6")]
	[Address(RVA = "0x90CE50", Offset = "0x90CE50", VA = "0x90CE50")]
	private void SendEvent(string eventName, Dictionary<string, object> parameters)
	{
	}

	[Token(Token = "0x60009B7")]
	[Address(RVA = "0x90D1A8", Offset = "0x90D1A8", VA = "0x90D1A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821810", Offset = "0x821810")]
	private void _003CKochavaAnalyticsAdapter_003Em__0(string advertisingId, bool trackingEnabled, string error)
	{
	}
}
