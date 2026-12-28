using Il2CppDummyDll;
using UnityEngine;

namespace _DDI.Animation;

[Token(Token = "0x2000021")]
public class BobbleHeadController : MonoBehaviour
{
	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x18")]
	private BobbleHead[] Scripts;

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x19749A8", Offset = "0x19749A8", VA = "0x19749A8")]
	public BobbleHeadController()
	{
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x19749B0", Offset = "0x19749B0", VA = "0x19749B0")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x1974A08", Offset = "0x1974A08", VA = "0x1974A08")]
	public void SetEnergy(float value)
	{
	}
}
