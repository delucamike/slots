using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000440")]
public class LoyaltyPanel : BaseTemplatePanel
{
	[Token(Token = "0x4001973")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private RectTransform _benefitsContent;

	[Token(Token = "0x4001974")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _shopButton;

	[Token(Token = "0x4001975")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private int _scrollUnits;

	[Token(Token = "0x4001976")]
	[FieldOffset(Offset = "0xDC")]
	[SerializeField]
	private int _maxScroll;

	[Token(Token = "0x4001977")]
	[FieldOffset(Offset = "0xE0")]
	private int _currentScroll;

	[Token(Token = "0x4001978")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Button _scrollLeftButton;

	[Token(Token = "0x4001979")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Button _scrollRightButton;

	[Token(Token = "0x400197A")]
	[FieldOffset(Offset = "0xF8")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x83B480", Offset = "0x83B480")]
	[SerializeField]
	private LoyaltyBenefitsItem _referenceItem;

	[Token(Token = "0x400197B")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Text _currentTierText;

	[Token(Token = "0x400197C")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private UILoyaltyTierController _currentTierController;

	[Token(Token = "0x400197D")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private Text _nextTierText;

	[Token(Token = "0x400197E")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private UILoyaltyTierController _nextTierController;

	[Token(Token = "0x400197F")]
	[FieldOffset(Offset = "0x120")]
	private bool _hasInitializedBenefitItems;

	[Token(Token = "0x6001A58")]
	[Address(RVA = "0x1939698", Offset = "0x1939698", VA = "0x1939698")]
	public LoyaltyPanel()
	{
	}

	[Token(Token = "0x6001A59")]
	[Address(RVA = "0x19396A0", Offset = "0x19396A0", VA = "0x19396A0", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001A5A")]
	[Address(RVA = "0x193975C", Offset = "0x193975C", VA = "0x193975C", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001A5B")]
	[Address(RVA = "0x19399E4", Offset = "0x19399E4", VA = "0x19399E4")]
	private void SetupBenefitsItems()
	{
	}

	[Token(Token = "0x6001A5C")]
	[Address(RVA = "0x1939D18", Offset = "0x1939D18", VA = "0x1939D18")]
	public void ScrollLeft()
	{
	}

	[Token(Token = "0x6001A5D")]
	[Address(RVA = "0x1939BE8", Offset = "0x1939BE8", VA = "0x1939BE8")]
	public void ScrollRight()
	{
	}

	[Token(Token = "0x6001A5E")]
	[Address(RVA = "0x1939E44", Offset = "0x1939E44", VA = "0x1939E44")]
	private void RefreshScrollButtons()
	{
	}

	[Token(Token = "0x6001A5F")]
	[Address(RVA = "0x1939EAC", Offset = "0x1939EAC", VA = "0x1939EAC")]
	public void ShowShop()
	{
	}

	[Token(Token = "0x6001A60")]
	[Address(RVA = "0x19396B8", Offset = "0x19396B8", VA = "0x19396B8")]
	public void ClosePanel()
	{
	}
}
