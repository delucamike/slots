using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000027")]
public class InvertBoolParameter : StateMachineBehaviour
{
	[Token(Token = "0x40000AF")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _boolParameterName;

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x90015C", Offset = "0x90015C", VA = "0x90015C")]
	public InvertBoolParameter()
	{
	}

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x900164", Offset = "0x900164", VA = "0x900164", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
