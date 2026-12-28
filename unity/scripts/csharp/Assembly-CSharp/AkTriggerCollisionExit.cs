using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A25")]
public class AkTriggerCollisionExit : AkTriggerBase
{
	[Token(Token = "0x4003341")]
	[FieldOffset(Offset = "0x20")]
	public GameObject triggerObject;

	[Token(Token = "0x6004818")]
	[Address(RVA = "0x18C8574", Offset = "0x18C8574", VA = "0x18C8574")]
	public AkTriggerCollisionExit()
	{
	}

	[Token(Token = "0x6004819")]
	[Address(RVA = "0x18C857C", Offset = "0x18C857C", VA = "0x18C857C")]
	private void OnCollisionExit(Collision in_other)
	{
	}
}
