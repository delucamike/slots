using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000042")]
public class WisePlaySoundBehaviour : StateMachineBehaviour
{
	[Token(Token = "0x2000043")]
	public enum PlayTiming
	{
		[Token(Token = "0x4000125")]
		Enter,
		[Token(Token = "0x4000126")]
		Exit
	}

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x18")]
	public PlayTiming Timing;

	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x20")]
	public string SoundName;

	[Token(Token = "0x6000137")]
	[Address(RVA = "0x9F062C", Offset = "0x9F062C", VA = "0x9F062C")]
	public WisePlaySoundBehaviour()
	{
	}

	[Token(Token = "0x6000138")]
	[Address(RVA = "0x9F0634", Offset = "0x9F0634", VA = "0x9F0634", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	[Token(Token = "0x6000139")]
	[Address(RVA = "0x9F0714", Offset = "0x9F0714", VA = "0x9F0714", Slot = "6")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
