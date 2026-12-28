using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000486")]
public class ParticleMaskMatInstanciator : MonoBehaviour
{
	[Token(Token = "0x4001BE3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Material[] _materials;

	[Token(Token = "0x4001BE4")]
	[FieldOffset(Offset = "0x20")]
	private ParticleSystem[] _parts;

	[Token(Token = "0x4001BE5")]
	[FieldOffset(Offset = "0x28")]
	private Material[] _mats;

	[Token(Token = "0x6001C85")]
	[Address(RVA = "0x1864A38", Offset = "0x1864A38", VA = "0x1864A38")]
	public ParticleMaskMatInstanciator()
	{
	}

	[Token(Token = "0x6001C86")]
	[Address(RVA = "0x1864A40", Offset = "0x1864A40", VA = "0x1864A40")]
	private void Start()
	{
	}
}
