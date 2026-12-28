using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200050B")]
[Attribute(Name = "RequireComponent", RVA = "0x842A04", Offset = "0x842A04")]
public class ExposedRenderOrder : MonoBehaviour
{
	[Token(Token = "0x4001E37")]
	[FieldOffset(Offset = "0x18")]
	[SortingLayer]
	public int Layer;

	[Token(Token = "0x4001E38")]
	[FieldOffset(Offset = "0x1C")]
	public int Order;

	[Token(Token = "0x6001F3B")]
	[Address(RVA = "0x9FC510", Offset = "0x9FC510", VA = "0x9FC510")]
	public ExposedRenderOrder()
	{
	}

	[Token(Token = "0x6001F3C")]
	[Address(RVA = "0x9FC518", Offset = "0x9FC518", VA = "0x9FC518")]
	private void Start()
	{
	}
}
