using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004B4")]
public class SpriteMaskConstantID : MonoBehaviour
{
	[Token(Token = "0x4001CE1")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private int _stencilId;

	[Token(Token = "0x4001CE2")]
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	private int _stencilComparison;

	[Token(Token = "0x4001CE3")]
	[FieldOffset(Offset = "0x20")]
	private ParticleSystem[] _particles;

	[Token(Token = "0x4001CE4")]
	[FieldOffset(Offset = "0x28")]
	private Material[] _psRender;

	[Token(Token = "0x4001CE5")]
	[FieldOffset(Offset = "0x30")]
	private Shader _maskShader;

	[Token(Token = "0x6001D7F")]
	[Address(RVA = "0xA9DDB4", Offset = "0xA9DDB4", VA = "0xA9DDB4")]
	public SpriteMaskConstantID()
	{
	}

	[Token(Token = "0x6001D80")]
	[Address(RVA = "0xA9DDC4", Offset = "0xA9DDC4", VA = "0xA9DDC4")]
	private void Start()
	{
	}
}
