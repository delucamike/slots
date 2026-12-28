using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x2000159")]
[Attribute(Name = "RequireComponent", RVA = "0x81ED58", Offset = "0x81ED58")]
public class ScrollRectHardStop : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	[Token(Token = "0x400061A")]
	[FieldOffset(Offset = "0x18")]
	public RectTransform ViewRect;

	[Token(Token = "0x400061B")]
	[FieldOffset(Offset = "0x20")]
	public RectTransform HardRect;

	[Token(Token = "0x400061C")]
	[FieldOffset(Offset = "0x28")]
	public RectTransform ContentTransform;

	[Token(Token = "0x400061D")]
	[FieldOffset(Offset = "0x30")]
	private ScrollRect _sc;

	[Token(Token = "0x400061E")]
	[FieldOffset(Offset = "0x38")]
	private ParallaxSystem _parallax;

	[Token(Token = "0x60006B5")]
	[Address(RVA = "0x968720", Offset = "0x968720", VA = "0x968720")]
	public ScrollRectHardStop()
	{
	}

	[Token(Token = "0x60006B6")]
	[Address(RVA = "0x968728", Offset = "0x968728", VA = "0x968728")]
	private void Start()
	{
	}

	[Token(Token = "0x60006B7")]
	[Address(RVA = "0x968854", Offset = "0x968854", VA = "0x968854")]
	private void OnScrollRectValueChanged(Vector2 position)
	{
	}

	[Token(Token = "0x60006B8")]
	[Address(RVA = "0x96885C", Offset = "0x96885C", VA = "0x96885C")]
	public void DetectHardStop(RectTransform viewRect, RectTransform contentRect)
	{
	}

	[Token(Token = "0x60006B9")]
	[Address(RVA = "0x968B08", Offset = "0x968B08", VA = "0x968B08", Slot = "4")]
	public void OnScroll(PointerEventData eventData)
	{
	}
}
