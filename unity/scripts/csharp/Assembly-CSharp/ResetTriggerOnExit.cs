using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000034")]
public class ResetTriggerOnExit : StateMachineBehaviour
{
	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _triggerToReset;

	[Token(Token = "0x600010E")]
	[Address(RVA = "0xA23478", Offset = "0xA23478", VA = "0xA23478")]
	public ResetTriggerOnExit()
	{
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0xA23480", Offset = "0xA23480", VA = "0xA23480", Slot = "6")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
