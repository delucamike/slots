using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000047")]
public class AudioEngineInitializer : MonoBehaviour
{
	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x18")]
	public GameObject MobileEngineInitializer;

	[Token(Token = "0x400012E")]
	[FieldOffset(Offset = "0x20")]
	public GameObject WebGLEngineInitializer;

	[Token(Token = "0x400012F")]
	[FieldOffset(Offset = "0x0")]
	private static bool _isInit;

	[Token(Token = "0x600013F")]
	[Address(RVA = "0x18DD960", Offset = "0x18DD960", VA = "0x18DD960")]
	public AudioEngineInitializer()
	{
	}

	[Token(Token = "0x6000140")]
	[Address(RVA = "0x18DD968", Offset = "0x18DD968", VA = "0x18DD968")]
	private void Start()
	{
	}
}
