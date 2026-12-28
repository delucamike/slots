using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000331")]
public class BetWindow : MonoBehaviour
{
	[Token(Token = "0x400130B")]
	[FieldOffset(Offset = "0x18")]
	public BetsController BetsController;

	[Token(Token = "0x400130C")]
	[FieldOffset(Offset = "0x20")]
	public GameObject BetAmountPrefab;

	[Token(Token = "0x400130D")]
	[FieldOffset(Offset = "0x28")]
	public Text BetValueText;

	[Token(Token = "0x400130E")]
	[FieldOffset(Offset = "0x30")]
	public Button BetMoreButton;

	[Token(Token = "0x400130F")]
	[FieldOffset(Offset = "0x38")]
	public Button BetLessButton;

	[Token(Token = "0x4001310")]
	[FieldOffset(Offset = "0x40")]
	public Text TotalBetText;

	[Token(Token = "0x4001311")]
	[FieldOffset(Offset = "0x48")]
	private Animator _betGroupAnimator;

	[Token(Token = "0x4001312")]
	[FieldOffset(Offset = "0x50")]
	private bool _isSpinning;

	[Token(Token = "0x4001313")]
	[FieldOffset(Offset = "0x51")]
	private bool _isAutospin;

	[Token(Token = "0x4001314")]
	[FieldOffset(Offset = "0x58")]
	private UnityAction _betMoreClickCallback;

	[Token(Token = "0x4001315")]
	[FieldOffset(Offset = "0x60")]
	private UnityAction _betLessClickCallback;

	[Token(Token = "0x4001316")]
	[FieldOffset(Offset = "0x68")]
	private KeyboardManager.Action _leftArrowAction;

	[Token(Token = "0x4001317")]
	[FieldOffset(Offset = "0x70")]
	private KeyboardManager.Action _rightArrowAction;

	[Token(Token = "0x4001318")]
	[FieldOffset(Offset = "0x78")]
	private KeyboardManager.Action _minusAction;

	[Token(Token = "0x4001319")]
	[FieldOffset(Offset = "0x80")]
	private KeyboardManager.Action _plusAction;

	[Token(Token = "0x400131A")]
	[FieldOffset(Offset = "0x88")]
	private KeyboardManager.Action _keypadMinusAction;

	[Token(Token = "0x400131B")]
	[FieldOffset(Offset = "0x90")]
	private KeyboardManager.Action _keypadPlusAction;

	[Token(Token = "0x600141B")]
	[Address(RVA = "0x19155CC", Offset = "0x19155CC", VA = "0x19155CC")]
	public BetWindow()
	{
	}

	[Token(Token = "0x600141C")]
	[Address(RVA = "0x19155D4", Offset = "0x19155D4", VA = "0x19155D4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600141D")]
	[Address(RVA = "0x191565C", Offset = "0x191565C", VA = "0x191565C")]
	public bool SubscribeBetWindow(BetsController betsCtrl, SlotMachine slotMachine)
	{
		return default;
	}

	[Token(Token = "0x600141E")]
	[Address(RVA = "0x1915B68", Offset = "0x1915B68", VA = "0x1915B68")]
	private void DecrementBet()
	{
	}

	[Token(Token = "0x600141F")]
	[Address(RVA = "0x1915C38", Offset = "0x1915C38", VA = "0x1915C38")]
	private void IncrementBet()
	{
	}

	[Token(Token = "0x6001420")]
	[Address(RVA = "0x1915D08", Offset = "0x1915D08", VA = "0x1915D08")]
	public void UnsubscribeBetWindow(BetsController betsCtrl, SlotMachine slotMachine)
	{
	}

	[Token(Token = "0x6001421")]
	[Address(RVA = "0x1915F00", Offset = "0x1915F00", VA = "0x1915F00")]
	public void EnableButtons(bool enabled)
	{
	}

	[Token(Token = "0x6001422")]
	[Address(RVA = "0x1915F60", Offset = "0x1915F60", VA = "0x1915F60")]
	private void OnSpinStarted()
	{
	}

	[Token(Token = "0x6001423")]
	[Address(RVA = "0x1915F70", Offset = "0x1915F70", VA = "0x1915F70")]
	private void OnSpinEnded()
	{
	}

	[Token(Token = "0x6001424")]
	[Address(RVA = "0x1915FC0", Offset = "0x1915FC0", VA = "0x1915FC0")]
	private void OnAutospin(bool enabled)
	{
	}

	[Token(Token = "0x6001425")]
	[Address(RVA = "0x1916018", Offset = "0x1916018", VA = "0x1916018")]
	private void OnBetChanged(long newBet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6001426")]
	[Address(RVA = "0x1915A7C", Offset = "0x1915A7C", VA = "0x1915A7C")]
	private void SetupNavigationButtons(BetDataPositioning positioning)
	{
	}
}
