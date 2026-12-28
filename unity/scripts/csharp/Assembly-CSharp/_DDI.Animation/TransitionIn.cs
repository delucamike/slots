using Il2CppDummyDll;
using UnityEngine;

namespace _DDI.Animation;

[Token(Token = "0x200003C")]
public class TransitionIn : SelfDestruct
{
	[Token(Token = "0x4000107")]
	[FieldOffset(Offset = "0x20")]
	public GameObject transitionPrefab;

	[Token(Token = "0x6000122")]
	[Address(RVA = "0x19757BC", Offset = "0x19757BC", VA = "0x19757BC")]
	public TransitionIn()
	{
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x19757CC", Offset = "0x19757CC", VA = "0x19757CC")]
	private void Start()
	{
	}
}
