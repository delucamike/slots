using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004F6")]
public class ColorChildSpriteRenderers : StateMachineBehaviour
{
	[Token(Token = "0x20004F7")]
	private struct PreviousColor
	{
		[Token(Token = "0x4001E0B")]
		[FieldOffset(Offset = "0x0")]
		public SpriteRenderer SpriteRender;

		[Token(Token = "0x4001E0C")]
		[FieldOffset(Offset = "0x8")]
		public Text Text;

		[Token(Token = "0x4001E0D")]
		[FieldOffset(Offset = "0x10")]
		public Color PrevColor;
	}

	[Token(Token = "0x4001E09")]
	[FieldOffset(Offset = "0x18")]
	public Color Color;

	[Token(Token = "0x4001E0A")]
	[FieldOffset(Offset = "0x28")]
	private List<PreviousColor> _previousColors;

	[Token(Token = "0x6001EEE")]
	[Address(RVA = "0x943178", Offset = "0x943178", VA = "0x943178")]
	public ColorChildSpriteRenderers()
	{
	}

	[Token(Token = "0x6001EEF")]
	[Address(RVA = "0x9431B0", Offset = "0x9431B0", VA = "0x9431B0", Slot = "4")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}

	[Token(Token = "0x6001EF0")]
	[Address(RVA = "0x94340C", Offset = "0x94340C", VA = "0x94340C", Slot = "6")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
