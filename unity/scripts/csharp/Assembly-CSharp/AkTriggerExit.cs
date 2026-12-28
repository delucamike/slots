using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A29")]
public class AkTriggerExit : AkTriggerBase
{
	[Token(Token = "0x4003343")]
	[FieldOffset(Offset = "0x20")]
	public GameObject triggerObject;

	[Token(Token = "0x6004820")]
	[Address(RVA = "0x18C880C", Offset = "0x18C880C", VA = "0x18C880C")]
	public AkTriggerExit()
	{
	}

	[Token(Token = "0x6004821")]
	[Address(RVA = "0x18C8814", Offset = "0x18C8814", VA = "0x18C8814")]
	private void OnTriggerExit(Collider in_other)
	{
	}
}
