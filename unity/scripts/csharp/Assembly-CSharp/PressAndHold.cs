using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[Token(Token = "0x200048B")]
public class PressAndHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IEventSystemHandler
{
	[Token(Token = "0x4001C23")]
	[FieldOffset(Offset = "0x18")]
	public float holdDuration;

	[Token(Token = "0x4001C24")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnHold;

	[Token(Token = "0x4001C25")]
	[FieldOffset(Offset = "0x28")]
	private float _holdTime;

	[Token(Token = "0x4001C26")]
	[FieldOffset(Offset = "0x30")]
	private PointerEventData _downEvent;

	[Token(Token = "0x4001C27")]
	[FieldOffset(Offset = "0x38")]
	private bool _shouldUseKeyToHold;

	[Token(Token = "0x4001C28")]
	[FieldOffset(Offset = "0x39")]
	private bool _isPressingKey;

	[Token(Token = "0x4001C29")]
	[FieldOffset(Offset = "0x3A")]
	private bool _isHolding;

	[Token(Token = "0x4001C2A")]
	[FieldOffset(Offset = "0x40")]
	private KeyboardManager.Action _keyboardManagerAction;

	[Token(Token = "0x4001C2B")]
	[FieldOffset(Offset = "0x48")]
	private BasePanel _parentPanel;

	[Token(Token = "0x1700029C")]
	public bool IsHolding
	{
		[Token(Token = "0x6001CAA")]
		[Address(RVA = "0x98F254", Offset = "0x98F254", VA = "0x98F254")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001CA9")]
	[Address(RVA = "0x98F244", Offset = "0x98F244", VA = "0x98F244")]
	public PressAndHold()
	{
	}

	[Token(Token = "0x6001CAB")]
	[Address(RVA = "0x98F25C", Offset = "0x98F25C", VA = "0x98F25C")]
	public void OnDestroy()
	{
	}

	[Token(Token = "0x6001CAC")]
	[Address(RVA = "0x98F320", Offset = "0x98F320", VA = "0x98F320")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001CAD")]
	[Address(RVA = "0x98F32C", Offset = "0x98F32C", VA = "0x98F32C")]
	public void SetupKeyToHold(bool useKey, KeyCode keyToHold)
	{
	}

	[Token(Token = "0x6001CAE")]
	[Address(RVA = "0x98F470", Offset = "0x98F470", VA = "0x98F470")]
	private void Update()
	{
	}

	[Token(Token = "0x6001CAF")]
	[Address(RVA = "0x98F480", Offset = "0x98F480", VA = "0x98F480")]
	private void CheckHold()
	{
	}

	[Token(Token = "0x6001CB0")]
	[Address(RVA = "0x98F5FC", Offset = "0x98F5FC", VA = "0x98F5FC", Slot = "4")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001CB1")]
	[Address(RVA = "0x98F604", Offset = "0x98F604", VA = "0x98F604", Slot = "5")]
	public void OnPointerUp(PointerEventData eventData)
	{
	}
}
