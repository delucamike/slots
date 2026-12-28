using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003BB")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x836DEC", Offset = "0x836DEC")]
public class AnimationTriggerRandomizer : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20003BC")]
	public class Group
	{
		[Token(Token = "0x400163F")]
		[FieldOffset(Offset = "0x10")]
		public List<string> Triggers;

		[Token(Token = "0x60017AC")]
		[Address(RVA = "0x18D3164", Offset = "0x18D3164", VA = "0x18D3164")]
		public Group()
		{
		}
	}

	[Token(Token = "0x400163D")]
	[FieldOffset(Offset = "0x18")]
	public List<Group> Groups;

	[Token(Token = "0x400163E")]
	[FieldOffset(Offset = "0x20")]
	private Animator _animator;

	[Token(Token = "0x60017A9")]
	[Address(RVA = "0x18D2B70", Offset = "0x18D2B70", VA = "0x18D2B70")]
	public AnimationTriggerRandomizer()
	{
	}

	[Token(Token = "0x60017AA")]
	[Address(RVA = "0x18D2B78", Offset = "0x18D2B78", VA = "0x18D2B78")]
	private void Awake()
	{
	}

	[Token(Token = "0x60017AB")]
	[Address(RVA = "0x18D2DF8", Offset = "0x18D2DF8", VA = "0x18D2DF8")]
	public void RandomizeObjects()
	{
	}
}
