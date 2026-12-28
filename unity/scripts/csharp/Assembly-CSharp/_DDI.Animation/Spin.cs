using Il2CppDummyDll;
using UnityEngine;

namespace _DDI.Animation;

[Token(Token = "0x200003A")]
public class Spin : MonoBehaviour
{
	[Token(Token = "0x40000FD")]
	[FieldOffset(Offset = "0x18")]
	public Vector3 Rate;

	[Token(Token = "0x40000FE")]
	[FieldOffset(Offset = "0x24")]
	public Space AxisSpace;

	[Token(Token = "0x600011A")]
	[Address(RVA = "0x1974B50", Offset = "0x1974B50", VA = "0x1974B50")]
	public Spin()
	{
	}

	[Token(Token = "0x600011B")]
	[Address(RVA = "0x1974B58", Offset = "0x1974B58", VA = "0x1974B58")]
	private void Update()
	{
	}
}
