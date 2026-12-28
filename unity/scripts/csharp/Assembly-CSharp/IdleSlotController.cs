using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000252")]
[Attribute(Name = "RequireComponent", RVA = "0x828EFC", Offset = "0x828EFC")]
public class IdleSlotController : MonoBehaviour
{
	[Token(Token = "0x4000D37")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnIdle;

	[Token(Token = "0x4000D38")]
	[FieldOffset(Offset = "0x20")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000D39")]
	[FieldOffset(Offset = "0x28")]
	private float _timer;

	[Token(Token = "0x4000D3A")]
	[FieldOffset(Offset = "0x2C")]
	private float _idleTime;

	[Token(Token = "0x6000E8C")]
	[Address(RVA = "0x9C77C8", Offset = "0x9C77C8", VA = "0x9C77C8")]
	public IdleSlotController()
	{
	}

	[Token(Token = "0x6000E8D")]
	[Address(RVA = "0x9C77D0", Offset = "0x9C77D0", VA = "0x9C77D0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E8E")]
	[Address(RVA = "0x9C78DC", Offset = "0x9C78DC", VA = "0x9C78DC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000E8F")]
	[Address(RVA = "0x9C79D4", Offset = "0x9C79D4", VA = "0x9C79D4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000E90")]
	[Address(RVA = "0x9C7AC8", Offset = "0x9C7AC8", VA = "0x9C7AC8")]
	private void Update()
	{
	}

	[Token(Token = "0x6000E91")]
	[Address(RVA = "0x9C7B78", Offset = "0x9C7B78", VA = "0x9C7B78")]
	public void BreakIdle()
	{
	}

	[Token(Token = "0x6000E92")]
	[Address(RVA = "0x9C7B88", Offset = "0x9C7B88", VA = "0x9C7B88")]
	public void ResumeIdle()
	{
	}
}
