using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004F1")]
public class CapitalizeText : MonoBehaviour
{
	[Token(Token = "0x4001DFC")]
	[FieldOffset(Offset = "0x18")]
	private Text _text;

	[Token(Token = "0x4001DFD")]
	[FieldOffset(Offset = "0x20")]
	private TextMesh _textMesh;

	[Token(Token = "0x6001EDB")]
	[Address(RVA = "0xA5FC24", Offset = "0xA5FC24", VA = "0xA5FC24")]
	public CapitalizeText()
	{
	}

	[Token(Token = "0x6001EDC")]
	[Address(RVA = "0xA5FC2C", Offset = "0xA5FC2C", VA = "0xA5FC2C")]
	private void Start()
	{
	}
}
