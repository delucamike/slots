using System;
using System.Collections.Generic;
using DeltaDNA.Ads;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007F9")]
public class SmartAds : Singleton<SmartAds>
{
	[Token(Token = "0x400289D")]
	[FieldOffset(Offset = "0x18")]
	private ISmartAdsManager manager;

	[Token(Token = "0x400289E")]
	[FieldOffset(Offset = "0x20")]
	private ConcurrentQueue<Action> actions;

	[Token(Token = "0x400289F")]
	[FieldOffset(Offset = "0x28")]
	private EngageCache engageCache;

	[Token(Token = "0x40028A0")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C748", Offset = "0x84C748")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C748", Offset = "0x84C748")]
	private Action<string> m_OnRewardedAdOpenedWithDecisionPoint;

	[Token(Token = "0x40028A1")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C784", Offset = "0x84C784")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C784", Offset = "0x84C784")]
	private Action m_OnDidRegisterForInterstitialAds;

	[Token(Token = "0x40028A2")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C7C0", Offset = "0x84C7C0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C7C0", Offset = "0x84C7C0")]
	private Action<string> m_OnDidFailToRegisterForInterstitialAds;

	[Token(Token = "0x40028A3")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C7FC", Offset = "0x84C7FC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C7FC", Offset = "0x84C7FC")]
	private Action m_OnDidRegisterForRewardedAds;

	[Token(Token = "0x40028A4")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C838", Offset = "0x84C838")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C838", Offset = "0x84C838")]
	private Action<string> m_OnDidFailToRegisterForRewardedAds;

	[Token(Token = "0x40028A5")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C874", Offset = "0x84C874")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C874", Offset = "0x84C874")]
	private Action m_OnInterstitialAdOpened;

	[Token(Token = "0x40028A6")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C8B0", Offset = "0x84C8B0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C8B0", Offset = "0x84C8B0")]
	private Action<string> m_OnInterstitialAdFailedToOpen;

	[Token(Token = "0x40028A7")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C8EC", Offset = "0x84C8EC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C8EC", Offset = "0x84C8EC")]
	private Action m_OnInterstitialAdClosed;

	[Token(Token = "0x40028A8")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C928", Offset = "0x84C928")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C928", Offset = "0x84C928")]
	private Action m_OnRewardedAdLoaded;

	[Token(Token = "0x40028A9")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C964", Offset = "0x84C964")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C964", Offset = "0x84C964")]
	private Action m_OnRewardedAdOpened;

	[Token(Token = "0x40028AA")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C9A0", Offset = "0x84C9A0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C9A0", Offset = "0x84C9A0")]
	private Action<string> m_OnRewardedAdFailedToOpen;

	[Token(Token = "0x40028AB")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C9DC", Offset = "0x84C9DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C9DC", Offset = "0x84C9DC")]
	private Action<bool> m_OnRewardedAdClosed;

	[Token(Token = "0x140000FE")]
	internal event Action<string> OnRewardedAdOpenedWithDecisionPoint
	{
		[Token(Token = "0x6002DA3")]
		[Address(RVA = "0xC96CE0", Offset = "0xC96CE0", VA = "0xC96CE0")]
		add
		{
		}
		[Token(Token = "0x6002DA4")]
		[Address(RVA = "0xC96BF8", Offset = "0xC96BF8", VA = "0xC96BF8")]
		remove
		{
		}
	}

	[Token(Token = "0x140000FF")]
	public event Action OnDidRegisterForInterstitialAds
	{
		[Token(Token = "0x6002DA6")]
		[Address(RVA = "0xC99224", Offset = "0xC99224", VA = "0xC99224")]
		add
		{
		}
		[Token(Token = "0x6002DA7")]
		[Address(RVA = "0xC9930C", Offset = "0xC9930C", VA = "0xC9930C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000100")]
	public event Action<string> OnDidFailToRegisterForInterstitialAds
	{
		[Token(Token = "0x6002DA8")]
		[Address(RVA = "0xC993F4", Offset = "0xC993F4", VA = "0xC993F4")]
		add
		{
		}
		[Token(Token = "0x6002DA9")]
		[Address(RVA = "0xC994DC", Offset = "0xC994DC", VA = "0xC994DC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000101")]
	public event Action OnDidRegisterForRewardedAds
	{
		[Token(Token = "0x6002DAA")]
		[Address(RVA = "0xC995C4", Offset = "0xC995C4", VA = "0xC995C4")]
		add
		{
		}
		[Token(Token = "0x6002DAB")]
		[Address(RVA = "0xC996AC", Offset = "0xC996AC", VA = "0xC996AC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000102")]
	public event Action<string> OnDidFailToRegisterForRewardedAds
	{
		[Token(Token = "0x6002DAC")]
		[Address(RVA = "0xC99794", Offset = "0xC99794", VA = "0xC99794")]
		add
		{
		}
		[Token(Token = "0x6002DAD")]
		[Address(RVA = "0xC9987C", Offset = "0xC9987C", VA = "0xC9987C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000103")]
	public event Action OnInterstitialAdOpened
	{
		[Token(Token = "0x6002DAE")]
		[Address(RVA = "0xC91E40", Offset = "0xC91E40", VA = "0xC91E40")]
		add
		{
		}
		[Token(Token = "0x6002DAF")]
		[Address(RVA = "0xC91D58", Offset = "0xC91D58", VA = "0xC91D58")]
		remove
		{
		}
	}

	[Token(Token = "0x14000104")]
	public event Action<string> OnInterstitialAdFailedToOpen
	{
		[Token(Token = "0x6002DB0")]
		[Address(RVA = "0xC92010", Offset = "0xC92010", VA = "0xC92010")]
		add
		{
		}
		[Token(Token = "0x6002DB1")]
		[Address(RVA = "0xC91F28", Offset = "0xC91F28", VA = "0xC91F28")]
		remove
		{
		}
	}

	[Token(Token = "0x14000105")]
	public event Action OnInterstitialAdClosed
	{
		[Token(Token = "0x6002DB2")]
		[Address(RVA = "0xC921E0", Offset = "0xC921E0", VA = "0xC921E0")]
		add
		{
		}
		[Token(Token = "0x6002DB3")]
		[Address(RVA = "0xC920F8", Offset = "0xC920F8", VA = "0xC920F8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000106")]
	public event Action OnRewardedAdLoaded
	{
		[Token(Token = "0x6002DB4")]
		[Address(RVA = "0xC96B10", Offset = "0xC96B10", VA = "0xC96B10")]
		add
		{
		}
		[Token(Token = "0x6002DB5")]
		[Address(RVA = "0xC96A28", Offset = "0xC96A28", VA = "0xC96A28")]
		remove
		{
		}
	}

	[Token(Token = "0x14000107")]
	public event Action OnRewardedAdOpened
	{
		[Token(Token = "0x6002DB6")]
		[Address(RVA = "0xC97EB0", Offset = "0xC97EB0", VA = "0xC97EB0")]
		add
		{
		}
		[Token(Token = "0x6002DB7")]
		[Address(RVA = "0xC97DC8", Offset = "0xC97DC8", VA = "0xC97DC8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000108")]
	public event Action<string> OnRewardedAdFailedToOpen
	{
		[Token(Token = "0x6002DB8")]
		[Address(RVA = "0xC98080", Offset = "0xC98080", VA = "0xC98080")]
		add
		{
		}
		[Token(Token = "0x6002DB9")]
		[Address(RVA = "0xC97F98", Offset = "0xC97F98", VA = "0xC97F98")]
		remove
		{
		}
	}

	[Token(Token = "0x14000109")]
	public event Action<bool> OnRewardedAdClosed
	{
		[Token(Token = "0x6002DBA")]
		[Address(RVA = "0xC98250", Offset = "0xC98250", VA = "0xC98250")]
		add
		{
		}
		[Token(Token = "0x6002DBB")]
		[Address(RVA = "0xC98168", Offset = "0xC98168", VA = "0xC98168")]
		remove
		{
		}
	}

	[Token(Token = "0x6002DA2")]
	[Address(RVA = "0xC99184", Offset = "0xC99184", VA = "0xC99184")]
	internal SmartAds()
	{
	}

	[Token(Token = "0x6002DA5")]
	[Address(RVA = "0xC9921C", Offset = "0xC9921C", VA = "0xC9921C")]
	internal SmartAds Config(EngageCache engageCache)
	{
		return null;
	}

	[Token(Token = "0x6002DBC")]
	[Address(RVA = "0xC9171C", Offset = "0xC9171C", VA = "0xC9171C")]
	internal bool IsInterstitialAdAllowed(Engagement engagement, bool checkTime)
	{
		return default;
	}

	[Token(Token = "0x6002DBD")]
	[Address(RVA = "0xC9777C", Offset = "0xC9777C", VA = "0xC9777C")]
	internal bool IsRewardedAdAllowed(Engagement engagement, bool checkTime)
	{
		return default;
	}

	[Token(Token = "0x6002DBE")]
	[Address(RVA = "0xC98678", Offset = "0xC98678", VA = "0xC98678")]
	internal long TimeUntilRewardedAdAllowed(Engagement engagement)
	{
		return default;
	}

	[Token(Token = "0x6002DBF")]
	[Address(RVA = "0xC919BC", Offset = "0xC919BC", VA = "0xC919BC")]
	internal bool HasLoadedInterstitialAd()
	{
		return default;
	}

	[Token(Token = "0x6002DC0")]
	[Address(RVA = "0xC97A1C", Offset = "0xC97A1C", VA = "0xC97A1C")]
	internal bool HasLoadedRewardedAd()
	{
		return default;
	}

	[Token(Token = "0x6002DC1")]
	[Address(RVA = "0xC922C8", Offset = "0xC922C8", VA = "0xC922C8")]
	internal void ShowInterstitialAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002DC2")]
	[Address(RVA = "0xC98338", Offset = "0xC98338", VA = "0xC98338")]
	internal void ShowRewardedAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002DC3")]
	[Address(RVA = "0xC82CF4", Offset = "0xC82CF4", VA = "0xC82CF4")]
	internal DateTime? GetLastShown(string decisionPoint)
	{
		return null;
	}

	[Token(Token = "0x6002DC4")]
	[Address(RVA = "0xC82B4C", Offset = "0xC82B4C", VA = "0xC82B4C")]
	internal long GetSessionCount(string decisionPoint)
	{
		return default;
	}

	[Token(Token = "0x6002DC5")]
	[Address(RVA = "0xC82C20", Offset = "0xC82C20", VA = "0xC82C20")]
	internal long GetDailyCount(string decisionPoint)
	{
		return default;
	}

	[Token(Token = "0x6002DC6")]
	[Address(RVA = "0xC99964", Offset = "0xC99964", VA = "0xC99964")]
	internal void DidRegisterForInterstitialAds()
	{
	}

	[Token(Token = "0x6002DC7")]
	[Address(RVA = "0xC999FC", Offset = "0xC999FC", VA = "0xC999FC")]
	internal void DidFailToRegisterForInterstitialAds(string reason)
	{
	}

	[Token(Token = "0x6002DC8")]
	[Address(RVA = "0xC99AD4", Offset = "0xC99AD4", VA = "0xC99AD4")]
	internal void DidOpenInterstitialAd()
	{
	}

	[Token(Token = "0x6002DC9")]
	[Address(RVA = "0xC99B6C", Offset = "0xC99B6C", VA = "0xC99B6C")]
	internal void DidFailToOpenInterstitialAd(string reason)
	{
	}

	[Token(Token = "0x6002DCA")]
	[Address(RVA = "0xC99C44", Offset = "0xC99C44", VA = "0xC99C44")]
	internal void DidCloseInterstitialAd()
	{
	}

	[Token(Token = "0x6002DCB")]
	[Address(RVA = "0xC99CDC", Offset = "0xC99CDC", VA = "0xC99CDC")]
	internal void DidRegisterForRewardedAds()
	{
	}

	[Token(Token = "0x6002DCC")]
	[Address(RVA = "0xC99D74", Offset = "0xC99D74", VA = "0xC99D74")]
	internal void DidFailToRegisterForRewardedAds(string reason)
	{
	}

	[Token(Token = "0x6002DCD")]
	[Address(RVA = "0xC99E4C", Offset = "0xC99E4C", VA = "0xC99E4C")]
	internal void DidLoadRewardedAd()
	{
	}

	[Token(Token = "0x6002DCE")]
	[Address(RVA = "0xC99EE4", Offset = "0xC99EE4", VA = "0xC99EE4")]
	internal void DidOpenRewardedAd(string decisionPoint)
	{
	}

	[Token(Token = "0x6002DCF")]
	[Address(RVA = "0xC99FBC", Offset = "0xC99FBC", VA = "0xC99FBC")]
	internal void DidFailToOpenRewardedAd(string reason)
	{
	}

	[Token(Token = "0x6002DD0")]
	[Address(RVA = "0xC9A094", Offset = "0xC9A094", VA = "0xC9A094")]
	internal void DidCloseRewardedAd(string rewardJSON)
	{
	}

	[Token(Token = "0x6002DD1")]
	[Address(RVA = "0xC9A16C", Offset = "0xC9A16C", VA = "0xC9A16C")]
	internal void RecordEvent(string message)
	{
	}

	[Token(Token = "0x6002DD2")]
	[Address(RVA = "0xC9A230", Offset = "0xC9A230", VA = "0xC9A230")]
	private void Update()
	{
	}

	[Token(Token = "0x6002DD3")]
	[Address(RVA = "0xC9A2D8", Offset = "0xC9A2D8", VA = "0xC9A2D8")]
	private void OnApplicationPause(bool pauseStatus)
	{
	}

	[Token(Token = "0x6002DD4")]
	[Address(RVA = "0xC9A3EC", Offset = "0xC9A3EC", VA = "0xC9A3EC", Slot = "4")]
	public override void OnDestroy()
	{
	}

	[Token(Token = "0x6002DD5")]
	[Address(RVA = "0xC9A4B0", Offset = "0xC9A4B0", VA = "0xC9A4B0")]
	private void CreateManager()
	{
	}

	[Token(Token = "0x6002DD6")]
	[Address(RVA = "0xC9A73C", Offset = "0xC9A73C", VA = "0xC9A73C")]
	internal void RegisterForAdsInternal(Dictionary<string, object> config)
	{
	}

	[Token(Token = "0x6002DD7")]
	[Address(RVA = "0xC9A8DC", Offset = "0xC9A8DC", VA = "0xC9A8DC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CA18", Offset = "0x84CA18")]
	private void _003CDidRegisterForInterstitialAds_003Em__0()
	{
	}

	[Token(Token = "0x6002DD8")]
	[Address(RVA = "0xC9A964", Offset = "0xC9A964", VA = "0xC9A964")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CA28", Offset = "0x84CA28")]
	private void _003CDidOpenInterstitialAd_003Em__1()
	{
	}

	[Token(Token = "0x6002DD9")]
	[Address(RVA = "0xC9A9EC", Offset = "0xC9A9EC", VA = "0xC9A9EC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CA38", Offset = "0x84CA38")]
	private void _003CDidCloseInterstitialAd_003Em__2()
	{
	}

	[Token(Token = "0x6002DDA")]
	[Address(RVA = "0xC9AA74", Offset = "0xC9AA74", VA = "0xC9AA74")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CA48", Offset = "0x84CA48")]
	private void _003CDidRegisterForRewardedAds_003Em__3()
	{
	}

	[Token(Token = "0x6002DDB")]
	[Address(RVA = "0xC9AAFC", Offset = "0xC9AAFC", VA = "0xC9AAFC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84CA58", Offset = "0x84CA58")]
	private void _003CDidLoadRewardedAd_003Em__4()
	{
	}
}
