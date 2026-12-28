using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000026")]
public class IdleBreakBehaviour : StateMachineBehaviour
{
	[Token(Token = "0x40000A7")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x81890C", Offset = "0x81890C")]
	public float MinTriggerTime;

	[Token(Token = "0x40000A8")]
	[FieldOffset(Offset = "0x1C")]
	public float MaxTriggerTime;

	[Token(Token = "0x40000A9")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x818944", Offset = "0x818944")]
	public string TriggerName;

	[Token(Token = "0x40000AA")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x81897C", Offset = "0x81897C")]
	public string IntName;

	[Token(Token = "0x40000AB")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x8189B4", Offset = "0x8189B4")]
	public int IntValueMin;

	[Token(Token = "0x40000AC")]
	[FieldOffset(Offset = "0x34")]
	public int IntValueMax;

	[Token(Token = "0x40000AD")]
	[FieldOffset(Offset = "0x38")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x8189EC", Offset = "0x8189EC")]
	public bool ResetTimerOnEnd;

	[Token(Token = "0x40000AE")]
	[FieldOffset(Offset = "0x3C")]
	private float _timer;

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x9C75D0", Offset = "0x9C75D0", VA = "0x9C75D0")]
	public IdleBreakBehaviour()
	{
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x9C75E8", Offset = "0x9C75E8", VA = "0x9C75E8", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x9C7618", Offset = "0x9C7618", VA = "0x9C7618", Slot = "5")]
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
