using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x200014D")]
public class CloseStackBox : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IEventSystemHandler
{
	[Token(Token = "0x40005D6")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _parentScroll;

	[Token(Token = "0x6000684")]
	[Address(RVA = "0xA729B0", Offset = "0xA729B0", VA = "0xA729B0")]
	public CloseStackBox()
	{
	}

	[Token(Token = "0x6000685")]
	[Address(RVA = "0xA729B8", Offset = "0xA729B8", VA = "0xA729B8", Slot = "4")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6000686")]
	[Address(RVA = "0xA729E8", Offset = "0xA729E8", VA = "0xA729E8", Slot = "5")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6000687")]
	[Address(RVA = "0xA729EC", Offset = "0xA729EC", VA = "0xA729EC", Slot = "6")]
	public void OnPointerUp(PointerEventData eventData)
	{
	}
}
