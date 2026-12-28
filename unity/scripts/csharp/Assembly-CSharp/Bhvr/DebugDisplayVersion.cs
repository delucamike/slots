using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005C1")]
public class DebugDisplayVersion : MonoBehaviour
{
	[Token(Token = "0x4002175")]
	[FieldOffset(Offset = "0x18")]
	public Text label;

	[Token(Token = "0x6002129")]
	[Address(RVA = "0x191ADC4", Offset = "0x191ADC4", VA = "0x191ADC4")]
	public DebugDisplayVersion()
	{
	}

	[Token(Token = "0x600212A")]
	[Address(RVA = "0x191ADCC", Offset = "0x191ADCC", VA = "0x191ADCC")]
	private void Awake()
	{
	}
}
