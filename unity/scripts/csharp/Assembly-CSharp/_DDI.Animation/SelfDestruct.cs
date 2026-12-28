using Il2CppDummyDll;
using UnityEngine;

namespace _DDI.Animation;

[Token(Token = "0x2000035")]
public class SelfDestruct : MonoBehaviour
{
	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x18")]
	public float life;

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x1974A88", Offset = "0x1974A88", VA = "0x1974A88")]
	public SelfDestruct()
	{
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x1974A98", Offset = "0x1974A98", VA = "0x1974A98")]
	private void Update()
	{
	}
}
