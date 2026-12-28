using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001A0")]
public class ShopManager : ManagerSingleton<ShopManager>
{
	[Serializable]
	[Token(Token = "0x20001A1")]
	public struct ShopIcon
	{
		[Token(Token = "0x40007BD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public string Name;

		[Token(Token = "0x40007BE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x8210B8", Offset = "0x8210B8")]
		public SoftReference SpriteIconSoftRef;

		[NonSerialized]
		[Token(Token = "0x40007BF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public Sprite SpriteIcon;
	}

	[Serializable]
	[Token(Token = "0x20001A2")]
	public class ShopItemInfo
	{
		[Token(Token = "0x40007C0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public string ProductId;

		[Token(Token = "0x40007C1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public double Price;

		[Token(Token = "0x40007C2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public long BaseCredits;

		[Token(Token = "0x40007C3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public double BaseCreditsMultiplier;

		[Token(Token = "0x40007C4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public long LoyaltyPoints;

		[Token(Token = "0x40007C5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string IconName;

		[Token(Token = "0x40007C6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string Tag;

		[Token(Token = "0x40007C7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public Color TagColor;

		[Token(Token = "0x40007C8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public string LocalizedPrice;

		[Token(Token = "0x40007C9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		public string OriginalLocalizedPrice;

		[Token(Token = "0x40007CA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		public float PriceDiscount;

		[Token(Token = "0x40007CB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
		public bool IsSubscriberOnly;

		[Token(Token = "0x40007CC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x6D")]
		public bool ShouldShowMinutesInsteadOfCredits;

		[Token(Token = "0x40007CD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		public string LocalizedDescription;

		[Token(Token = "0x40007CE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		public string LocalizedEffectDuration;

		[Token(Token = "0x170000DB")]
		public long TotalCredits
		{
			[Token(Token = "0x60008B1")]
			[Address(RVA = "0x187C528", Offset = "0x187C528", VA = "0x187C528")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x60008B0")]
		[Address(RVA = "0x187C520", Offset = "0x187C520", VA = "0x187C520")]
		public ShopItemInfo()
		{
		}
	}

	[Token(Token = "0x40007B1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public ShopIcon[] Icons;

	[Token(Token = "0x40007B2")]
	public const string kPriceLocalizationKeyFacebook = "Label_USD_Price";

	[Token(Token = "0x40007B3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820F6C", Offset = "0x820F6C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820F6C", Offset = "0x820F6C")]
	private Action m_OnShopOpened;

	[Token(Token = "0x40007B4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820FA8", Offset = "0x820FA8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820FA8", Offset = "0x820FA8")]
	private Action m_OnCloseShop;

	[Token(Token = "0x40007B6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821020", Offset = "0x821020")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821020", Offset = "0x821020")]
	private Action<string> m_OnPurchaseStarted;

	[Token(Token = "0x40007B7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82105C", Offset = "0x82105C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82105C", Offset = "0x82105C")]
	private Action<bool> m_OnPurchaseProcessing;

	[Token(Token = "0x40007B8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private List<string> _claimedFreePacks;

	[Token(Token = "0x40007B9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private ShopPanel _shopPanel;

	[Token(Token = "0x40007BA")]
	private const long _kCreditsRoundingThreshold = 1000L;

	[Token(Token = "0x40007BB")]
	private const double _kBaseModifier = 1.1;

	[Token(Token = "0x40007BC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private string _currentProductId;

	[Token(Token = "0x170000D9")]
	public bool IsShopOpen
	{
		[Token(Token = "0x6000895")]
		[Address(RVA = "0x983A68", Offset = "0x983A68", VA = "0x983A68")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000DA")]
	[field: Token(Token = "0x40007B5")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820FE4", Offset = "0x820FE4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820FE4", Offset = "0x820FE4")]
	public bool IsPacksPopupOpen
	{
		[Token(Token = "0x6000896")]
		[Address(RVA = "0x983ADC", Offset = "0x983ADC", VA = "0x983ADC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821098", Offset = "0x821098")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000897")]
		[Address(RVA = "0x983AE4", Offset = "0x983AE4", VA = "0x983AE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8210A8", Offset = "0x8210A8")]
		set
		{
		}
	}

	[Token(Token = "0x1400005A")]
	public event Action OnShopOpened
	{
		[Token(Token = "0x6000891")]
		[Address(RVA = "0x9828C8", Offset = "0x9828C8", VA = "0x9828C8")]
		add
		{
		}
		[Token(Token = "0x6000892")]
		[Address(RVA = "0x982F50", Offset = "0x982F50", VA = "0x982F50")]
		remove
		{
		}
	}

	[Token(Token = "0x1400005B")]
	public event Action OnCloseShop
	{
		[Token(Token = "0x6000893")]
		[Address(RVA = "0x9829B0", Offset = "0x9829B0", VA = "0x9829B0")]
		add
		{
		}
		[Token(Token = "0x6000894")]
		[Address(RVA = "0x983038", Offset = "0x983038", VA = "0x983038")]
		remove
		{
		}
	}

	[Token(Token = "0x1400005C")]
	public event Action<string> OnPurchaseStarted
	{
		[Token(Token = "0x6000898")]
		[Address(RVA = "0x983AF0", Offset = "0x983AF0", VA = "0x983AF0")]
		add
		{
		}
		[Token(Token = "0x6000899")]
		[Address(RVA = "0x983BD8", Offset = "0x983BD8", VA = "0x983BD8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400005D")]
	public event Action<bool> OnPurchaseProcessing
	{
		[Token(Token = "0x600089A")]
		[Address(RVA = "0x983CC0", Offset = "0x983CC0", VA = "0x983CC0")]
		add
		{
		}
		[Token(Token = "0x600089B")]
		[Address(RVA = "0x983DA8", Offset = "0x983DA8", VA = "0x983DA8")]
		remove
		{
		}
	}

	[Token(Token = "0x6000890")]
	[Address(RVA = "0x9839D0", Offset = "0x9839D0", VA = "0x9839D0")]
	public ShopManager()
	{
	}

	[Token(Token = "0x600089C")]
	[Address(RVA = "0x983E90", Offset = "0x983E90", VA = "0x983E90", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x600089D")]
	[Address(RVA = "0x983F68", Offset = "0x983F68", VA = "0x983F68", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600089E")]
	[Address(RVA = "0x984080", Offset = "0x984080", VA = "0x984080")]
	public void ShowShop(string focusOnProduct = "")
	{
	}

	[Token(Token = "0x600089F")]
	[Address(RVA = "0x98432C", Offset = "0x98432C", VA = "0x98432C")]
	private void PurchaseProcessing(bool completed)
	{
	}

	[Token(Token = "0x60008A0")]
	[Address(RVA = "0x9843B8", Offset = "0x9843B8", VA = "0x9843B8")]
	private void OnShopDismissedByUser()
	{
	}

	[Token(Token = "0x60008A1")]
	[Address(RVA = "0x9846E4", Offset = "0x9846E4", VA = "0x9846E4")]
	private void OnShopForceClosed()
	{
	}

	[Token(Token = "0x60008A2")]
	[Address(RVA = "0x9843C0", Offset = "0x9843C0", VA = "0x9843C0")]
	public void CloseShop(bool closedByUser)
	{
	}

	[Token(Token = "0x60008A3")]
	[Address(RVA = "0x98480C", Offset = "0x98480C", VA = "0x98480C")]
	public IAPData.ProductInfo GetSubscriptionProduct()
	{
		return null;
	}

	[Token(Token = "0x60008A4")]
	[Address(RVA = "0x9848B0", Offset = "0x9848B0", VA = "0x9848B0")]
	public void BuySubcriptionProduct([Optional] Action<UnityIAPManager.PurchaseResult> callback)
	{
	}

	[Token(Token = "0x60008A5")]
	[Address(RVA = "0x984A70", Offset = "0x984A70", VA = "0x984A70")]
	public double GetCreditsMultiplier()
	{
		return default;
	}

	[Token(Token = "0x60008A6")]
	[Address(RVA = "0x984AD0", Offset = "0x984AD0", VA = "0x984AD0")]
	public long GetTotalCredits(long baseCreditsAmount)
	{
		return default;
	}

	[Token(Token = "0x60008A7")]
	[Address(RVA = "0x984C98", Offset = "0x984C98", VA = "0x984C98")]
	public long GetLoyaltyReward(string rewardId)
	{
		return default;
	}

	[Token(Token = "0x60008A8")]
	[Address(RVA = "0x9848F0", Offset = "0x9848F0", VA = "0x9848F0")]
	public void BuyProduct(string productId, [Optional] Action<UnityIAPManager.PurchaseResult> callback)
	{
	}

	[Token(Token = "0x60008A9")]
	[Address(RVA = "0x984DC8", Offset = "0x984DC8", VA = "0x984DC8")]
	public void BuyProductWithEllenPoints(string productId, [Optional] Action<UnityIAPManager.PurchaseResult> callback)
	{
	}

	[Token(Token = "0x60008AA")]
	[Address(RVA = "0x985110", Offset = "0x985110", VA = "0x985110")]
	public void EditorLoad()
	{
	}

	[Token(Token = "0x60008AB")]
	[Address(RVA = "0x981FA0", Offset = "0x981FA0", VA = "0x981FA0")]
	public bool IsFreePackClaimed(string packId)
	{
		return default;
	}

	[Token(Token = "0x60008AC")]
	[Address(RVA = "0x985114", Offset = "0x985114", VA = "0x985114")]
	public void ClaimFreePack(string packId)
	{
	}

	[Token(Token = "0x60008AD")]
	[Address(RVA = "0x9846EC", Offset = "0x9846EC", VA = "0x9846EC")]
	private void RemoveClaimedFreePacks()
	{
	}

	[Token(Token = "0x60008AE")]
	[Address(RVA = "0x985180", Offset = "0x985180", VA = "0x985180")]
	private void RemoveEventShowingFreePack(string id)
	{
	}

	[Token(Token = "0x60008AF")]
	[Address(RVA = "0x985358", Offset = "0x985358", VA = "0x985358")]
	public string FindEffectIdForPack(string id)
	{
		return null;
	}
}
