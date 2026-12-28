using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005BF")]
public class DebugDisplayFPS : MonoBehaviour
{
	[Token(Token = "0x4002170")]
	[FieldOffset(Offset = "0x18")]
	private float updateInterval;

	[Token(Token = "0x4002171")]
	[FieldOffset(Offset = "0x20")]
	public Text FPSLabel;

	[Token(Token = "0x4002172")]
	[FieldOffset(Offset = "0x28")]
	private int _frames;

	[Token(Token = "0x4002173")]
	[FieldOffset(Offset = "0x2C")]
	private float _timeleft;

	[Token(Token = "0x6002124")]
	[Address(RVA = "0x191AA9C", Offset = "0x191AA9C", VA = "0x191AA9C")]
	public DebugDisplayFPS()
	{
	}

	[Token(Token = "0x6002125")]
	[Address(RVA = "0x191AAAC", Offset = "0x191AAAC", VA = "0x191AAAC")]
	private void Update()
	{
	}
}
