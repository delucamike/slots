using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000036")]
public class SetAnimatorBool : StateMachineBehaviour
{
	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _boolParameterName;

	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private bool _boolParameterValue;

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x97DDEC", Offset = "0x97DDEC", VA = "0x97DDEC")]
	public SetAnimatorBool()
	{
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x97DDF4", Offset = "0x97DDF4", VA = "0x97DDF4", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
