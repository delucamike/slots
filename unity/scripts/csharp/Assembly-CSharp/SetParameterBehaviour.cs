using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000037")]
public class SetParameterBehaviour : StateMachineBehaviour
{
	[Token(Token = "0x40000F5")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<AnimatorParameter> _onStateEnterParams;

	[Token(Token = "0x40000F6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<AnimatorParameter> _onStateExitParams;

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x97E820", Offset = "0x97E820", VA = "0x97E820")]
	public SetParameterBehaviour()
	{
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x97E828", Offset = "0x97E828", VA = "0x97E828", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x97E93C", Offset = "0x97E93C", VA = "0x97E93C", Slot = "6")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
