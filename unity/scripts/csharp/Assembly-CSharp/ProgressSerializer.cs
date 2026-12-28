using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200048E")]
[Attribute(Name = "RequireComponent", RVA = "0x83F2D0", Offset = "0x83F2D0")]
public class ProgressSerializer : MonoBehaviour
{
	[Token(Token = "0x4001C2F")]
	[FieldOffset(Offset = "0x18")]
	private Text _text;

	[Token(Token = "0x6001CB8")]
	[Address(RVA = "0x992120", Offset = "0x992120", VA = "0x992120")]
	public ProgressSerializer()
	{
	}

	[Token(Token = "0x6001CB9")]
	[Address(RVA = "0x992128", Offset = "0x992128", VA = "0x992128")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001CBA")]
	[Address(RVA = "0x992180", Offset = "0x992180", VA = "0x992180")]
	public void SetProgress(float progress)
	{
	}
}
