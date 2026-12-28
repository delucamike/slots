using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200066F")]
public class MirrorsManager : UnityService<MirrorsManager>
{
	[Token(Token = "0x2000670")]
	public delegate void OnLoginInvalidatedHandler();

	[Token(Token = "0x40024D7")]
	[FieldOffset(Offset = "0x14")]
	public int MaxConcurrentRequests;

	[Token(Token = "0x40024D8")]
	[FieldOffset(Offset = "0x18")]
	private List<IRequest> _inProgressRequests;

	[Token(Token = "0x40024D9")]
	[FieldOffset(Offset = "0x20")]
	private List<IRequest> _pingConditionRequests;

	[Token(Token = "0x40024DA")]
	[FieldOffset(Offset = "0x28")]
	private List<IRequest> _notReadyRequests;

	[Token(Token = "0x40024DB")]
	[FieldOffset(Offset = "0x30")]
	private List<IRequest> _retryRequests;

	[Token(Token = "0x40024DC")]
	[FieldOffset(Offset = "0x38")]
	private IRequest _currentRetryRequest;

	[Token(Token = "0x40024DD")]
	[FieldOffset(Offset = "0x40")]
	private bool _blocking;

	[Token(Token = "0x40024DE")]
	[FieldOffset(Offset = "0x44")]
	private float _backOffStartTime;

	[Token(Token = "0x40024DF")]
	[FieldOffset(Offset = "0x48")]
	private float _backOffCurrentWait;

	[Token(Token = "0x40024E0")]
	[FieldOffset(Offset = "0x4C")]
	private bool _isServiceStatusChecked;

	[Token(Token = "0x40024E1")]
	[FieldOffset(Offset = "0x4D")]
	private bool _killSwitch;

	[Token(Token = "0x40024E2")]
	[FieldOffset(Offset = "0x4E")]
	private bool _killNoLogin;

	[Token(Token = "0x40024E3")]
	[FieldOffset(Offset = "0x50")]
	private float _lastServiceStatusCheckRequest;

