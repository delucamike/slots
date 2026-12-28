using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004CA")]
public class UIEllenPointsBalanceController : UICurrencyBalanceController
{
	[Token(Token = "0x4001D3E")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private GameObject _reachedMaxPointsIcon;

	[Token(Token = "0x4001D3F")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Color _regularTextColor;

	[Token(Token = "0x4001D40")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Color _reachedMaxPointsColor;

	[Token(Token = "0x6001DED")]
	[Address(RVA = "0x8DA8E0", Offset = "0x8DA8E0", VA = "0x8DA8E0")]
	public UIEllenPointsBalanceController()
	{
	}

	[Token(Token = "0x6001DEE")]
	[Address(RVA = "0x8DA8F0", Offset = "0x8DA8F0", VA = "0x8DA8F0", Slot = "8")]
	protected override void OnEnable()
	{
	}

	[Token(Token = "0x6001DEF")]
	[Address(RVA = "0x8DAAE8", Offset = "0x8DAAE8", VA = "0x8DAAE8", Slot = "4")]
	protected override long GetBalance()
	{
		return default;
	}

	[Token(Token = "0x6001DF0")]
	[Address(RVA = "0x8DAB04", Offset = "0x8DAB04", VA = "0x8DAB04", Slot = "5")]
	protected override void BindUserState()
	{
	}

	[Token(Token = "0x6001DF1")]
	[Address(RVA = "0x8DACD8", Offset = "0x8DACD8", VA = "0x8DACD8", Slot = "6")]
	protected override void UnbindUserState()
	{
	}

	[Token(Token = "0x6001DF2")]
	[Address(RVA = "0x8DAEAC", Offset = "0x8DAEAC", VA = "0x8DAEAC", Slot = "9")]
	protected override bool ShouldDisplayTextAnimation(long balance)
	{
		return default;
	}

	[Token(Token = "0x6001DF3")]
	[Address(RVA = "0x8DA9D4", Offset = "0x8DA9D4", VA = "0x8DA9D4")]
	private void CheckMaxAmountReached(long currentAmount)
	{
	}

	[Token(Token = "0x6001DF4")]
	[Address(RVA = "0x8DAEB4", Offset = "0x8DAEB4", VA = "0x8DAEB4")]
	public void ShowMaxIcon()
	{
	}

	[Token(Token = "0x6001DF5")]
	[Address(RVA = "0x8DAF30", Offset = "0x8DAF30", VA = "0x8DAF30")]
	public void HideMaxIcon()
	{
	}
}
