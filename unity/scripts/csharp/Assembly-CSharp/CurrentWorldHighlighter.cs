using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003D0")]
public class CurrentWorldHighlighter : MonoBehaviour
{
	[Token(Token = "0x40016C3")]
	[FieldOffset(Offset = "0x18")]
	public string WorldId;

	[Token(Token = "0x40016C4")]
	[FieldOffset(Offset = "0x20")]
	public Button ButtonScript;

	[Token(Token = "0x6001800")]
	[Address(RVA = "0x9530D8", Offset = "0x9530D8", VA = "0x9530D8")]
	public CurrentWorldHighlighter()
	{
	}

	[Token(Token = "0x6001801")]
	[Address(RVA = "0x9530E0", Offset = "0x9530E0", VA = "0x9530E0")]
	private void Start()
	{
	}
}
