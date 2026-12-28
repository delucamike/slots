using System.Collections.Generic;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000468")]
public class SpecialOfferLoyaltySlotUnlockSalePanel : PromoPopupPanel
{
	[Token(Token = "0x4001AC8")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private SpriteLoader _slotIconLoader;

	[Token(Token = "0x4001AC9")]
	[FieldOffset(Offset = "0x108")]
	private SoftReference _iconReference;

	[Token(Token = "0x6001BAD")]
	[Address(RVA = "0xA921D0", Offset = "0xA921D0", VA = "0xA921D0")]
	public SpecialOfferLoyaltySlotUnlockSalePanel()
	{
	}

	[Token(Token = "0x6001BAE")]
	[Address(RVA = "0xA921D8", Offset = "0xA921D8", VA = "0xA921D8", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001BAF")]
	[Address(RVA = "0xA922D4", Offset = "0xA922D4", VA = "0xA922D4", Slot = "22")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
	}

	[Token(Token = "0x6001BB0")]
	[Address(RVA = "0xA924E4", Offset = "0xA924E4", VA = "0xA924E4", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}
}
