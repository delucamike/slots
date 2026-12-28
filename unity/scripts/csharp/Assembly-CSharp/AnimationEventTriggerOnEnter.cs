using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200001D")]
public class AnimationEventTriggerOnEnter : StateMachineBehaviour
{
	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _animationEventToTrigger;

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x18D26E8", Offset = "0x18D26E8", VA = "0x18D26E8")]
	public AnimationEventTriggerOnEnter()
	{
	}

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x18D26F0", Offset = "0x18D26F0", VA = "0x18D26F0", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
