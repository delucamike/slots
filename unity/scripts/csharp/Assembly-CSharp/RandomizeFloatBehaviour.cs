using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002D")]
public class RandomizeFloatBehaviour : StateMachineBehaviour
{
	[Token(Token = "0x40000E1")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x818E04", Offset = "0x818E04")]
	public float MinValue;

	[Token(Token = "0x40000E2")]
	[FieldOffset(Offset = "0x1C")]
	public float MaxValue;

	[Token(Token = "0x40000E3")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x818E3C", Offset = "0x818E3C")]
	public string ParameterName;

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x99E34C", Offset = "0x99E34C", VA = "0x99E34C")]
	public RandomizeFloatBehaviour()
	{
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x99E35C", Offset = "0x99E35C", VA = "0x99E35C", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
