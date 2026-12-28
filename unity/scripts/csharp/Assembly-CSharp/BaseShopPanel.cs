using System;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000411")]
public class BaseShopPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x4001831")]
	private const string _kNoConnectionHeaderId = "Popup_Error_NoConnection_title";

	[Token(Token = "0x4001832")]
	private const string _kNoConnectionDescriptionId = "Popup_Error_NoConnection_desc";

	[Token(Token = "0x4001833")]
	private const string _kBtnOk = "btn_ok";

	[Token(Token = "0x4001834")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	protected ShopContent _content;

	[Token(Token = "0x4001835")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	protected GameObject _offlinePopup;

	[Token(Token = "0x4001836")]
	[FieldOffset(Offset = "0xD8")]
	public Action OnBackClicked;

	[Token(Token = "0x6001923")]
	[Address(RVA = "0x1911FB8", Offset = "0x1911FB8", VA = "0x1911FB8")]
	public BaseShopPanel()
	{
	}

	[Token(Token = "0x6001924")]
	[Address(RVA = "0x1911FD8", Offset = "0x1911FD8", VA = "0x1911FD8", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001925")]
	[Address(RVA = "0x1911FFC", Offset = "0x1911FFC", VA = "0x1911FFC")]
	public void ShowOfflinePopup()
	{
	}

	[Token(Token = "0x6001926")]
	[Address(RVA = "0x191209C", Offset = "0x191209C", VA = "0x191209C")]
	public void HideOfflinePopup()
	{
	}

	[Token(Token = "0x6001927")]
	[Address(RVA = "0x191213C", Offset = "0x191213C", VA = "0x191213C")]
	public void OnBackClick()
	{
	}

	[Token(Token = "0x6001928")]
	[Address(RVA = "0x191214C", Offset = "0x191214C", VA = "0x191214C", Slot = "21")]
	protected virtual void GoBack()
	{
	}

	[Token(Token = "0x6001929")]
	[Address(RVA = "0x1912214", Offset = "0x1912214", VA = "0x1912214", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600192A")]
	[Address(RVA = "0x1912238", Offset = "0x1912238", VA = "0x1912238")]
	public void Clear()
	{
	}

	[Token(Token = "0x600192B")]
	[Address(RVA = "0x19122D4", Offset = "0x19122D4", VA = "0x19122D4", Slot = "22")]
	public virtual void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x600192C")]
	[Address(RVA = "0x19122D8", Offset = "0x19122D8", VA = "0x19122D8")]
	public void Purchase(string itemId)
	{
	}

	[Token(Token = "0x600192D")]
	[Address(RVA = "0x1912520", Offset = "0x1912520", VA = "0x1912520")]
	public void PurchaseWithEllenPoints(string itemId)
	{
	}

	[Token(Token = "0x600192E")]
	[Address(RVA = "0x1912628", Offset = "0x1912628", VA = "0x1912628", Slot = "23")]
	protected virtual void OnPurchase(UnityIAPManager.PurchaseResult result)
	{
	}

	[Token(Token = "0x600192F")]
	[Address(RVA = "0x191262C", Offset = "0x191262C", VA = "0x191262C", Slot = "24")]
	protected virtual void OnPurchaseWithEllenPoints(UnityIAPManager.PurchaseResult result)
	{
	}

	[Token(Token = "0x6001930")]
	[Address(RVA = "0x19123E0", Offset = "0x19123E0", VA = "0x19123E0")]
	protected void CloseAndShowNoConnectionPopup()
	{
	}

	[Token(Token = "0x6001931")]
	[Address(RVA = "0x1912630", Offset = "0x1912630", VA = "0x1912630")]
	protected void CloseOnLostConnection(ConnectivityManager.ConnectivityStatus oldStatus, ConnectivityManager.ConnectivityStatus newStatus)
	{
	}
}