	[Token(Token = "0x40024E4")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x846034", Offset = "0x846034")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x846034", Offset = "0x846034")]
	private OnLoginInvalidatedHandler m_OnLoginInvalidated;

	[Token(Token = "0x40024E5")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x846070", Offset = "0x846070")]
	private static OnLoginInvalidatedHandler _003C_003Ef__am_0024cache0;

	[Token(Token = "0x17000353")]
	public bool KillSwitch
	{
		[Token(Token = "0x600250B")]
		[Address(RVA = "0xAA2F30", Offset = "0xAA2F30", VA = "0xAA2F30")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000EF")]
	public event OnLoginInvalidatedHandler OnLoginInvalidated
	{
		[Token(Token = "0x600250C")]
		[Address(RVA = "0xAA2F38", Offset = "0xAA2F38", VA = "0xAA2F38")]
		add
		{
		}
		[Token(Token = "0x600250D")]
		[Address(RVA = "0xAA3020", Offset = "0xAA3020", VA = "0xAA3020")]
		remove
		{
		}
	}

	[Token(Token = "0x600250A")]
	[Address(RVA = "0xAA2D84", Offset = "0xAA2D84", VA = "0xAA2D84")]
	public MirrorsManager()
	{
	}

	[Token(Token = "0x600250E")]
	[Address(RVA = "0xAA3108", Offset = "0xAA3108", VA = "0xAA3108", Slot = "14")]
	public override void Teardown()
	{
	}

	[Token(Token = "0x600250F")]
	[Address(RVA = "0xAA31E4", Offset = "0xAA31E4", VA = "0xAA31E4", Slot = "11")]
	public override void Update()
	{
	}

	[Token(Token = "0x6002510")]
	[Address(RVA = "0xAA09A0", Offset = "0xAA09A0", VA = "0xAA09A0")]
	public void Commit(IRequest request)
	{
	}

	[Token(Token = "0x6002511")]
	[Address(RVA = "0xAA4348", Offset = "0xAA4348", VA = "0xAA4348")]
	public void KillAppOnConnectivityDown()
	{
	}

	[Token(Token = "0x6002512")]
	[Address(RVA = "0xAA3CF4", Offset = "0xAA3CF4", VA = "0xAA3CF4")]
	private void ConditionalCommit(IRequest request)
	{
	}

	[Token(Token = "0x6002513")]
	[Address(RVA = "0xAA4354", Offset = "0xAA4354", VA = "0xAA4354")]
	public void DelayLogin()
	{
	}

	[Token(Token = "0x6002514")]
	[Address(RVA = "0xAA3A98", Offset = "0xAA3A98", VA = "0xAA3A98")]
	private void CommitNow(IRequest request)
	{
	}

	[Token(Token = "0x6002515")]
	[Address(RVA = "0xAA4528", Offset = "0xAA4528", VA = "0xAA4528")]
	private void SendRequest(IRequest request, float timeoutDelay)
	{
	}

	[Token(Token = "0x6002516")]
	[Address(RVA = "0xAA47E8", Offset = "0xAA47E8", VA = "0xAA47E8")]
	private void OnErrorCode(IRequest request)
	{
	}

	[Token(Token = "0x6002517")]
	[Address(RVA = "0xAA4900", Offset = "0xAA4900", VA = "0xAA4900")]
	private void OnDismissed(IRequest request, Flags postprocess)
	{
	}

	[Token(Token = "0x6002518")]
	[Address(RVA = "0xAA35DC", Offset = "0xAA35DC", VA = "0xAA35DC")]
	private IRequest PeekNextRequest(List<IRequest> requestList)
	{
		return null;
	}

	[Token(Token = "0x6002519")]
	[Address(RVA = "0xAA366C", Offset = "0xAA366C", VA = "0xAA366C")]
	private IRequest GetNextRequest(List<IRequest> requestList)
	{
		return null;
	}

	[Token(Token = "0x600251A")]
	[Address(RVA = "0xAA373C", Offset = "0xAA373C", VA = "0xAA373C")]
	private IRequest GetNextReadyRequest()
	{
		return null;
	}

	[Token(Token = "0x600251B")]
	[Address(RVA = "0xAA52CC", Offset = "0xAA52CC", VA = "0xAA52CC")]
	private bool IsRequestInProgress(Type requestType)
	{
		return default;
	}

	[Token(Token = "0x600251C")]
	[Address(RVA = "0xAA53A0", Offset = "0xAA53A0", VA = "0xAA53A0")]
	public void RemoveQueuedRequest(Type requestType)
	{
	}

	[Token(Token = "0x600251D")]
	[Address(RVA = "0xAA5400", Offset = "0xAA5400", VA = "0xAA5400")]
	private void RemoveRequestByType(Type requestType, List<IRequest> requestList, string listName)
	{
	}

	[Token(Token = "0x600251E")]
	[Address(RVA = "0xAA5580", Offset = "0xAA5580", VA = "0xAA5580", Slot = "13")]
	public override void OnApplicationUnpause()
	{
	}

	[Token(Token = "0x600251F")]
	[Address(RVA = "0xAA434C", Offset = "0xAA434C", VA = "0xAA434C")]
	private bool CanUsePlatformLogin()
	{
		return default;
	}

	[Token(Token = "0x6002520")]
	[Address(RVA = "0xAA568C", Offset = "0xAA568C", VA = "0xAA568C")]
	public static float GetOSVersion()
	{
		return default;
	}

	[Token(Token = "0x6002521")]
	[Address(RVA = "0xAA3930", Offset = "0xAA3930", VA = "0xAA3930")]
	private void RequestServiceStatus()
	{
	}

	[Token(Token = "0x6002522")]
	[Address(RVA = "0xAA5694", Offset = "0xAA5694", VA = "0xAA5694")]
	private void OnServiceStatusCompleted(RequestResult result, ServiceStatusRequest request)
	{
	}

	[Token(Token = "0x6002523")]
	[Address(RVA = "0xAA5588", Offset = "0xAA5588", VA = "0xAA5588")]
	public void CheckServiceStatusOnNextRequest(bool force = true)
	{
	}

	[Token(Token = "0x6002524")]
	[Address(RVA = "0xAA56A0", Offset = "0xAA56A0", VA = "0xAA56A0")]
	public void Ping()
	{
	}

	[Token(Token = "0x6002525")]
	[Address(RVA = "0xAA2370", Offset = "0xAA2370", VA = "0xAA2370")]
	public void LoginKillSwitchDisable(bool sucess = true)
	{
	}

	[Token(Token = "0x6002526")]
	[Address(RVA = "0xAA5784", Offset = "0xAA5784", VA = "0xAA5784")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x846080", Offset = "0x846080")]
	private static void _003COnLoginInvalidated_003Em__0()
	{
	}
}
