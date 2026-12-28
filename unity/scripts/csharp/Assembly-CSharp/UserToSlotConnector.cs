using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004E4")]
[Attribute(Name = "RequireComponent", RVA = "0x841C58", Offset = "0x841C58")]
public class UserToSlotConnector : MonoBehaviour
{
	[Token(Token = "0x4001DD4")]
	[FieldOffset(Offset = "0x18")]
	public float RefreshBackupRate;

	[Token(Token = "0x4001DD5")]
	[FieldOffset(Offset = "0x1C")]
	private bool _freebieSpin;

	[Token(Token = "0x4001DD6")]
	[FieldOffset(Offset = "0x20")]
	private float _time;

	[Token(Token = "0x4001DD7")]
	[FieldOffset(Offset = "0x28")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001DD8")]
	[FieldOffset(Offset = "0x30")]
	private SpinSequenceOutcome _currentOutcome;

	[Token(Token = "0x4001DD9")]
	[FieldOffset(Offset = "0x38")]
	private RewardsData.RewardDefinition _spinReward;

	[Token(Token = "0x4001DDA")]
	private const string _kRewardID = "Reward_Spin_Reward";

	[Token(Token = "0x6001E76")]
	[Address(RVA = "0x9D0038", Offset = "0x9D0038", VA = "0x9D0038")]
	public UserToSlotConnector()
	{
	}

	[Token(Token = "0x6001E77")]
	[Address(RVA = "0x9D0048", Offset = "0x9D0048", VA = "0x9D0048")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001E78")]
	[Address(RVA = "0x9D01EC", Offset = "0x9D01EC", VA = "0x9D01EC")]
	private void SetCurrentOutcome(SpinSequenceOutcome outcome)
	{
	}

	[Token(Token = "0x6001E79")]
	[Address(RVA = "0x9D03A8", Offset = "0x9D03A8", VA = "0x9D03A8")]
	private void OnSequenceEnd(SpinSequenceOutcome outcome)
	{
	}

	[Token(Token = "0x6001E7A")]
	[Address(RVA = "0x9D03B0", Offset = "0x9D03B0", VA = "0x9D03B0")]
	private void AddCurrency(long amount, BaseOutcome addedOutcome, CurrencyLoggingCategory loggingCategory, bool display)
	{
	}

	[Token(Token = "0x6001E7B")]
	[Address(RVA = "0x9D05B8", Offset = "0x9D05B8", VA = "0x9D05B8")]
	private void Update()
	{
	}

	[Token(Token = "0x6001E7C")]
	[Address(RVA = "0x9D022C", Offset = "0x9D022C", VA = "0x9D022C")]
	private void RefreshBackup()
	{
	}

	[Token(Token = "0x6001E7D")]
	[Address(RVA = "0x9D0628", Offset = "0x9D0628", VA = "0x9D0628")]
	private bool AttemptPayment(long amount)
	{
		return default;
	}
}
