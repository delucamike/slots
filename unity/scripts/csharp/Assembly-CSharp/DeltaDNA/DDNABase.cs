using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x20007FB")]
internal abstract class DDNABase
{
	[Token(Token = "0x40028C5")]
	[FieldOffset(Offset = "0x0")]
	protected static Func<DateTime?> TimestampFunc;

	[Token(Token = "0x40028C6")]
	[FieldOffset(Offset = "0x10")]
	protected readonly DDNA ddna;

	[Token(Token = "0x40028C7")]
	[FieldOffset(Offset = "0x18")]
	protected readonly GameObject gameObject;

	[Token(Token = "0x40028CA")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CFCC", Offset = "0x84CFCC")]
	private static Func<DateTime?> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x40028CB")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CFDC", Offset = "0x84CFDC")]
	private static Func<DateTime?> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170004D4")]
	[field: Token(Token = "0x40028C8")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CF54", Offset = "0x84CF54")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CF54", Offset = "0x84CF54")]
	internal ImageMessageStore ImageMessageStore
	{
		[Token(Token = "0x6002E3C")]
		[Address(RVA = "0xC77A6C", Offset = "0xC77A6C", VA = "0xC77A6C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CFEC", Offset = "0x84CFEC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E3D")]
		[Address(RVA = "0xC77FC4", Offset = "0xC77FC4", VA = "0xC77FC4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CFFC", Offset = "0x84CFFC")]
		set
		{
		}
	}

	[Token(Token = "0x170004D5")]
	[field: Token(Token = "0x40028C9")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CF90", Offset = "0x84CF90")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84CF90", Offset = "0x84CF90")]
	internal EngageFactory EngageFactory
	{
		[Token(Token = "0x6002E3E")]
		[Address(RVA = "0xC777C4", Offset = "0xC777C4", VA = "0xC777C4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D00C", Offset = "0x84D00C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002E3F")]
		[Address(RVA = "0xC77FCC", Offset = "0xC77FCC", VA = "0xC77FCC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D01C", Offset = "0x84D01C")]
		set
		{
		}
	}

	[Token(Token = "0x170004D6")]
	protected string EnvironmentKey
	{
		[Token(Token = "0x6002E40")]
		[Address(RVA = "0xC77FD4", Offset = "0xC77FD4", VA = "0xC77FD4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004D7")]
	protected string CollectURL
	{
		[Token(Token = "0x6002E41")]
		[Address(RVA = "0xC77FFC", Offset = "0xC77FFC", VA = "0xC77FFC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004D8")]
	protected string EngageURL
	{
		[Token(Token = "0x6002E42")]
		[Address(RVA = "0xC78024", Offset = "0xC78024", VA = "0xC78024")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004D9")]
	protected string Platform
	{
		[Token(Token = "0x6002E43")]
		[Address(RVA = "0xC7804C", Offset = "0xC7804C", VA = "0xC7804C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004DA")]
	protected string HashSecret
	{
		[Token(Token = "0x6002E44")]
		[Address(RVA = "0xC78074", Offset = "0xC78074", VA = "0xC78074")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004DB")]
	protected string ClientVersion
	{
		[Token(Token = "0x6002E45")]
		[Address(RVA = "0xC7809C", Offset = "0xC7809C", VA = "0xC7809C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004DC")]
	protected Settings Settings
	{
		[Token(Token = "0x6002E46")]
		[Address(RVA = "0xC780C4", Offset = "0xC780C4", VA = "0xC780C4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004DD")]
	protected string UserID
	{
		[Token(Token = "0x6002E47")]
		[Address(RVA = "0xC780EC", Offset = "0xC780EC", VA = "0xC780EC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004DE")]
	protected string SessionID
	{
		[Token(Token = "0x6002E48")]
		[Address(RVA = "0xC78108", Offset = "0xC78108", VA = "0xC78108")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170004DF")]
	internal abstract bool HasStarted
	{
		[Token(Token = "0x6002E49")]
		get;
	}

	[Token(Token = "0x170004E0")]
	internal abstract bool IsUploading
	{
		[Token(Token = "0x6002E4A")]
		get;
	}

	[Token(Token = "0x170004E1")]
	internal abstract string CrossGameUserID
	{
		[Token(Token = "0x6002E4B")]
		get;
		[Token(Token = "0x6002E4C")]
		set;
	}

	[Token(Token = "0x170004E2")]
	internal abstract string AndroidRegistrationID
	{
		[Token(Token = "0x6002E4D")]
		get;
		[Token(Token = "0x6002E4E")]
		set;
	}

	[Token(Token = "0x170004E3")]
	internal abstract string PushNotificationToken
	{
		[Token(Token = "0x6002E4F")]
		get;
		[Token(Token = "0x6002E50")]
		set;
	}

	[Token(Token = "0x6002E2C")]
	[Address(RVA = "0xC77F80", Offset = "0xC77F80", VA = "0xC77F80")]
	internal DDNABase(DDNA ddna)
	{
	}

	[Token(Token = "0x6002E2D")]
	internal abstract void OnApplicationPause(bool pauseStatus);

	[Token(Token = "0x6002E2E")]
	internal abstract void OnDestroy();

	[Token(Token = "0x6002E2F")]
	internal abstract void StartSDK(bool newPlayer);

	[Token(Token = "0x6002E30")]
	internal abstract void StopSDK();

	[Token(Token = "0x6002E31")]
	internal abstract EventAction RecordEvent<T>(T gameEvent) where T : GameEvent<T>;

	[Token(Token = "0x6002E32")]
	internal abstract EventAction RecordEvent(string eventName);

	[Token(Token = "0x6002E33")]
	internal abstract EventAction RecordEvent(string eventName, Dictionary<string, object> eventParams);

	[Token(Token = "0x6002E34")]
	internal abstract void RequestEngagement(Engagement engagement, Action<Dictionary<string, object>> callback);

	[Token(Token = "0x6002E35")]
	internal abstract void RequestEngagement(Engagement engagement, Action<Engagement> onCompleted, Action<Exception> onError);

	[Token(Token = "0x6002E36")]
	internal abstract void RecordPushNotification(Dictionary<string, object> payload);

	[Token(Token = "0x6002E37")]
	internal abstract void RequestSessionConfiguration();

	[Token(Token = "0x6002E38")]
	internal abstract void Upload();

	[Token(Token = "0x6002E39")]
	internal abstract void DownloadImageAssets();

	[Token(Token = "0x6002E3A")]
	internal abstract void ClearPersistentData();

	[Token(Token = "0x6002E3B")]
	internal abstract void ForgetMe();

	[Token(Token = "0x6002E51")]
	[Address(RVA = "0xC78130", Offset = "0xC78130", VA = "0xC78130")]
	protected Coroutine StartCoroutine(IEnumerator routine)
	{
		return null;
	}

	[Token(Token = "0x6002E52")]
	[Address(RVA = "0xC78164", Offset = "0xC78164", VA = "0xC78164")]
	protected void InvokeRepeating(string methodName, float time, float repeatRate)
	{
	}

	[Token(Token = "0x6002E53")]
	[Address(RVA = "0xC781B0", Offset = "0xC781B0", VA = "0xC781B0")]
	protected bool IsInvoking(string methodName)
	{
		return default;
	}

	[Token(Token = "0x6002E54")]
	[Address(RVA = "0xC781E4", Offset = "0xC781E4", VA = "0xC781E4")]
	protected void CancelInvoke()
	{
	}

	[Token(Token = "0x6002E55")]
	[Address(RVA = "0xC78210", Offset = "0xC78210", VA = "0xC78210")]
	protected void NewSession()
	{
	}

	[Token(Token = "0x6002E56")]
	[Address(RVA = "0xC77458", Offset = "0xC77458", VA = "0xC77458")]
	internal void UseCollectTimestamp(bool useCollect)
	{
	}

	[Token(Token = "0x6002E57")]
	[Address(RVA = "0xC77648", Offset = "0xC77648", VA = "0xC77648")]
	internal void SetTimestampFunc(Func<DateTime?> TimestampFunc)
	{
	}

	[Token(Token = "0x6002E58")]
	[Address(RVA = "0xC78238", Offset = "0xC78238", VA = "0xC78238")]
	protected static string GetCurrentTimestamp()
	{
		return null;
	}

	[Token(Token = "0x6002E59")]
	[Address(RVA = "0xC783E0", Offset = "0xC783E0", VA = "0xC783E0")]
	private static DateTime? DefaultTimestampFunc()
	{
		return null;
	}

	[Token(Token = "0x6002E5B")]
	[Address(RVA = "0xC784FC", Offset = "0xC784FC", VA = "0xC784FC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D02C", Offset = "0x84D02C")]
	private static DateTime? _003CUseCollectTimestamp_003Em__0()
	{
		return null;
	}
}
