using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A24")]
public class AkTriggerCollisionEnter : AkTriggerBase
{
	[Token(Token = "0x4003340")]
	[FieldOffset(Offset = "0x20")]
	public GameObject triggerObject;

	[Token(Token = "0x6004815")]
	[Address(RVA = "0x18C8324", Offset = "0x18C8324", VA = "0x18C8324")]
	public AkTriggerCollisionEnter()
	{
	}

	[Token(Token = "0x6004816")]
	[Address(RVA = "0x18C832C", Offset = "0x18C832C", VA = "0x18C832C")]
	private void OnCollisionEnter(Collision in_other)
	{
	}

	[Token(Token = "0x6004817")]
	[Address(RVA = "0x18C8450", Offset = "0x18C8450", VA = "0x18C8450")]
	private void OnTriggerEnter(Collider in_other)
	{
	}
}
