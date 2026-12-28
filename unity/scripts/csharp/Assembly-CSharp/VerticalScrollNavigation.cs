using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003F3")]
public class VerticalScrollNavigation : MonoBehaviour
{
	[Token(Token = "0x4001790")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private RectTransform _scrollContentRectTransform;

	[Token(Token = "0x4001791")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private RectTransform _scrollViewportRectTransform;

	[Token(Token = "0x4001792")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float _scrollSpeed;

	[Token(Token = "0x600188E")]
	[Address(RVA = "0x9D0E84", Offset = "0x9D0E84", VA = "0x9D0E84")]
	public VerticalScrollNavigation()
	{
	}
}
