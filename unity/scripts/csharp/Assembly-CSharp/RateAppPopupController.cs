using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20001D6")]
public class RateAppPopupController : MonoBehaviour
{
	[Token(Token = "0x20001D7")]
	public enum Rating
	{
		[Token(Token = "0x40009D7")]
		Blank,
		[Token(Token = "0x40009D8")]
		Yes,
		[Token(Token = "0x40009D9")]
		No,
		[Token(Token = "0x40009DA")]
		NoRating
	}

	[Token(Token = "0x40009BC")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxDataRateApp;

	[Token(Token = "0x40009BD")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxDataFeedback;

	[Token(Token = "0x40009BE")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Text _giveFeedbackDesc;

	[Token(Token = "0x40009BF")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Text _rateDesc;

	[Token(Token = "0x40009C0")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private Text _feedbackAmount;

	[Token(Token = "0x40009C1")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private Text _rateAmount;

	[Token(Token = "0x40009C2")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private GameObject _rewardGroupRate;

	[Token(Token = "0x40009C3")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private GameObject _rewardGroupFeedback;

	[Token(Token = "0x40009C4")]
	private const string _kRatingNegativeDesc = "Popup_Rating_Negative_desc";

	[Token(Token = "0x40009C5")]
	private const string _kRatingNegativeAltDesc = "Popup_Rating_Negative_Alt_desc";

	[Token(Token = "0x40009C6")]
	private const string _kRatingPositiveDesc = "Popup_Rating_Positive_desc";

	[Token(Token = "0x40009C7")]
	private const string _kRatingPositiveAltDesc = "Popup_Rating_Positive_Alt_desc";

	[Token(Token = "0x40009C8")]
	private const string _kRewardID = "Reward_App_Rated";

	[Token(Token = "0x40009C9")]
	private const string _kRateTitle = "Popup_Rating_Native_title";

	[Token(Token = "0x40009CA")]
	private const string _kRateMessage = "Popup_Rating_Native_text";

	[Token(Token = "0x40009CB")]
	private const string _kRateRate = "btn_rating_native_rate";

	[Token(Token = "0x40009CC")]
	private const string _kRateLater = "btn_rating_native_later";

	[Token(Token = "0x40009CD")]
	private const string _kRateDecline = "btn_rating_native_no";

	[Token(Token = "0x40009CE")]
	[FieldOffset(Offset = "0x88")]
	private RateAppPromptPanel _panel;

	[Token(Token = "0x40009CF")]
	[FieldOffset(Offset = "0x90")]
	private Rating _rating;

	[Token(Token = "0x40009D0")]
	[FieldOffset(Offset = "0x94")]
	private bool _hasSentRating;

	[Token(Token = "0x40009D1")]
	[FieldOffset(Offset = "0x98")]
	public GameObject RateAppInitial;

	[Token(Token = "0x40009D2")]
	[FieldOffset(Offset = "0xA0")]
	public GameObject RateAppPrompt;

	[Token(Token = "0x40009D3")]
	[FieldOffset(Offset = "0xA8")]
	public GameObject GiveFeedback;

	[Token(Token = "0x40009D4")]
	[FieldOffset(Offset = "0xB0")]
	public Action OnAppRated;

	[Token(Token = "0x40009D5")]
	[FieldOffset(Offset = "0xB8")]
	private RewardsData.RewardDefinition _reward;

	[Token(Token = "0x6000A3D")]
	[Address(RVA = "0x9A21D0", Offset = "0x9A21D0", VA = "0x9A21D0")]
	public RateAppPopupController()
	{
	}

	[Token(Token = "0x6000A3E")]
	[Address(RVA = "0x9A21E0", Offset = "0x9A21E0", VA = "0x9A21E0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000A3F")]
	[Address(RVA = "0x9A22E4", Offset = "0x9A22E4", VA = "0x9A22E4")]
	public void GoToRateApp()
	{
	}

	[Token(Token = "0x6000A40")]
	[Address(RVA = "0x9A266C", Offset = "0x9A266C", VA = "0x9A266C")]
	public void GoToFeedBack()
	{
	}

	[Token(Token = "0x6000A41")]
	[Address(RVA = "0x9A2530", Offset = "0x9A2530", VA = "0x9A2530")]
	private void GiveReward(Text amountLabel)
	{
	}

	[Token(Token = "0x6000A42")]
	[Address(RVA = "0x9A28B8", Offset = "0x9A28B8", VA = "0x9A28B8")]
	public void OpenHelpshiftFeedback()
	{
	}

	[Token(Token = "0x6000A43")]
	[Address(RVA = "0x9A2AAC", Offset = "0x9A2AAC", VA = "0x9A2AAC")]
	public void GoToNativeRateApp()
	{
	}

	[Token(Token = "0x6000A44")]
	[Address(RVA = "0x9A2D30", Offset = "0x9A2D30", VA = "0x9A2D30")]
	private void OnRated(NativeReview.Result result)
	{
	}

	[Token(Token = "0x6000A45")]
	[Address(RVA = "0x9A3048", Offset = "0x9A3048", VA = "0x9A3048")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000A46")]
	[Address(RVA = "0x9A31E4", Offset = "0x9A31E4", VA = "0x9A31E4")]
	private void ApplyReward()
	{
	}
}
