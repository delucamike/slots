using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200029D")]
[Attribute(Name = "RequireComponent", RVA = "0x82CC2C", Offset = "0x82CC2C")]
public class MultiChoicePickerByCredit : MonoBehaviour
{
	[Token(Token = "0x4000F65")]
	[FieldOffset(Offset = "0x18")]
	private MultiChoicePicker _multiChoicePicker;

	[Token(Token = "0x4000F66")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _resetAnimation;

	[Token(Token = "0x4000F67")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _overrideAnimationEnd;

	[Token(Token = "0x4000F68")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private List<string> _listIdsToReplace;

	[Token(Token = "0x4000F69")]
	[FieldOffset(Offset = "0x38")]
	private List<string> _foundResult;

	[Token(Token = "0x4000F6A")]
	[FieldOffset(Offset = "0x40")]
	private string valueId;

	[Token(Token = "0x4000F6B")]
	[FieldOffset(Offset = "0x48")]
	private string savedNameAnimationEnd;

	[Token(Token = "0x4000F6C")]
	[FieldOffset(Offset = "0x0")]
	public static int ValueCountFromBG;

	[Token(Token = "0x4000F6D")]
	[FieldOffset(Offset = "0x4")]
	public static int ValueCountFromFS;

	[Token(Token = "0x4000F6E")]
	[FieldOffset(Offset = "0x8")]
	public static List<int> LastFromBG;

	[Token(Token = "0x4000F6F")]
	[FieldOffset(Offset = "0x10")]
	public static List<int> LastFromFS;

	[Token(Token = "0x4000F70")]
	[FieldOffset(Offset = "0x18")]
	public static long WinAmountBG;

	[Token(Token = "0x4000F71")]
	[FieldOffset(Offset = "0x20")]
	public static long WinAmountFS;

	[Token(Token = "0x600105A")]
	[Address(RVA = "0xAD780C", Offset = "0xAD780C", VA = "0xAD780C")]
	public MultiChoicePickerByCredit()
	{
	}

	[Token(Token = "0x600105B")]
	[Address(RVA = "0xAD78DC", Offset = "0xAD78DC", VA = "0xAD78DC")]
	private void Awake()
	{
	}

	[Token(Token = "0x600105C")]
	[Address(RVA = "0xAD7C6C", Offset = "0xAD7C6C", VA = "0xAD7C6C")]
	public void OnButtonClick(int buttonIndex, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x600105D")]
	[Address(RVA = "0xAD8034", Offset = "0xAD8034", VA = "0xAD8034")]
	public void OnInitialize(BonusGameParameters bonusGameParameters, BonusGameOutcome bonusGameOutCome)
	{
	}

	[Token(Token = "0x600105E")]
	[Address(RVA = "0xAD88B8", Offset = "0xAD88B8", VA = "0xAD88B8")]
	public void RevealButton(BonusGameParameters gameParam, BonusGameOutcome outcome, Button button)
	{
	}

	[Token(Token = "0x600105F")]
	[Address(RVA = "0xAD8B80", Offset = "0xAD8B80", VA = "0xAD8B80")]
	public void ResetAnimationButton()
	{
	}

	[Token(Token = "0x6001060")]
	[Address(RVA = "0xAD8D34", Offset = "0xAD8D34", VA = "0xAD8D34")]
	public void OnFreeSpinEnter()
	{
	}

	[Token(Token = "0x6001061")]
	[Address(RVA = "0xAD8DA8", Offset = "0xAD8DA8", VA = "0xAD8DA8")]
	public void OnFreeSpinClose()
	{
	}

	[Token(Token = "0x6001062")]
	[Address(RVA = "0xAD8DF0", Offset = "0xAD8DF0", VA = "0xAD8DF0")]
	public void OnSpinStarted()
	{
	}
}
