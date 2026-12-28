using System;
using Bhvr;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x200018D")]
public class InterstitialAdsManager : ManagerSingleton<InterstitialAdsManager>, IDeltaDNAListener
{
	[Token(Token = "0x400073F")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82039C", Offset = "0x82039C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82039C", Offset = "0x82039C")]
	private Action<bool> m_OnAdAvailabilityChanged;

	[Token(Token = "0x4000740")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8203D8", Offset = "0x8203D8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8203D8", Offset = "0x8203D8")]
	private Action m_OnRewardGranted;

	[Token(Token = "0x4000741")]
	private const string _kDDNAParameters = "parameters";

	[Token(Token = "0x4000742")]
	[FieldOffset(Offset = "0x28")]
	private bool _isCooldownOver;

	[Token(Token = "0x4000743")]
	[FieldOffset(Offset = "0x29")]
	private bool _isInitialized;

	[Token(Token = "0x170000D0")]
	public bool IsAdAvailable
	{
		[Token(Token = "0x6000813")]
		[Address(RVA = "0x8FF524", Offset = "0x8FF524", VA = "0x8FF524")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x14000050")]
	public event Action<bool> OnAdAvailabilityChanged
	{
		[Token(Token = "0x600080F")]
		[Address(RVA = "0x8FF184", Offset = "0x8FF184", VA = "0x8FF184")]
		add
		{
		}
		[Token(Token = "0x6000810")]
		[Address(RVA = "0x8FF26C", Offset = "0x8FF26C", VA = "0x8FF26C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000051")]
	public event Action OnRewardGranted
	{
		[Token(Token = "0x6000811")]
		[Address(RVA = "0x8FF354", Offset = "0x8FF354", VA = "0x8FF354")]
		add
		{
		}
		[Token(Token = "0x6000812")]
		[Address(RVA = "0x8FF43C", Offset = "0x8FF43C", VA = "0x8FF43C")]
		remove
		{
		}
	}

	[Token(Token = "0x600080E")]
	[Address(RVA = "0x8FF114", Offset = "0x8FF114", VA = "0x8FF114")]
	public InterstitialAdsManager()
	{
	}

	[Token(Token = "0x6000814")]
	[Address(RVA = "0x8FF75C", Offset = "0x8FF75C", VA = "0x8FF75C", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000815")]
	[Address(RVA = "0x8FF990", Offset = "0x8FF990", VA = "0x8FF990", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000816")]
	[Address(RVA = "0x8FFB8C", Offset = "0x8FFB8C", VA = "0x8FFB8C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000817")]
	[Address(RVA = "0x8FF670", Offset = "0x8FF670", VA = "0x8FF670")]
	private void Initialize()
	{
	}

	[Token(Token = "0x6000818")]
	[Address(RVA = "0x8FFC98", Offset = "0x8FFC98", VA = "0x8FFC98")]
	private void RefreshAdStatus()
	{
	}

	[Token(Token = "0x6000819")]
	[Address(RVA = "0x8FFD24", Offset = "0x8FFD24", VA = "0x8FFD24")]
	public void ShowAd()
	{
	}

	[Token(Token = "0x600081A")]
	[Address(RVA = "0x8FFDE0", Offset = "0x8FFDE0", VA = "0x8FFDE0")]
	private void ResetCooldown()
	{
	}

	[Token(Token = "0x600081B")]
	[Address(RVA = "0x8FFED8", Offset = "0x8FFED8", VA = "0x8FFED8")]
	private void OnConnectivityChanged(ConnectivityManager.ConnectivityStatus oldStatus, ConnectivityManager.ConnectivityStatus newStatus)
	{
	}

	[Token(Token = "0x600081C")]
	[Address(RVA = "0x8FFEDC", Offset = "0x8FFEDC", VA = "0x8FFEDC")]
	private void OnLevelUpdate(int levelDiff)
	{
	}

	[Token(Token = "0x600081D")]
	[Address(RVA = "0x8FFF70", Offset = "0x8FFF70", VA = "0x8FFF70", Slot = "8")]
	public void OnEngagementRequestSucceeded(Engagement response)
	{
	}

	[Token(Token = "0x600081E")]
	[Address(RVA = "0x900150", Offset = "0x900150", VA = "0x900150", Slot = "9")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}
}
