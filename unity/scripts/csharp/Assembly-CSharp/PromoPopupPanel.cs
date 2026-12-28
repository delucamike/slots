using System;
using System.Collections.Generic;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x2000455")]
public class PromoPopupPanel : BaseShopPanel
{
	[Token(Token = "0x4001A15")]
	[FieldOffset(Offset = "0xE0")]
	public Button CloseButton;

	[Token(Token = "0x4001A16")]
	protected const string _kOverrideShopItem = "productID";

	[Token(Token = "0x4001A17")]
	protected const string _kDiscountedPrice = "discountedPrice";

	[Token(Token = "0x4001A18")]
	protected const string _kDiscountedLocalizedPrice = "discountedLocalizedPrice";

	[Token(Token = "0x4001A19")]
	protected const string _kDiscountedPercent = "discountedPercent";

	[Token(Token = "0x4001A1A")]
	[FieldOffset(Offset = "0xE8")]
	protected SpecialEvent.SpecialEventPopupDefinition _eventPopupDef;

	[Token(Token = "0x4001A1B")]
	[FieldOffset(Offset = "0xF0")]
	private SimpleRoutine _routine;

	[Token(Token = "0x4001A1C")]
	[FieldOffset(Offset = "0xF8")]
	private EventUIContent _eventContent;

	[Token(Token = "0x4001A1D")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C088", Offset = "0x83C088")]
	private static Converter<string, float> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x17000281")]
	protected virtual bool ShouldCloseOnPurchase
	{
		[Token(Token = "0x6001AFD")]
		[Address(RVA = "0x992270", Offset = "0x992270", VA = "0x992270", Slot = "25")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001AFC")]
	[Address(RVA = "0x992268", Offset = "0x992268", VA = "0x992268")]
	public PromoPopupPanel()
	{
	}

	[Token(Token = "0x6001AFE")]
	[Address(RVA = "0x992278", Offset = "0x992278", VA = "0x992278", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001AFF")]
	[Address(RVA = "0x9922DC", Offset = "0x9922DC", VA = "0x9922DC", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001B00")]
	[Address(RVA = "0x9923C0", Offset = "0x9923C0", VA = "0x9923C0", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001B01")]
	[Address(RVA = "0x99247C", Offset = "0x99247C", VA = "0x99247C", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x6001B02")]
	[Address(RVA = "0x992584", Offset = "0x992584", VA = "0x992584", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001B03")]
	[Address(RVA = "0x99261C", Offset = "0x99261C", VA = "0x99261C", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001B04")]
	[Address(RVA = "0x9923D8", Offset = "0x9923D8", VA = "0x9923D8")]
	public void Close()
	{
	}

	[Token(Token = "0x6001B05")]
	[Address(RVA = "0x9926B4", Offset = "0x9926B4", VA = "0x9926B4", Slot = "22")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
	}

	[Token(Token = "0x6001B06")]
	[Address(RVA = "0x993834", Offset = "0x993834", VA = "0x993834", Slot = "23")]
	protected override void OnPurchase(UnityIAPManager.PurchaseResult result)
	{
	}
}
