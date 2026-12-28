using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[Token(Token = "0x200048A")]
public class PointerDownEventHandler : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	[Token(Token = "0x4001C22")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private UnityEvent _pointerDownEvent;

	[Token(Token = "0x6001CA6")]
	[Address(RVA = "0x987DC4", Offset = "0x987DC4", VA = "0x987DC4")]
	public PointerDownEventHandler()
	{
	}

	[Token(Token = "0x6001CA7")]
	[Address(RVA = "0x987DCC", Offset = "0x987DCC", VA = "0x987DCC")]
	public void SetPointerDownEvent(UnityAction f)
	{
	}

	[Token(Token = "0x6001CA8")]
	[Address(RVA = "0x987E58", Offset = "0x987E58", VA = "0x987E58", Slot = "4")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}
}
