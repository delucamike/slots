using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007FC")]
internal class DDNAImpl : DDNABase
{
	[Token(Token = "0x2000E36")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D16C", Offset = "0x84D16C")]
	private sealed class _003CUploadCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400471F")]
		[FieldOffset(Offset = "0x10")]
		internal List<string> _003Cevents_003E__1;

		[Token(Token = "0x4004720")]
		[FieldOffset(Offset = "0x18")]
		internal Action<bool, int> _003CpostCb_003E__2;

		[Token(Token = "0x4004721")]
		[FieldOffset(Offset = "0x20")]
		internal DDNAImpl _0024this;

		[Token(Token = "0x4004722")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004723")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004724")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000DDF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005AF9")]
			[Address(RVA = "0xC7F2F0", Offset = "0xC7F2F0", VA = "0xC7F2F0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DE0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005AFA")]
			[Address(RVA = "0xC7F2F8", Offset = "0xC7F2F8", VA = "0xC7F2F8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005AF7")]
		[Address(RVA = "0xC7CA7C", Offset = "0xC7CA7C", VA = "0xC7CA7C")]
		[DebuggerHidden]
		public _003CUploadCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005AF8")]
		[Address(RVA = "0xC7EBB4", Offset = "0xC7EBB4", VA = "0xC7EBB4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005AFB")]
		[Address(RVA = "0xC7F300", Offset = "0xC7F300", VA = "0xC7F300", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005AFC")]
		[Address(RVA = "0xC7F344", Offset = "0xC7F344", VA = "0xC7F344", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005AFD")]
		[Address(RVA = "0xC7F3A8", Offset = "0xC7F3A8", VA = "0xC7F3A8")]
		internal void _003C_003Em__0(bool succeeded, int statusCode)
		{
		}

		[Token(Token = "0x6005AFE")]
		[Address(RVA = "0xC7F2C8", Offset = "0xC7F2C8", VA = "0xC7F2C8")]
		private void _003C_003E__Finally0()
		{
		}
	}

	[Token(Token = "0x2000E37")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D1CC", Offset = "0x84D1CC")]
	private sealed class _003CPostEvents_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000E38")]
		private sealed class _003CPostEvents_003Ec__AnonStorey4
		{
			[Token(Token = "0x4004731")]
			[FieldOffset(Offset = "0x10")]
			internal bool succeeded;

			[Token(Token = "0x4004732")]
			[FieldOffset(Offset = "0x14")]
			internal int status;

			[Token(Token = "0x4004733")]
			[FieldOffset(Offset = "0x18")]
			internal _003CPostEvents_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6005B05")]
			[Address(RVA = "0xC7E53C", Offset = "0xC7E53C", VA = "0xC7E53C")]
			public _003CPostEvents_003Ec__AnonStorey4()
			{
			}

			[Token(Token = "0x6005B06")]
			[Address(RVA = "0xC7E7C4", Offset = "0xC7E7C4", VA = "0xC7E7C4")]
			internal void _003C_003Em__0(int statusCode, string data, string error)
			{
			}
		}

		[Token(Token = "0x4004725")]
		[FieldOffset(Offset = "0x10")]
		internal string[] events;

		[Token(Token = "0x4004726")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CbulkEvent_003E__0;

		[Token(Token = "0x4004727")]
		[FieldOffset(Offset = "0x20")]
		internal string _003Curl_003E__1;

		[Token(Token = "0x4004728")]
		[FieldOffset(Offset = "0x28")]
		internal int _003Cattempts_003E__0;

		[Token(Token = "0x4004729")]
		[FieldOffset(Offset = "0x30")]
		internal Action<int, string, string> _003CcompletionHandler_003E__0;

		[Token(Token = "0x400472A")]
		[FieldOffset(Offset = "0x38")]
		internal HttpRequest _003Crequest_003E__0;

		[Token(Token = "0x400472B")]
		[FieldOffset(Offset = "0x40")]
		internal Action<bool, int> resultCallback;

		[Token(Token = "0x400472C")]
		[FieldOffset(Offset = "0x48")]
		internal DDNAImpl _0024this;

		[Token(Token = "0x400472D")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x400472E")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x400472F")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x4004730")]
		[FieldOffset(Offset = "0x60")]
		private _003CPostEvents_003Ec__AnonStorey4 _0024locvar0;

		[Token(Token = "0x17000DE1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B01")]
			[Address(RVA = "0xC7E73C", Offset = "0xC7E73C", VA = "0xC7E73C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DE2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B02")]
			[Address(RVA = "0xC7E744", Offset = "0xC7E744", VA = "0xC7E744", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005AFF")]
		[Address(RVA = "0xC7CB24", Offset = "0xC7CB24", VA = "0xC7CB24")]
		[DebuggerHidden]
		public _003CPostEvents_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005B00")]
		[Address(RVA = "0xC7E004", Offset = "0xC7E004", VA = "0xC7E004", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B03")]
		[Address(RVA = "0xC7E74C", Offset = "0xC7E74C", VA = "0xC7E74C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B04")]
		[Address(RVA = "0xC7E760", Offset = "0xC7E760", VA = "0xC7E760", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40028CC")]
	[FieldOffset(Offset = "0x30")]
	private readonly EventStore eventStore;

	[Token(Token = "0x40028CD")]
	[FieldOffset(Offset = "0x38")]
	private readonly EngageCache engageCache;

	[Token(Token = "0x40028CE")]
	[FieldOffset(Offset = "0x40")]
	private readonly ActionStore actionStore;

	[Token(Token = "0x40028CF")]
	[FieldOffset(Offset = "0x48")]
	private bool started;

	[Token(Token = "0x40028D0")]
	[FieldOffset(Offset = "0x49")]
	private bool uploading;

	[Token(Token = "0x40028D1")]
	[FieldOffset(Offset = "0x50")]
	private DateTime lastActive;

	[Token(Token = "0x40028D2")]
	[FieldOffset(Offset = "0x60")]
	private GameEvent launchNotificationEvent;

	[Token(Token = "0x40028D3")]
	[FieldOffset(Offset = "0x68")]
	private string pushNotificationToken;

	[Token(Token = "0x40028D4")]
	[FieldOffset(Offset = "0x70")]
	private string androidRegistrationId;

	[Token(Token = "0x40028D5")]
	[FieldOffset(Offset = "0x78")]
	private ReadOnlyCollection<string> whitelistDps;

	[Token(Token = "0x40028D6")]
	[FieldOffset(Offset = "0x80")]
	private ReadOnlyCollection<string> whitelistEvents;

	[Token(Token = "0x40028D7")]
	[FieldOffset(Offset = "0x88")]
	private Dictionary<string, ReadOnlyCollection<EventTrigger>> eventTriggers;

	[Token(Token = "0x40028D8")]
	[FieldOffset(Offset = "0x90")]
	private ReadOnlyCollection<string> cacheImages;

	[Token(Token = "0x40028D9")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D03C", Offset = "0x84D03C")]
	private static Func<object, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x40028DA")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D04C", Offset = "0x84D04C")]
	private static Func<object, string> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x40028DB")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D05C", Offset = "0x84D05C")]
	private static Func<EventTrigger, string> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x40028DC")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D06C", Offset = "0x84D06C")]
	private static Func<IGrouping<string, EventTrigger>, string> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x40028DD")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D07C", Offset = "0x84D07C")]
	private static Func<IGrouping<string, EventTrigger>, ReadOnlyCollection<EventTrigger>> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x40028DE")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D08C", Offset = "0x84D08C")]
	private static Func<object, string> _003C_003Ef__am_0024cache5;

	[Token(Token = "0x170004E4")]
	internal override bool HasStarted
	{
		[Token(Token = "0x6002E6C")]
		[Address(RVA = "0xC7C5EC", Offset = "0xC7C5EC", VA = "0xC7C5EC", Slot = "19")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004E5")]
	internal override bool IsUploading
	{
		[Token(Token = "0x6002E6D")]
		[Address(RVA = "0xC7C5F4", Offset = "0xC7C5F4", VA = "0xC7C5F4", Slot = "20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004E6")]
	internal override string CrossGameUserID
	{
		[Token(Token = "0x6002E6E")]
		[Address(RVA = "0xC7C5FC", Offset = "0xC7C5FC", VA = "0xC7C5FC", Slot = "21")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E6F")]
		[Address(RVA = "0xC7C650", Offset = "0xC7C650", VA = "0xC7C650", Slot = "22")]
		set
		{
		}
	}

	[Token(Token = "0x170004E7")]
	internal override string AndroidRegistrationID
	{
		[Token(Token = "0x6002E70")]
		[Address(RVA = "0xC7C7CC", Offset = "0xC7C7CC", VA = "0xC7C7CC", Slot = "23")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E71")]
		[Address(RVA = "0xC7C7D4", Offset = "0xC7C7D4", VA = "0xC7C7D4", Slot = "24")]
		set
		{
		}
	}

	[Token(Token = "0x170004E8")]
	internal override string PushNotificationToken
	{
		[Token(Token = "0x6002E72")]
		[Address(RVA = "0xC7C924", Offset = "0xC7C924", VA = "0xC7C924", Slot = "25")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E73")]
		[Address(RVA = "0xC7C92C", Offset = "0xC7C92C", VA = "0xC7C92C", Slot = "26")]
		set
		{
		}
	}

	[Token(Token = "0x6002E5C")]
	[Address(RVA = "0xC758EC", Offset = "0xC758EC", VA = "0xC758EC")]
	internal DDNAImpl(DDNA ddna)
	{
	}

	[Token(Token = "0x6002E5D")]
	[Address(RVA = "0xC78D28", Offset = "0xC78D28", VA = "0xC78D28", Slot = "4")]
	internal override void OnApplicationPause(bool pauseStatus)
	{
	}

	[Token(Token = "0x6002E5E")]
	[Address(RVA = "0xC794B8", Offset = "0xC794B8", VA = "0xC794B8", Slot = "5")]
	internal override void OnDestroy()
	{
	}

	[Token(Token = "0x6002E5F")]
	[Address(RVA = "0xC79550", Offset = "0xC79550", VA = "0xC79550", Slot = "6")]
	internal override void StartSDK(bool newPlayer)
	{
	}

	[Token(Token = "0x6002E60")]
	[Address(RVA = "0xC79FE0", Offset = "0xC79FE0", VA = "0xC79FE0", Slot = "7")]
	internal override void StopSDK()
	{
	}

	[Token(Token = "0x6002E61")]
	internal override EventAction RecordEvent<T>(T gameEvent)
	{
		return null;
	}

	[Token(Token = "0x6002E62")]
	[Address(RVA = "0xC7A174", Offset = "0xC7A174", VA = "0xC7A174", Slot = "9")]
	internal override EventAction RecordEvent(string eventName)
	{
		return null;
	}

	[Token(Token = "0x6002E63")]
	[Address(RVA = "0xC7A270", Offset = "0xC7A270", VA = "0xC7A270", Slot = "10")]
	internal override EventAction RecordEvent(string eventName, Dictionary<string, object> eventParams)
	{
		return null;
	}

	[Token(Token = "0x6002E64")]
	[Address(RVA = "0xC7A444", Offset = "0xC7A444", VA = "0xC7A444", Slot = "11")]
	internal override void RequestEngagement(Engagement engagement, Action<Dictionary<string, object>> callback)
	{
	}

	[Token(Token = "0x6002E65")]
	[Address(RVA = "0xC7AB8C", Offset = "0xC7AB8C", VA = "0xC7AB8C", Slot = "12")]
	internal override void RequestEngagement(Engagement engagement, Action<Engagement> onCompleted, Action<Exception> onError)
	{
	}

	[Token(Token = "0x6002E66")]
	[Address(RVA = "0xC7B148", Offset = "0xC7B148", VA = "0xC7B148", Slot = "13")]
	internal override void RecordPushNotification(Dictionary<string, object> payload)
	{
	}

	[Token(Token = "0x6002E67")]
	[Address(RVA = "0xC7BA08", Offset = "0xC7BA08", VA = "0xC7BA08", Slot = "14")]
	internal override void RequestSessionConfiguration()
	{
	}

	[Token(Token = "0x6002E68")]
	[Address(RVA = "0xC7C098", Offset = "0xC7C098", VA = "0xC7C098", Slot = "15")]
	internal override void Upload()
	{
	}

	[Token(Token = "0x6002E69")]
	[Address(RVA = "0xC7C1F8", Offset = "0xC7C1F8", VA = "0xC7C1F8", Slot = "16")]
	internal override void DownloadImageAssets()
	{
	}

	[Token(Token = "0x6002E6A")]
	[Address(RVA = "0xC7C3F0", Offset = "0xC7C3F0", VA = "0xC7C3F0", Slot = "17")]
	internal override void ClearPersistentData()
	{
	}

	[Token(Token = "0x6002E6B")]
	[Address(RVA = "0xC7C5A4", Offset = "0xC7C5A4", VA = "0xC7C5A4", Slot = "18")]
	internal override void ForgetMe()
	{
	}

	[Token(Token = "0x6002E74")]
	[Address(RVA = "0xC7C18C", Offset = "0xC7C18C", VA = "0xC7C18C")]
	[DebuggerHidden]
	private IEnumerator UploadCoroutine()
	{
		return null;
	}

	[Token(Token = "0x6002E75")]
	[Address(RVA = "0xC7CA84", Offset = "0xC7CA84", VA = "0xC7CA84")]
	[DebuggerHidden]
	private IEnumerator PostEvents(string[] events, Action<bool, int> resultCallback)
	{
		return null;
	}

	[Token(Token = "0x6002E76")]
	[Address(RVA = "0xC798E8", Offset = "0xC798E8", VA = "0xC798E8")]
	private void TriggerDefaultEvents(bool newPlayer)
	{
	}

	[Token(Token = "0x6002E77")]
	[Address(RVA = "0xC7CB44", Offset = "0xC7CB44", VA = "0xC7CB44")]
	private void HandleSessionConfigurationCallback(Dictionary<string, object> response)
	{
	}

	[Token(Token = "0x6002E78")]
	[Address(RVA = "0xC7D5BC", Offset = "0xC7D5BC", VA = "0xC7D5BC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D0BC", Offset = "0x84D0BC")]
	private void _003CDownloadImageAssets_003Em__0()
	{
	}

	[Token(Token = "0x6002E79")]
	[Address(RVA = "0xC7D650", Offset = "0xC7D650", VA = "0xC7D650")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D0CC", Offset = "0x84D0CC")]
	private void _003CDownloadImageAssets_003Em__1(string e)
	{
	}

	[Token(Token = "0x6002E7A")]
	[Address(RVA = "0xC7D71C", Offset = "0xC7D71C", VA = "0xC7D71C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D0DC", Offset = "0x84D0DC")]
	private static string _003CHandleSessionConfigurationCallback_003Em__2(object e)
	{
		return null;
	}

	[Token(Token = "0x6002E7B")]
	[Address(RVA = "0xC7D780", Offset = "0xC7D780", VA = "0xC7D780")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D0EC", Offset = "0x84D0EC")]
	private static string _003CHandleSessionConfigurationCallback_003Em__3(object e)
	{
		return null;
	}

	[Token(Token = "0x6002E7C")]
	[Address(RVA = "0xC7D7E4", Offset = "0xC7D7E4", VA = "0xC7D7E4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D0FC", Offset = "0x84D0FC")]
	private EventTrigger _003CHandleSessionConfigurationCallback_003Em__4(object e, int i)
	{
		return null;
	}

	[Token(Token = "0x6002E7D")]
	[Address(RVA = "0xC7DE20", Offset = "0xC7DE20", VA = "0xC7DE20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D10C", Offset = "0x84D10C")]
	private static string _003CHandleSessionConfigurationCallback_003Em__5(EventTrigger e)
	{
		return null;
	}

	[Token(Token = "0x6002E7E")]
	[Address(RVA = "0xC7DE50", Offset = "0xC7DE50", VA = "0xC7DE50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D11C", Offset = "0x84D11C")]
	private static string _003CHandleSessionConfigurationCallback_003Em__6(IGrouping<string, EventTrigger> e)
	{
		return null;
	}

	[Token(Token = "0x6002E7F")]
	[Address(RVA = "0xC7DEFC", Offset = "0xC7DEFC", VA = "0xC7DEFC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D12C", Offset = "0x84D12C")]
	private static ReadOnlyCollection<EventTrigger> _003CHandleSessionConfigurationCallback_003Em__7(IGrouping<string, EventTrigger> e)
	{
		return null;
	}

	[Token(Token = "0x6002E80")]
	[Address(RVA = "0xC7DFA0", Offset = "0xC7DFA0", VA = "0xC7DFA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D13C", Offset = "0x84D13C")]
	private static string _003CHandleSessionConfigurationCallback_003Em__8(object e)
	{
		return null;
	}
}
