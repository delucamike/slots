using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A28")]
public class AkTriggerEnter : AkTriggerBase
{
	[Token(Token = "0x4003342")]
	[FieldOffset(Offset = "0x20")]
	public GameObject triggerObject;

	[Token(Token = "0x600481E")]
	[Address(RVA = "0x18C86E0", Offset = "0x18C86E0", VA = "0x18C86E0")]
	public AkTriggerEnter()
	{
	}

	[Token(Token = "0x600481F")]
	[Address(RVA = "0x18C86E8", Offset = "0x18C86E8", VA = "0x18C86E8")]
	private void OnTriggerEnter(Collider in_other)
	{
	}
}
