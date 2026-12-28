using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000401")]
public class LoyaltyBenefitsItem : MonoBehaviour
{
	[Token(Token = "0x40017BF")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private LoyaltyPanel _loyaltyPanel;

	[Token(Token = "0x40017C0")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _tierTitleLabel;

	[Token(Token = "0x40017C1")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private UILoyaltyTierController _tierControlller;

	[Token(Token = "0x40017C2")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _bonusPayoutModifierLabel;

	[Token(Token = "0x40017C3")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Text _giftCreditsLabel;

	[Token(Token = "0x40017C4")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _dailyPartyXPLabel;

	[Token(Token = "0x40017C5")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private GameObject _exclusiveSlotsToggleGO;

	[Token(Token = "0x40017C6")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private GameObject _earlyAccessToggleGO;

	[Token(Token = "0x40017C7")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private GameObject _dedicatedManagerToggleGO;

	[Token(Token = "0x40017C8")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private GameObject _highlightBackground;

	[Token(Token = "0x40017C9")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private GameObject _highlightArrow;

	[Token(Token = "0x40017CA")]
	[FieldOffset(Offset = "0x70")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x838E44", Offset = "0x838E44")]
	[ReadOnly]
	[SerializeField]
	private string _dailyPartyXPMinutesKey;

	[Token(Token = "0x40017CB")]
	[FieldOffset(Offset = "0x78")]
	[ReadOnly]
	[SerializeField]
	private string _dailyPartyXPHoursKey;

	[Token(Token = "0x40017CC")]
	[FieldOffset(Offset = "0x80")]
	[ReadOnly]
	[SerializeField]
	private string _giftCreditsKey;

	[Token(Token = "0x40017CD")]
	private const string _kEmptyEntry = "-";

	[Token(Token = "0x60018CA")]
	[Address(RVA = "0x1938060", Offset = "0x1938060", VA = "0x1938060")]
	public LoyaltyBenefitsItem()
	{
	}

	[Token(Token = "0x60018CB")]
	[Address(RVA = "0x19380D8", Offset = "0x19380D8", VA = "0x19380D8")]
	public void Setup(LoyaltyData.LoyaltyInfo data)
	{
	}

	[Token(Token = "0x60018CC")]
	[Address(RVA = "0x193841C", Offset = "0x193841C", VA = "0x193841C")]
	private void SetupReturnBonusData(int tier)
	{
	}

	[Token(Token = "0x60018CD")]
	[Address(RVA = "0x1938594", Offset = "0x1938594", VA = "0x1938594")]
	private void SetupPartyXPData(string dailyRewardID)
	{
	}
}
