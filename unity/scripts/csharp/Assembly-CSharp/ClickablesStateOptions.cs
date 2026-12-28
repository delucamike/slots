using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000022")]
public class ClickablesStateOptions : StateMachineBehaviour
{
	[Token(Token = "0x4000097")]
	[FieldOffset(Offset = "0x18")]
	public bool IsClickable;

	[Token(Token = "0x4000098")]
	[FieldOffset(Offset = "0x19")]
	public bool SetClickCountOnExit;

	[Token(Token = "0x4000099")]
	[FieldOffset(Offset = "0x1C")]
	public int ClickCount;

	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x20")]
	private ClickablesSystem _clickablesScript;

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0xA71754", Offset = "0xA71754", VA = "0xA71754")]
	public ClickablesStateOptions()
	{
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0xA71768", Offset = "0xA71768", VA = "0xA71768", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0xA71800", Offset = "0xA71800", VA = "0xA71800", Slot = "6")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
