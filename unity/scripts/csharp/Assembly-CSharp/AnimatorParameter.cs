using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20004EB")]
public class AnimatorParameter
{
	[Serializable]
	[Token(Token = "0x20004EC")]
	public enum TriggerState
	{
		[Token(Token = "0x4001DF2")]
		Off,
		[Token(Token = "0x4001DF3")]
		On
	}

	[Token(Token = "0x4001DEB")]
	[FieldOffset(Offset = "0x10")]
	public string parameterName;

	[Token(Token = "0x4001DEC")]
	[FieldOffset(Offset = "0x18")]
	public AnimatorControllerParameterType parameterType;

	[Token(Token = "0x4001DED")]
	[FieldOffset(Offset = "0x1C")]
	public float floatValue;

	[Token(Token = "0x4001DEE")]
	[FieldOffset(Offset = "0x20")]
	public int intValue;

	[Token(Token = "0x4001DEF")]
	[FieldOffset(Offset = "0x24")]
	public bool boolValue;

	[Token(Token = "0x4001DF0")]
	[FieldOffset(Offset = "0x28")]
	public TriggerState triggerValue;

	[Token(Token = "0x6001ECA")]
	[Address(RVA = "0x18D606C", Offset = "0x18D606C", VA = "0x18D606C")]
	public AnimatorParameter()
	{
	}

	[Token(Token = "0x6001ECB")]
	[Address(RVA = "0x18D60EC", Offset = "0x18D60EC", VA = "0x18D60EC")]
	public void SetParameterOn(Animator animator)
	{
	}
}
