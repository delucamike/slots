using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200043E")]
public class LoyaltyLevelPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x200043F")]
	public class LoyaltyLevelUpDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x4001971")]
		[FieldOffset(Offset = "0x10")]
		public int Level;

		[Token(Token = "0x4001972")]
		[FieldOffset(Offset = "0x18")]
		public RewardsData.RewardDefinition Reward;

		[Token(Token = "0x6001A57")]
		[Address(RVA = "0x193965C", Offset = "0x193965C", VA = "0x193965C")]
		public LoyaltyLevelUpDefinition(int level, RewardsData.RewardDefinition reward)
		{
		}
	}

	[Token(Token = "0x400196A")]
	private const string _kTierDesc = "Popup_Loyalty_Tier_Unlock_desc";

	[Token(Token = "0x400196B")]
	[FieldOffset(Offset = "0xC8")]
	public GameObject BadgeTier;

	[Token(Token = "0x400196C")]
	[FieldOffset(Offset = "0xD0")]
	public Text Description;

	[Token(Token = "0x400196D")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private LoyaltySpritePerTierData _loyaltySpritePerTierData;

	[Token(Token = "0x400196E")]
	[FieldOffset(Offset = "0xE0")]
	private Image _badgeTierImage;

	[Token(Token = "0x400196F")]
	[FieldOffset(Offset = "0xE8")]
	private int _tier;

	[Token(Token = "0x4001970")]
	[FieldOffset(Offset = "0xF0")]
	private RewardsData.RewardDefinition _reward;

	[Token(Token = "0x6001A53")]
	[Address(RVA = "0x19391B4", Offset = "0x19391B4", VA = "0x19391B4")]
	public LoyaltyLevelPopupPanel()
	{
	}

	[Token(Token = "0x6001A54")]
	[Address(RVA = "0x19391BC", Offset = "0x19391BC", VA = "0x19391BC", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001A55")]
	[Address(RVA = "0x1939220", Offset = "0x1939220", VA = "0x1939220", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition def)
	{
	}

	[Token(Token = "0x6001A56")]
	[Address(RVA = "0x19395B0", Offset = "0x19395B0", VA = "0x19395B0", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}
}
