using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000478")]
public class TournamentWinPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000479")]
	public class TournamentRewardPopupDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x4001B73")]
		[FieldOffset(Offset = "0x10")]
		public int PlayerPosition;

		[Token(Token = "0x4001B74")]
		[FieldOffset(Offset = "0x18")]
		public long TotalRewardsGranted;

		[Token(Token = "0x4001B75")]
		[FieldOffset(Offset = "0x20")]
		public long TotalEllenPointsGranted;

		[Token(Token = "0x4001B76")]
		[FieldOffset(Offset = "0x28")]
		public RewardsData.RewardDefinition RewardDefintion;

		[Token(Token = "0x6001C3F")]
		[Address(RVA = "0x8D0E3C", Offset = "0x8D0E3C", VA = "0x8D0E3C")]
		public TournamentRewardPopupDefinition(int position, long rewards, long ellenPointsReward, RewardsData.RewardDefinition rewardDef)
		{
		}
	}

	[Token(Token = "0x4001B64")]
	[FieldOffset(Offset = "0xC8")]
	public Button CollectButton;

	[Token(Token = "0x4001B65")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Image _cupImage;

	[Token(Token = "0x4001B66")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Sprite _firstPlaceCupImage;

	[Token(Token = "0x4001B67")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Sprite _secondPlaceCupImage;

	[Token(Token = "0x4001B68")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Sprite _thirdPlaceCupImage;

	[Token(Token = "0x4001B69")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Sprite _medalImage;

	[Token(Token = "0x4001B6A")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private TextMeshProUGUI _rewardCreditsAmount;

	[Token(Token = "0x4001B6B")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private TextMeshProUGUI _rewardEllenPointsAmount;

	[Token(Token = "0x4001B6C")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private Text _winDescriptionText;

	[Token(Token = "0x4001B6D")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxData;

	[Token(Token = "0x4001B6E")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private CreditsUpdateVfxData _ellenPointsVfxData;

	[Token(Token = "0x4001B6F")]
	[FieldOffset(Offset = "0x150")]
	private ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x4001B70")]
	private const string _kDescriptionTextLocalizationKey = "Tournament_EndCongratsPosition_desc";

	[Token(Token = "0x4001B71")]
	[FieldOffset(Offset = "0x158")]
	private KeyboardMapping _keyboardMapping;

	[Token(Token = "0x4001B72")]
	[FieldOffset(Offset = "0x160")]
	private KeyboardManager.Action _collectAction;

	[Token(Token = "0x6001C35")]
	[Address(RVA = "0x8D0230", Offset = "0x8D0230", VA = "0x8D0230")]
	public TournamentWinPopupPanel()
	{
	}

	[Token(Token = "0x6001C36")]
	[Address(RVA = "0x8D0238", Offset = "0x8D0238", VA = "0x8D0238", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001C37")]
	[Address(RVA = "0x8D02A0", Offset = "0x8D02A0", VA = "0x8D02A0", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001C38")]
	[Address(RVA = "0x8D034C", Offset = "0x8D034C", VA = "0x8D034C", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDefObj)
	{
	}

	[Token(Token = "0x6001C39")]
	[Address(RVA = "0x8D0AFC", Offset = "0x8D0AFC", VA = "0x8D0AFC", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001C3A")]
	[Address(RVA = "0x8D0B90", Offset = "0x8D0B90", VA = "0x8D0B90", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001C3B")]
	[Address(RVA = "0x8D05A0", Offset = "0x8D05A0", VA = "0x8D05A0")]
	public void SetCupImageWithPosition(int playerPosition)
	{
	}

	[Token(Token = "0x6001C3C")]
	[Address(RVA = "0x8D0788", Offset = "0x8D0788", VA = "0x8D0788")]
	public void SetRewardAmount(long reward, long ellenPoints)
	{
	}

	[Token(Token = "0x6001C3D")]
	[Address(RVA = "0x8D0638", Offset = "0x8D0638", VA = "0x8D0638")]
	public void SetDescriptionText(int playerPosition)
	{
	}

	[Token(Token = "0x6001C3E")]
	[Address(RVA = "0x8D0A5C", Offset = "0x8D0A5C", VA = "0x8D0A5C")]
	public void PreventClosing()
	{
	}
}
