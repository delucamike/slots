using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200027D")]
public class MultiplierDisplayWithImages : MonoBehaviour
{
	[Token(Token = "0x4000E2B")]
	[FieldOffset(Offset = "0x18")]
	public Animator MultiplierImageAnimator;

	[Token(Token = "0x4000E2C")]
	[FieldOffset(Offset = "0x20")]
	public string MutliplierAnimatorTriggerName;

	[Token(Token = "0x4000E2D")]
	private const int _kMultiplierAnimatorTriggerOutNumber = 0;

	[Token(Token = "0x6000F87")]
	[Address(RVA = "0xADC244", Offset = "0xADC244", VA = "0xADC244")]
	public MultiplierDisplayWithImages()
	{
	}

	[Token(Token = "0x6000F88")]
	[Address(RVA = "0xADC24C", Offset = "0xADC24C", VA = "0xADC24C")]
	public void SetMultiplier(int multiplierValue)
	{
	}

	[Token(Token = "0x6000F89")]
	[Address(RVA = "0xADC31C", Offset = "0xADC31C", VA = "0xADC31C")]
	public void RemoveTextOnMultiplier()
	{
	}
}
