using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200023C")]
public class MinigameSchedulerBridge : MonoBehaviour, MinigameAnimSchedulerListener
{
	[Token(Token = "0x4000CB6")]
	[FieldOffset(Offset = "0x18")]
	private MinigameAnimScheduler _animScheduler;

	[Token(Token = "0x6000E28")]
	[Address(RVA = "0x18B751C", Offset = "0x18B751C", VA = "0x18B751C")]
	public MinigameSchedulerBridge()
	{
	}

	[Token(Token = "0x6000E29")]
	[Address(RVA = "0x18B7524", Offset = "0x18B7524", VA = "0x18B7524", Slot = "4")]
	public void ReceiveAnimationScheduler(MinigameAnimScheduler animScheduler)
	{
	}

	[Token(Token = "0x6000E2A")]
	[Address(RVA = "0x18B752C", Offset = "0x18B752C", VA = "0x18B752C")]
	public void PlayEvent(string eventId)
	{
	}
}
