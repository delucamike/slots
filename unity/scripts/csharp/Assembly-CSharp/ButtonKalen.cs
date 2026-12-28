using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x20003C6")]
public class ButtonKalen : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IEventSystemHandler
{
	[Token(Token = "0x400167C")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x400167D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _eventName;

	[Token(Token = "0x400167E")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Button[] _buttonsToDisable;

	[Token(Token = "0x400167F")]
	[FieldOffset(Offset = "0x30")]
	private Button button;

	[Token(Token = "0x4001680")]
	private const string PressedEvent = "Pressed";

	[Token(Token = "0x4001681")]
	[FieldOffset(Offset = "0x38")]
	private Animator _animatorButton;

	[Token(Token = "0x60017D2")]
	[Address(RVA = "0xA5EEC4", Offset = "0xA5EEC4", VA = "0xA5EEC4")]
	public ButtonKalen()
	{
	}

	[Token(Token = "0x60017D3")]
	[Address(RVA = "0xA5EECC", Offset = "0xA5EECC", VA = "0xA5EECC")]
	private void Awake()
	{
	}

	[Token(Token = "0x60017D4")]
	[Address(RVA = "0xA5EF3C", Offset = "0xA5EF3C", VA = "0xA5EF3C")]
	private void Start()
	{
	}

	[Token(Token = "0x60017D5")]
	[Address(RVA = "0xA5EFD8", Offset = "0xA5EFD8", VA = "0xA5EFD8", Slot = "5")]
	public void OnPointerExit(PointerEventData data)
	{
	}

	[Token(Token = "0x60017D6")]
	[Address(RVA = "0xA5F12C", Offset = "0xA5F12C", VA = "0xA5F12C", Slot = "6")]
	public void OnPointerDown(PointerEventData data)
	{
	}

	[Token(Token = "0x60017D7")]
	[Address(RVA = "0xA5F1D8", Offset = "0xA5F1D8", VA = "0xA5F1D8", Slot = "4")]
	public void OnPointerEnter(PointerEventData data)
	{
	}

	[Token(Token = "0x60017D8")]
	[Address(RVA = "0xA5F2A4", Offset = "0xA5F2A4", VA = "0xA5F2A4")]
	public void OnClick()
	{
	}
}
