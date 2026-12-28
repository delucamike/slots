using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003BA")]
public class AnimationRandomPlayer : MonoBehaviour
{
	[Token(Token = "0x4001638")]
	[FieldOffset(Offset = "0x18")]
	private Animation _animComp;

	[Token(Token = "0x4001639")]
	[FieldOffset(Offset = "0x20")]
	private List<AnimationState> _clips;

	[Token(Token = "0x400163A")]
	[FieldOffset(Offset = "0x28")]
	private bool _animating;

	[Token(Token = "0x400163B")]
	[FieldOffset(Offset = "0x2C")]
	private float _timeElapsed;

	[Token(Token = "0x400163C")]
	[FieldOffset(Offset = "0x30")]
	private float _duration;

	[Token(Token = "0x60017A6")]
	[Address(RVA = "0x18D27FC", Offset = "0x18D27FC", VA = "0x18D27FC")]
	public AnimationRandomPlayer()
	{
	}

	[Token(Token = "0x60017A7")]
	[Address(RVA = "0x18D2804", Offset = "0x18D2804", VA = "0x18D2804")]
	private void Start()
	{
	}

	[Token(Token = "0x60017A8")]
	[Address(RVA = "0x18D28EC", Offset = "0x18D28EC", VA = "0x18D28EC")]
	private void Update()
	{
	}
}
