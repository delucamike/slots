using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007FD")]
internal class DDNANonTracking : DDNABase
{
	[Token(Token = "0x2000E39")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D360", Offset = "0x84D360")]
	private sealed class _003CSend_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000E3A")]
		private sealed class _003CSend_003Ec__AnonStorey1
		{
			[Token(Token = "0x400473D")]
			[FieldOffset(Offset = "0x10")]
			internal bool succeeded;

			[Token(Token = "0x400473E")]
			[FieldOffset(Offset = "0x18")]
			internal Action onSuccess;

			[Token(Token = "0x400473F")]
			[FieldOffset(Offset = "0x20")]
			internal _003CSend_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005B0D")]
			[Address(RVA = "0xC806AC", Offset = "0xC806AC", VA = "0xC806AC")]
			public _003CSend_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6005B0E")]
			[Address(RVA = "0xC8073C", Offset = "0xC8073C", VA = "0xC8073C")]
			internal void _003C_003Em__0(int statusCode, string data, string error)
			{
			}
		}

		[Token(Token = "0x4004734")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Cattempts_003E__0;

		[Token(Token = "0x4004735")]
		[FieldOffset(Offset = "0x18")]
		internal Action<int, string, string> _003ConCompletion_003E__0;

		[Token(Token = "0x4004736")]
		[FieldOffset(Offset = "0x20")]
		internal Action onSuccess;

		[Token(Token = "0x4004737")]
		[FieldOffset(Offset = "0x28")]
		internal HttpRequest request;

		[Token(Token = "0x4004738")]
		[FieldOffset(Offset = "0x30")]
		internal DDNANonTracking _0024this;

		[Token(Token = "0x4004739")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400473A")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400473B")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x400473C")]
		[FieldOffset(Offset = "0x48")]
		private _003CSend_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x17000DE3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B09")]
			[Address(RVA = "0xC806B4", Offset = "0xC806B4", VA = "0xC806B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DE4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B0A")]
			[Address(RVA = "0xC806BC", Offset = "0xC806BC", VA = "0xC806BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B07")]
		[Address(RVA = "0xC80334", Offset = "0xC80334", VA = "0xC80334")]
		[DebuggerHidden]
		public _003CSend_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005B08")]
		[Address(RVA = "0xC80418", Offset = "0xC80418", VA = "0xC80418", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B0B")]
		[Address(RVA = "0xC806C4", Offset = "0xC806C4", VA = "0xC806C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B0C")]
		[Address(RVA = "0xC806D8", Offset = "0xC806D8", VA = "0xC806D8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40028DF")]
	[FieldOffset(Offset = "0x30")]
	private bool started;

	[Token(Token = "0x40028E0")]
	[FieldOffset(Offset = "0x31")]
	private bool uploading;

	[Token(Token = "0x170004E9")]
	internal override bool HasStarted
	{
		[Token(Token = "0x6002E91")]
		[Address(RVA = "0xC802F4", Offset = "0xC802F4", VA = "0xC802F4", Slot = "19")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004EA")]
	internal override bool IsUploading
	{
		[Token(Token = "0x6002E92")]
		[Address(RVA = "0xC802FC", Offset = "0xC802FC", VA = "0xC802FC", Slot = "20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170004EB")]
	[field: Token(Token = "0x40028E1")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D22C", Offset = "0x84D22C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D22C", Offset = "0x84D22C")]
	internal override string CrossGameUserID
	{
		[Token(Token = "0x6002E93")]
		[Address(RVA = "0xC80304", Offset = "0xC80304", VA = "0xC80304", Slot = "21")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D2E0", Offset = "0x84D2E0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E94")]
		[Address(RVA = "0xC8030C", Offset = "0xC8030C", VA = "0xC8030C", Slot = "22")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D2F0", Offset = "0x84D2F0")]
		set
		{
		}
	}

	[Token(Token = "0x170004EC")]
	[field: Token(Token = "0x40028E2")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D268", Offset = "0x84D268")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D268", Offset = "0x84D268")]
	internal override string PushNotificationToken
	{
		[Token(Token = "0x6002E95")]
		[Address(RVA = "0xC80314", Offset = "0xC80314", VA = "0xC80314", Slot = "25")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D300", Offset = "0x84D300")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E96")]
		[Address(RVA = "0xC8031C", Offset = "0xC8031C", VA = "0xC8031C", Slot = "26")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D310", Offset = "0x84D310")]
		set
		{
		}
	}

	[Token(Token = "0x170004ED")]
	[field: Token(Token = "0x40028E3")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D2A4", Offset = "0x84D2A4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D2A4", Offset = "0x84D2A4")]
	internal override string AndroidRegistrationID
	{
		[Token(Token = "0x6002E97")]
		[Address(RVA = "0xC80324", Offset = "0xC80324", VA = "0xC80324", Slot = "23")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D320", Offset = "0x84D320")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E98")]
		[Address(RVA = "0xC8032C", Offset = "0xC8032C", VA = "0xC8032C", Slot = "24")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D330", Offset = "0x84D330")]
		set
		{
		}
	}

	[Token(Token = "0x6002E81")]
	[Address(RVA = "0xC75850", Offset = "0xC75850", VA = "0xC75850")]
	internal DDNANonTracking(DDNA ddna)
	{
	}

	[Token(Token = "0x6002E82")]
	[Address(RVA = "0xC7F5B8", Offset = "0xC7F5B8", VA = "0xC7F5B8", Slot = "4")]
	internal override void OnApplicationPause(bool pauseStatus)
	{
	}

	[Token(Token = "0x6002E83")]
	[Address(RVA = "0xC7F5BC", Offset = "0xC7F5BC", VA = "0xC7F5BC", Slot = "5")]
	internal override void OnDestroy()
	{
	}

	[Token(Token = "0x6002E84")]
	[Address(RVA = "0xC7F5C0", Offset = "0xC7F5C0", VA = "0xC7F5C0", Slot = "6")]
	internal override void StartSDK(bool newPlayer)
	{
	}

	[Token(Token = "0x6002E85")]
	[Address(RVA = "0xC7F674", Offset = "0xC7F674", VA = "0xC7F674", Slot = "7")]
	internal override void StopSDK()
	{
	}

	[Token(Token = "0x6002E86")]
	internal override EventAction RecordEvent<T>(T gameEvent)
	{
		return null;
	}

	[Token(Token = "0x6002E87")]
	[Address(RVA = "0xC7F67C", Offset = "0xC7F67C", VA = "0xC7F67C", Slot = "9")]
	internal override EventAction RecordEvent(string eventName)
	{
		return null;
	}

	[Token(Token = "0x6002E88")]
	[Address(RVA = "0xC7F718", Offset = "0xC7F718", VA = "0xC7F718", Slot = "10")]
	internal override EventAction RecordEvent(string eventName, Dictionary<string, object> eventParams)
	{
		return null;
	}

	[Token(Token = "0x6002E89")]
	[Address(RVA = "0xC7F7B4", Offset = "0xC7F7B4", VA = "0xC7F7B4", Slot = "11")]
	internal override void RequestEngagement(Engagement engagement, Action<Dictionary<string, object>> callback)
	{
	}

	[Token(Token = "0x6002E8A")]
	[Address(RVA = "0xC7F834", Offset = "0xC7F834", VA = "0xC7F834", Slot = "12")]
	internal override void RequestEngagement(Engagement engagement, Action<Engagement> onCompleted, Action<Exception> onError)
	{
	}

	[Token(Token = "0x6002E8B")]
	[Address(RVA = "0xC7F93C", Offset = "0xC7F93C", VA = "0xC7F93C", Slot = "13")]
	internal override void RecordPushNotification(Dictionary<string, object> payload)
	{
	}

	[Token(Token = "0x6002E8C")]
	[Address(RVA = "0xC7F940", Offset = "0xC7F940", VA = "0xC7F940", Slot = "14")]
	internal override void RequestSessionConfiguration()
	{
	}

	[Token(Token = "0x6002E8D")]
	[Address(RVA = "0xC7F96C", Offset = "0xC7F96C", VA = "0xC7F96C", Slot = "15")]
	internal override void Upload()
	{
	}

	[Token(Token = "0x6002E8E")]
	[Address(RVA = "0xC7F970", Offset = "0xC7F970", VA = "0xC7F970", Slot = "16")]
	internal override void DownloadImageAssets()
	{
	}

	[Token(Token = "0x6002E8F")]
	[Address(RVA = "0xC7F9AC", Offset = "0xC7F9AC", VA = "0xC7F9AC", Slot = "17")]
	internal override void ClearPersistentData()
	{
	}

	[Token(Token = "0x6002E90")]
	[Address(RVA = "0xC7F9B0", Offset = "0xC7F9B0", VA = "0xC7F9B0", Slot = "18")]
	internal override void ForgetMe()
	{
	}

	[Token(Token = "0x6002E99")]
	[Address(RVA = "0xC80258", Offset = "0xC80258", VA = "0xC80258")]
	[DebuggerHidden]
	private IEnumerator Send(HttpRequest request, Action onSuccess)
	{
		return null;
	}

	[Token(Token = "0x6002E9A")]
	[Address(RVA = "0xC8033C", Offset = "0xC8033C", VA = "0xC8033C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D350", Offset = "0x84D350")]
	private void _003CForgetMe_003Em__0()
	{
	}
}
