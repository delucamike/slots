using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003D5")]
[Attribute(Name = "RequireComponent", RVA = "0x837B08", Offset = "0x837B08")]
public class DynamicGrid : MonoBehaviour
{
	[Token(Token = "0x40016CF")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private int _horizontalItems;

	[Token(Token = "0x40016D0")]
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	private int _verticalItems;

	[Token(Token = "0x40016D1")]
	[FieldOffset(Offset = "0x20")]
	private GridLayoutGroup _grid;

	[Token(Token = "0x40016D2")]
	[FieldOffset(Offset = "0x28")]
	private RectTransform _transform;

	[Token(Token = "0x6001812")]
	[Address(RVA = "0x9324C4", Offset = "0x9324C4", VA = "0x9324C4")]
	public DynamicGrid()
	{
	}

	[Token(Token = "0x6001813")]
	[Address(RVA = "0x9324D4", Offset = "0x9324D4", VA = "0x9324D4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001814")]
	[Address(RVA = "0x932544", Offset = "0x932544", VA = "0x932544")]
	private void Start()
	{
	}
}
