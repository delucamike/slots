using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000407")]
public class MaterialColorAnimation : MonoBehaviour
{
	[Token(Token = "0x4001803")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Color _materialColors;

	[Token(Token = "0x4001804")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Material _materials;

	[Token(Token = "0x4001805")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private bool _animateMaterials;

	[Token(Token = "0x4001806")]
	[FieldOffset(Offset = "0x31")]
	private bool _condition;

	[Token(Token = "0x60018F5")]
	[Address(RVA = "0x194B8A4", Offset = "0x194B8A4", VA = "0x194B8A4")]
	public MaterialColorAnimation()
	{
	}

	[Token(Token = "0x60018F6")]
	[Address(RVA = "0x194B8DC", Offset = "0x194B8DC", VA = "0x194B8DC")]
	private void Start()
	{
	}

	[Token(Token = "0x60018F7")]
	[Address(RVA = "0x194B95C", Offset = "0x194B95C", VA = "0x194B95C")]
	private void Update()
	{
	}
}
