using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200021C")]
[Attribute(Name = "RequireComponent", RVA = "0x826FC8", Offset = "0x826FC8")]
public class ConsecutiveWinController : MonoBehaviour
{
	[Token(Token = "0x4000BE2")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent[] OnXConsecutiveWinnings;

	[Token(Token = "0x4000BE3")]
	[FieldOffset(Offset = "0x20")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000BE4")]
	[FieldOffset(Offset = "0x28")]
	private uint _consecutiveWinnings;

	[Token(Token = "0x6000D74")]
	[Address(RVA = "0x94BDEC", Offset = "0x94BDEC", VA = "0x94BDEC")]
	public ConsecutiveWinController()
	{
	}

	[Token(Token = "0x6000D75")]
	[Address(RVA = "0x94BDF4", Offset = "0x94BDF4", VA = "0x94BDF4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D76")]
	[Address(RVA = "0x94BE4C", Offset = "0x94BE4C", VA = "0x94BE4C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000D77")]
	[Address(RVA = "0x94BEE4", Offset = "0x94BEE4", VA = "0x94BEE4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D78")]
	[Address(RVA = "0x94BF7C", Offset = "0x94BF7C", VA = "0x94BF7C")]
	private void OnResult(SpinSequenceOutcome outcome)
	{
	}
}
