using System;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000487")]
public class PiggyBankController : MonoBehaviour
{
	[Token(Token = "0x4001BE6")]
	private const string _kSubscriptionPriceLoc = "btn_subscription";

	[Token(Token = "0x4001BE7")]
	private const string _kSubscriptionFreeLoc = "btn_buy";

	[Token(Token = "0x4001BE8")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private UIPanelController _panelController;

	[Token(Token = "0x4001BE9")]
	[FieldOffset(Offset = "0x20")]
	public GameObject SubscribePopup;

	[Token(Token = "0x4001BEA")]
	[FieldOffset(Offset = "0x28")]
	public Text CreditsInPiggy;

	[Token(Token = "0x4001BEB")]
	[FieldOffset(Offset = "0x30")]
	public Animator PopupAnimator;

	[Token(Token = "0x4001BEC")]
	[FieldOffset(Offset = "0x38")]
	public GameObject SubscriptionFeatures;

	[Token(Token = "0x4001BED")]
	[FieldOffset(Offset = "0x40")]
	public GameObject SubscriptionDetails;

	[Token(Token = "0x4001BEE")]
	[FieldOffset(Offset = "0x48")]
	public UnityEvent OnSubscriptionStart;

	[Token(Token = "0x4001BEF")]
	[FieldOffset(Offset = "0x50")]
	public UnityEvent OnTrialStart;

	[Token(Token = "0x4001BF0")]
	[FieldOffset(Offset = "0x58")]
	public UnityEvent OnTrialEnd;

	[Token(Token = "0x4001BF1")]
	[FieldOffset(Offset = "0x60")]
	public UnityEvent OnFirstEnter;

	[Token(Token = "0x4001BF2")]
	[FieldOffset(Offset = "0x68")]
	public UnityEvent OnSecondEnter;

	[NonSerialized]
	[Token(Token = "0x4001BF3")]
	[FieldOffset(Offset = "0x70")]
	public bool IsOpenByEvent;

	[Token(Token = "0x4001BF4")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private GameObject _activatedLabel;

	[Token(Token = "0x4001BF5")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private GameObject _freeButton;

	[Token(Token = "0x4001BF6")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private GameObject _payingButton;

	[Token(Token = "0x4001BF7")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private Button _restorePurchaseButton;

	[Token(Token = "0x4001BF8")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private LocalizeComponent _localizePrice;

	[Token(Token = "0x4001BF9")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private string _purchaseUnavailableLocKey;

	[Token(Token = "0x4001BFA")]
	private const string _kNoConnectionHeaderId = "Popup_Error_NoConnection_title";

	[Token(Token = "0x4001BFB")]
	private const string _kNoConnectionDescriptionId = "Popup_Error_NoConnection_desc";

	[Token(Token = "0x4001BFC")]
	private const string _kRetryButtonID = "btn_retry";

	[Token(Token = "0x4001BFD")]
	private const string _kCancelButtonID = "btn_cancel";

	[Token(Token = "0x4001BFE")]
	[FieldOffset(Offset = "0xA8")]
	private SubscriptionManager _subscriptionManager;

	[Token(Token = "0x4001BFF")]
	[FieldOffset(Offset = "0xB0")]
	private SerializedUserData _userData;

	[Token(Token = "0x4001C00")]
	[FieldOffset(Offset = "0xB8")]
	private bool _wasOffline;

	[Token(Token = "0x4001C01")]
	[FieldOffset(Offset = "0xB9")]
	private bool _isTrialAvailable;

	[Token(Token = "0x4001C02")]
	[FieldOffset(Offset = "0xBA")]
	private bool _isPaidSubscription;

	[Token(Token = "0x4001C03")]
	[FieldOffset(Offset = "0xBB")]
	private bool _isPurchaseAvailable;

	[Token(Token = "0x6001C87")]
	[Address(RVA = "0x1876828", Offset = "0x1876828", VA = "0x1876828")]
	public PiggyBankController()
	{
	}

	[Token(Token = "0x6001C88")]
	[Address(RVA = "0x1876880", Offset = "0x1876880", VA = "0x1876880")]
	private void Start()
	{
	}

	[Token(Token = "0x6001C89")]
	[Address(RVA = "0x18770A4", Offset = "0x18770A4", VA = "0x18770A4")]
	private void Update()
	{
	}

	[Token(Token = "0x6001C8A")]
	[Address(RVA = "0x18771A4", Offset = "0x18771A4", VA = "0x18771A4")]
	private void UpdatePrice(UnityIAPManager.ProductsLoadingResult products)
	{
	}

	[Token(Token = "0x6001C8B")]
	[Address(RVA = "0x1876E20", Offset = "0x1876E20", VA = "0x1876E20")]
	private void UpdatePrice()
	{
	}

	[Token(Token = "0x6001C8C")]
	[Address(RVA = "0x18771A8", Offset = "0x18771A8", VA = "0x18771A8")]
	public void ShowSubscriptionFeatures()
	{
	}

	[Token(Token = "0x6001C8D")]
	[Address(RVA = "0x18771F8", Offset = "0x18771F8", VA = "0x18771F8")]
	public void ShowSubscriptionDetails()
	{
	}

	[Token(Token = "0x6001C8E")]
	[Address(RVA = "0x1877248", Offset = "0x1877248", VA = "0x1877248")]
	public void CheckConnectivityThenSubscribe()
	{
	}

	[Token(Token = "0x6001C8F")]
	[Address(RVA = "0x1877758", Offset = "0x1877758", VA = "0x1877758")]
	private void Subscribe()
	{
	}

	[Token(Token = "0x6001C90")]
	[Address(RVA = "0x18777A4", Offset = "0x18777A4", VA = "0x18777A4")]
	private void OnSubscriptionDone()
	{
	}

	[Token(Token = "0x6001C91")]
	[Address(RVA = "0x18778B4", Offset = "0x18778B4", VA = "0x18778B4")]
	private void OnTrialStarted()
	{
	}

	[Token(Token = "0x6001C92")]
	[Address(RVA = "0x18778E0", Offset = "0x18778E0", VA = "0x18778E0")]
	private void OnTrialEnded()
	{
	}

	[Token(Token = "0x6001C93")]
	[Address(RVA = "0x187790C", Offset = "0x187790C", VA = "0x187790C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001C94")]
	[Address(RVA = "0x1876CA0", Offset = "0x1876CA0", VA = "0x1876CA0")]
	private void UpdateButton()
	{
	}
}
