using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F1")]
public class LightweightParticleSystemSetActive : MonoBehaviour
{
	[Token(Token = "0x4002236")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private bool _show;

	[Token(Token = "0x4002237")]
	[FieldOffset(Offset = "0x19")]
	[SerializeField]
	private bool _play;

	[Token(Token = "0x4002238")]
	[FieldOffset(Offset = "0x1A")]
	private bool? _previousShowValue;

	[Token(Token = "0x4002239")]
	[FieldOffset(Offset = "0x1C")]
	private bool? _previousPlayValue;

	[Token(Token = "0x6002252")]
	[Address(RVA = "0x910A44", Offset = "0x910A44", VA = "0x910A44")]
	public LightweightParticleSystemSetActive()
	{
	}

	[Token(Token = "0x6002253")]
	[Address(RVA = "0x910A54", Offset = "0x910A54", VA = "0x910A54")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6002254")]
	[Address(RVA = "0x910A60", Offset = "0x910A60", VA = "0x910A60")]
	private void Update()
	{
	}
}
