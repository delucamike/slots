using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200043A")]
public class LimitedQuantitySalePopupPanel : PromoPopupPanel
{
	[Token(Token = "0x400195E")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Text _soldOutSubtitle;

	[Token(Token = "0x400195F")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private GameObject _timeLeftContent;

	[Token(Token = "0x4001960")]
	private const int _kInactiveQuantity = 0;

	[Token(Token = "0x4001961")]
	[FieldOffset(Offset = "0x110")]
	private bool _shouldPreventClose;

	[Token(Token = "0x4001962")]
	[FieldOffset(Offset = "0x118")]
	private LimitedQuantityShopDisplayContent _limitedQuantityOfferPack;

	[Token(Token = "0x1700027A")]
	protected override bool ShouldCloseOnPurchase
	{
		[Token(Token = "0x6001A3C")]
		[Address(RVA = "0x911EAC", Offset = "0x911EAC", VA = "0x911EAC", Slot = "25")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001A3B")]
	[Address(RVA = "0x911EA4", Offset = "0x911EA4", VA = "0x911EA4")]
	public LimitedQuantitySalePopupPanel()
	{
	}

	[Token(Token = "0x6001A3D")]
	[Address(RVA = "0x911EB4", Offset = "0x911EB4", VA = "0x911EB4", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001A3E")]
	[Address(RVA = "0x911FA8", Offset = "0x911FA8", VA = "0x911FA8", Slot = "22")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
	}

	[Token(Token = "0x6001A3F")]
	[Address(RVA = "0x912338", Offset = "0x912338", VA = "0x912338", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001A40")]
	[Address(RVA = "0x912624", Offset = "0x912624", VA = "0x912624", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001A41")]
	[Address(RVA = "0x912A7C", Offset = "0x912A7C", VA = "0x912A7C")]
	public void OnClosePressed()
	{
	}

	[Token(Token = "0x6001A42")]
	[Address(RVA = "0x912A90", Offset = "0x912A90", VA = "0x912A90")]
	private void OnPurchaseResponseReceived(bool purchaseCancelled)
	{
	}

	[Token(Token = "0x6001A43")]
	[Address(RVA = "0x912AA8", Offset = "0x912AA8", VA = "0x912AA8")]
	private void OnPurchaseInitiated()
	{
	}

	[Token(Token = "0x6001A44")]
	[Address(RVA = "0x912364", Offset = "0x912364", VA = "0x912364")]
	private void OnQuantityReceived(bool success)
	{
	}
}
