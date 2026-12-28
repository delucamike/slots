using Il2CppDummyDll;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x200040F")]
public class AutoScrollRect : ScrollRect, IPointerDownHandler, IPointerUpHandler, IEventSystemHandler
{
	[Token(Token = "0x4001822")]
	[FieldOffset(Offset = "0x128")]
	public float ScrollSpeed;

	[Token(Token = "0x4001823")]
	[FieldOffset(Offset = "0x12C")]
	public float ScrollAccelerationFactor;

	[Token(Token = "0x4001824")]
	[FieldOffset(Offset = "0x130")]
	public bool ResetOnEnabled;

	[Token(Token = "0x4001825")]
	[FieldOffset(Offset = "0x131")]
	public bool Loop;

	[Token(Token = "0x4001826")]
	[FieldOffset(Offset = "0x132")]
	public bool AllowDrag;

	[Token(Token = "0x4001827")]
	[FieldOffset(Offset = "0x133")]
	private bool _isClicked;

	[Token(Token = "0x6001917")]
	[Address(RVA = "0x18DF568", Offset = "0x18DF568", VA = "0x18DF568")]
	public AutoScrollRect()
	{
	}

	[Token(Token = "0x6001918")]
	[Address(RVA = "0x18DF588", Offset = "0x18DF588", VA = "0x18DF588", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001919")]
	[Address(RVA = "0x18DF590", Offset = "0x18DF590", VA = "0x18DF590")]
	private void CheckHold()
	{
	}

	[Token(Token = "0x600191A")]
	[Address(RVA = "0x18DF594", Offset = "0x18DF594", VA = "0x18DF594")]
	private void Update()
	{
	}

	[Token(Token = "0x600191B")]
	[Address(RVA = "0x18DF6CC", Offset = "0x18DF6CC", VA = "0x18DF6CC", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600191C")]
	[Address(RVA = "0x18DF6D4", Offset = "0x18DF6D4", VA = "0x18DF6D4", Slot = "61")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[Token(Token = "0x600191D")]
	[Address(RVA = "0x18DF6E0", Offset = "0x18DF6E0", VA = "0x18DF6E0", Slot = "62")]
	public void OnPointerUp(PointerEventData eventData)
	{
	}

	[Token(Token = "0x600191E")]
	[Address(RVA = "0x18DF6E8", Offset = "0x18DF6E8", VA = "0x18DF6E8", Slot = "5")]
	protected override void OnEnable()
	{
	}

	[Token(Token = "0x600191F")]
	[Address(RVA = "0x18DF77C", Offset = "0x18DF77C", VA = "0x18DF77C", Slot = "44")]
	public override void OnBeginDrag(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001920")]
	[Address(RVA = "0x18DF790", Offset = "0x18DF790", VA = "0x18DF790", Slot = "46")]
	public override void OnDrag(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001921")]
	[Address(RVA = "0x18DF7A4", Offset = "0x18DF7A4", VA = "0x18DF7A4", Slot = "45")]
	public override void OnEndDrag(PointerEventData eventData)
	{
	}
}
