using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x200045E")]
public class ShopPanel : BaseShopPanel
{
	[Token(Token = "0x2000D41")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CBD4", Offset = "0x83CBD4")]
	private sealed class _003CWaitAndFocus_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400423A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal ShopPanel _0024this;

		[Token(Token = "0x400423B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400423C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400423D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CA1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005667")]
			[Address(RVA = "0x187F0B0", Offset = "0x187F0B0", VA = "0x187F0B0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CA2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005668")]
			[Address(RVA = "0x187F0B8", Offset = "0x187F0B8", VA = "0x187F0B8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005665")]
		[Address(RVA = "0x187E9C8", Offset = "0x187E9C8", VA = "0x187E9C8")]
		[DebuggerHidden]
		public _003CWaitAndFocus_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005666")]
		[Address(RVA = "0x187EF88", Offset = "0x187EF88", VA = "0x187EF88", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005669")]
		[Address(RVA = "0x187F0C0", Offset = "0x187F0C0", VA = "0x187F0C0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600566A")]
		[Address(RVA = "0x187F0D4", Offset = "0x187F0D4", VA = "0x187F0D4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001A7D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	public Button CloseButton;

	[Token(Token = "0x4001A7E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CAF8", Offset = "0x83CAF8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83CAF8", Offset = "0x83CAF8")]
	private Action m_OnDestroyed;

	[Token(Token = "0x4001A7F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private PurchasePopupState _ellenPopupState;

	[Token(Token = "0x4001A80")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private GameObject _loadingContent;

	[Token(Token = "0x4001A81")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
	[SerializeField]
	private PurchasePopupState.State _currentState;

	[Token(Token = "0x4001A82")]
	private const string _kTimerMinutesLocalizationKey = "GenericTimer_Minutes";

	[Token(Token = "0x4001A83")]
	private const string _kPartyXPDescriptionLocalizationKey = "IAP_Effect_PartyXP_desc";

	[Token(Token = "0x4001A84")]
	private const string _kBigWinMultiplierDescriptionLocalizationKey = "IAP_Effect_BigWin2x_desc";

	[Token(Token = "0x4001A85")]
	private const string _kHotMetaFeatureDescriptionLocalizationKey = "IAP_Effect_HOTMeta_desc";

	[Token(Token = "0x4001A86")]
	private const string _kPartyXPEffectTargetName = "XP";

	[Token(Token = "0x4001A87")]
	private const string _kBigWinPEffectTargetName = "BigWin";

	[Token(Token = "0x4001A88")]
	private const string _kMetaFeaturesEffectTargetName = "MetaFeatures";

	[Token(Token = "0x4001A89")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	private IAPData _iapData;

	[Token(Token = "0x4001A8A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x110")]
	private EllenPointsPacksData _epData;

	[Token(Token = "0x4001A8B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x118")]
	private List<ShopItem> _shopItems;

	[Token(Token = "0x4001A8C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x120")]
	private string _focusProduct;

	[Token(Token = "0x4001A8D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CB64", Offset = "0x83CB64")]
	private static UnityAction _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4001A8E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CB74", Offset = "0x83CB74")]
	private static Func<EllenPointsPacksData.EllenPointsPackDefinition, int> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4001A8F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CB84", Offset = "0x83CB84")]
	private static Predicate<IAPData.ProductInfo> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x140000C1")]
	public event Action OnDestroyed
	{
		[Token(Token = "0x6001B4E")]
		[Address(RVA = "0x187C5C0", Offset = "0x187C5C0", VA = "0x187C5C0")]
		add
		{
		}
		[Token(Token = "0x6001B4F")]
		[Address(RVA = "0x187C6A8", Offset = "0x187C6A8", VA = "0x187C6A8")]
		remove
		{
		}
	}

	[Token(Token = "0x6001B4D")]
	[Address(RVA = "0x187C5B8", Offset = "0x187C5B8", VA = "0x187C5B8")]
	public ShopPanel()
	{
	}

	[Token(Token = "0x6001B50")]
	[Address(RVA = "0x187C790", Offset = "0x187C790", VA = "0x187C790", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001B51")]
	[Address(RVA = "0x187CCB4", Offset = "0x187CCB4", VA = "0x187CCB4")]
	protected void OnEnable()
	{
	}

	[Token(Token = "0x6001B52")]
	[Address(RVA = "0x187CD58", Offset = "0x187CD58", VA = "0x187CD58", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001B53")]
	[Address(RVA = "0x187CF04", Offset = "0x187CF04", VA = "0x187CF04", Slot = "6")]
	protected override KeyboardManager.Action GetBackKeyboardAction()
	{
		return null;
	}

	[Token(Token = "0x6001B54")]
	[Address(RVA = "0x187CFD8", Offset = "0x187CFD8", VA = "0x187CFD8")]
	private void LoadProductsAndShowShop()
	{
	}

	[Token(Token = "0x6001B55")]
	[Address(RVA = "0x187D100", Offset = "0x187D100", VA = "0x187D100", Slot = "18")]
	public override bool ShowEvenIfAssetNotPresent()
	{
		return default;
	}

	[Token(Token = "0x6001B56")]
	[Address(RVA = "0x187D108", Offset = "0x187D108", VA = "0x187D108", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x6001B57")]
	[Address(RVA = "0x187D9AC", Offset = "0x187D9AC", VA = "0x187D9AC")]
	private void RefreshShop(UnityIAPManager.ProductsLoadingResult load)
	{
	}

	[Token(Token = "0x6001B58")]
	[Address(RVA = "0x187CCB8", Offset = "0x187CCB8", VA = "0x187CCB8")]
	public void RefreshShop()
	{
	}

	[Token(Token = "0x6001B59")]
	[Address(RVA = "0x187CA74", Offset = "0x187CA74", VA = "0x187CA74")]
	public void ShowLoadingVisuals(bool shouldShow, [Optional][DefaultParameterValue(false)] bool modifyContent, [Optional] string productId)
	{
	}

	[Token(Token = "0x6001B5A")]
	[Address(RVA = "0x187D0BC", Offset = "0x187D0BC", VA = "0x187D0BC")]
	public void ShowEllensQuote(bool isOffline)
	{
	}

	[Token(Token = "0x6001B5B")]
	[Address(RVA = "0x187D9B0", Offset = "0x187D9B0", VA = "0x187D9B0")]
	public void PopulateShop()
	{
	}

	[Token(Token = "0x6001B5C")]
	[Address(RVA = "0x187E95C", Offset = "0x187E95C", VA = "0x187E95C")]
	[DebuggerHidden]
	private IEnumerator WaitAndFocus()
	{
		return null;
	}

	[Token(Token = "0x6001B5D")]
	[Address(RVA = "0x187E730", Offset = "0x187E730", VA = "0x187E730")]
	public ShopItem CreateShopItem(ShopManager.ShopItemInfo shopItemInfo, object productInfo)
	{
		return null;
	}

	[Token(Token = "0x6001B5E")]
	[Address(RVA = "0x187E9D0", Offset = "0x187E9D0", VA = "0x187E9D0", Slot = "23")]
	protected override void OnPurchase(UnityIAPManager.PurchaseResult result)
	{
	}

	[Token(Token = "0x6001B5F")]
	[Address(RVA = "0x187E9D4", Offset = "0x187E9D4", VA = "0x187E9D4")]
	private void OnClose()
	{
	}

	[Token(Token = "0x6001B60")]
	[Address(RVA = "0x187D660", Offset = "0x187D660", VA = "0x187D660")]
	public List<IAPData.ProductInfo> FilterProducts(List<IAPData.ProductInfo> products)
	{
		return null;
	}

	[Token(Token = "0x6001B61")]
	[Address(RVA = "0x187EA64", Offset = "0x187EA64", VA = "0x187EA64")]
	public void FocusOn(string productId)
	{
	}

	[Token(Token = "0x6001B62")]
	[Address(RVA = "0x187ED90", Offset = "0x187ED90", VA = "0x187ED90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CBA4", Offset = "0x83CBA4")]
	private static void _003CGetBackKeyboardAction_003Em__0()
	{
	}

	[Token(Token = "0x6001B63")]
	[Address(RVA = "0x187EE18", Offset = "0x187EE18", VA = "0x187EE18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CBB4", Offset = "0x83CBB4")]
	private static int _003CPopulateShop_003Em__1(EllenPointsPacksData.EllenPointsPackDefinition pack)
	{
		return default;
	}

	[Token(Token = "0x6001B64")]
	[Address(RVA = "0x187EE20", Offset = "0x187EE20", VA = "0x187EE20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CBC4", Offset = "0x83CBC4")]
	private static bool _003CFilterProducts_003Em__2(IAPData.ProductInfo x)
	{
		return default;
	}
}
