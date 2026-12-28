using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005EE")]
public class TestSpawnLightweightParticleSystem : MonoBehaviour
{
	[Token(Token = "0x400222F")]
	[FieldOffset(Offset = "0x18")]
	public GameObject VFXPrefab_OLD;

	[Token(Token = "0x4002230")]
	[FieldOffset(Offset = "0x20")]
	private GameObject _VFX_OLD;

	[Token(Token = "0x4002231")]
	[FieldOffset(Offset = "0x28")]
	public GameObject VFXPrefab;

	[Token(Token = "0x4002232")]
	[FieldOffset(Offset = "0x30")]
	private GameObject _VFX;

	[Token(Token = "0x6002244")]
	[Address(RVA = "0xA5A388", Offset = "0xA5A388", VA = "0xA5A388")]
	public TestSpawnLightweightParticleSystem()
	{
	}

	[Token(Token = "0x6002245")]
	[Address(RVA = "0xA5A390", Offset = "0xA5A390", VA = "0xA5A390")]
	private void Update()
	{
	}

	[Token(Token = "0x6002246")]
	[Address(RVA = "0xA5A7C4", Offset = "0xA5A7C4", VA = "0xA5A7C4")]
	private void SpawnHeavyVFX()
	{
	}

	[Token(Token = "0x6002247")]
	[Address(RVA = "0xA5A6A8", Offset = "0xA5A6A8", VA = "0xA5A6A8")]
	private void SpawnLightVFX()
	{
	}
}
