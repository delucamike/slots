using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200021A")]
public class ConsecutiveLossController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200021B")]
	public class LoseEvent
	{
		[Token(Token = "0x4000BE0")]
		[FieldOffset(Offset = "0x10")]
		public int LossAmount;

		[Token(Token = "0x4000BE1")]
		[FieldOffset(Offset = "0x18")]
		public UnityEvent OnConsecutiveLossEvent;

		[Token(Token = "0x6000D73")]
		[Address(RVA = "0x94BDE4", Offset = "0x94BDE4", VA = "0x94BDE4")]
		public LoseEvent()
		{
		}
	}

	[Token(Token = "0x4000BDD")]
	[FieldOffset(Offset = "0x18")]
	public LoseEvent[] OnConsecutiveLossEvents;

	[Token(Token = "0x4000BDE")]
	[FieldOffset(Offset = "0x20")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000BDF")]
	[FieldOffset(Offset = "0x28")]
	private uint _consecutiveLoss;

	[Token(Token = "0x6000D6E")]
	[Address(RVA = "0x94BB88", Offset = "0x94BB88", VA = "0x94BB88")]
	public ConsecutiveLossController()
	{
	}

	[Token(Token = "0x6000D6F")]
	[Address(RVA = "0x94BB90", Offset = "0x94BB90", VA = "0x94BB90")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D70")]
	[Address(RVA = "0x94BBE8", Offset = "0x94BBE8", VA = "0x94BBE8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000D71")]
	[Address(RVA = "0x94BC80", Offset = "0x94BC80", VA = "0x94BC80")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D72")]
	[Address(RVA = "0x94BD18", Offset = "0x94BD18", VA = "0x94BD18")]
	private void OnResult(SpinSequenceOutcome outcome)
	{
	}
}
