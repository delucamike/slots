using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000025")]
[Attribute(Name = "RequireComponent", RVA = "0x8188A8", Offset = "0x8188A8")]
public class ConserveAnimationState : MonoBehaviour
{
	[Token(Token = "0x40000A4")]
	[FieldOffset(Offset = "0x18")]
	private Animator _animator;

	[Token(Token = "0x40000A5")]
	[FieldOffset(Offset = "0x20")]
	private List<AnimatorParameter> _parameters;

	[Token(Token = "0x40000A6")]
	[FieldOffset(Offset = "0x28")]
	private List<int> _animatorLayerInfo;

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x94C06C", Offset = "0x94C06C", VA = "0x94C06C")]
	public ConserveAnimationState()
	{
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x94C104", Offset = "0x94C104", VA = "0x94C104")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x94C15C", Offset = "0x94C15C", VA = "0x94C15C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x94C354", Offset = "0x94C354", VA = "0x94C354")]
	private void OnDisable()
	{
	}
}
