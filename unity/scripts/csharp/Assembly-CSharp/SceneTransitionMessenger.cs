using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200052A")]
public class SceneTransitionMessenger : StateMachineBehaviour
{
	[Token(Token = "0x200052B")]
	public enum VisualTransitionType
	{
		[Token(Token = "0x4001E81")]
		In,
		[Token(Token = "0x4001E82")]
		Out
	}

	[Token(Token = "0x4001E7F")]
	[FieldOffset(Offset = "0x18")]
	public VisualTransitionType TransitionType;

	[Token(Token = "0x6001F93")]
	[Address(RVA = "0x968048", Offset = "0x968048", VA = "0x968048")]
	public SceneTransitionMessenger()
	{
	}

	[Token(Token = "0x6001F94")]
	[Address(RVA = "0x968050", Offset = "0x968050", VA = "0x968050", Slot = "6")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
