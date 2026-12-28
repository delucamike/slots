using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003E7")]
public class GateawayPickerUIHandler : MonoBehaviour
{
	[Token(Token = "0x400171B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _remainingPicks;

	[Token(Token = "0x400171C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _totalFreeSpins;

	[Token(Token = "0x400171D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _topDescription;

	[Token(Token = "0x400171E")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _instructionText;

	[Token(Token = "0x400171F")]
	[FieldOffset(Offset = "0x38")]
	[ReadOnly]
	[SerializeField]
	private string _bonusExtraSpinsUnique;

	[Token(Token = "0x4001720")]
	[FieldOffset(Offset = "0x40")]
	[ReadOnly]
	[SerializeField]
	private string _bonusExtraSpinsMultiple;

	[Token(Token = "0x4001721")]
	[FieldOffset(Offset = "0x48")]
	[ReadOnly]
	[SerializeField]
	private string _bonusPicksTotal;

	[Token(Token = "0x4001722")]
	[FieldOffset(Offset = "0x50")]
	private string _freeSpinText;

	[Token(Token = "0x4001723")]
	[FieldOffset(Offset = "0x58")]
	private int _maxPicks;

	[Token(Token = "0x6001845")]
	[Address(RVA = "0x1906CFC", Offset = "0x1906CFC", VA = "0x1906CFC")]
	public GateawayPickerUIHandler()
	{
	}

	[Token(Token = "0x6001846")]
	[Address(RVA = "0x1904BAC", Offset = "0x1904BAC", VA = "0x1904BAC")]
	public void Activate()
	{
	}

	[Token(Token = "0x6001847")]
	[Address(RVA = "0x1904B68", Offset = "0x1904B68", VA = "0x1904B68")]
	public void UpdateMaxPicks(int maxPicks)
	{
	}

	[Token(Token = "0x6001848")]
	[Address(RVA = "0x1904354", Offset = "0x1904354", VA = "0x1904354")]
	public void UpdateCurrentPick(int currentPick)
	{
	}

	[Token(Token = "0x6001849")]
	[Address(RVA = "0x1906398", Offset = "0x1906398", VA = "0x1906398")]
	public void UpdateTotalFreeSpins(int freeSpins)
	{
	}

	[Token(Token = "0x600184A")]
	[Address(RVA = "0x1906D74", Offset = "0x1906D74", VA = "0x1906D74")]
	public void ShowRemainingPicks(bool value)
	{
	}

	[Token(Token = "0x600184B")]
	[Address(RVA = "0x1904C54", Offset = "0x1904C54", VA = "0x1904C54")]
	public void ShowTotalFreeSpins(bool value)
	{
	}

	[Token(Token = "0x600184C")]
	[Address(RVA = "0x1904318", Offset = "0x1904318", VA = "0x1904318")]
	public void SetDescription(string text)
	{
	}

	[Token(Token = "0x600184D")]
	[Address(RVA = "0x1904B70", Offset = "0x1904B70", VA = "0x1904B70")]
	public void SetInstruction(string text)
	{
	}

	[Token(Token = "0x600184E")]
	[Address(RVA = "0x190452C", Offset = "0x190452C", VA = "0x190452C")]
	public void Deactivate()
	{
	}
}
