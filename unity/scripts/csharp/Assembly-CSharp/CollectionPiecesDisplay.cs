using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200005C")]
public class CollectionPiecesDisplay : MonoBehaviour
{
	[Token(Token = "0x400022C")]
	[FieldOffset(Offset = "0x18")]
	public Text CurrentValue;

	[Token(Token = "0x400022D")]
	[FieldOffset(Offset = "0x20")]
	public Text TotalValue;

	[Token(Token = "0x6000341")]
	[Address(RVA = "0xA7A990", Offset = "0xA7A990", VA = "0xA7A990")]
	public CollectionPiecesDisplay()
	{
	}

	[Token(Token = "0x6000342")]
	[Address(RVA = "0xA7A998", Offset = "0xA7A998", VA = "0xA7A998")]
	private void Start()
	{
	}
}
