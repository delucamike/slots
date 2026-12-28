using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A20")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B6D8", Offset = "0x85B6D8")]
public class AkSwitch : AkUnityEventHandler
{
	[Token(Token = "0x400333D")]
	[FieldOffset(Offset = "0x2C")]
	public int groupID;

	[Token(Token = "0x400333E")]
	[FieldOffset(Offset = "0x30")]
	public int valueID;

	[Token(Token = "0x600480C")]
	[Address(RVA = "0x18C5C44", Offset = "0x18C5C44", VA = "0x18C5C44")]
	public AkSwitch()
	{
	}

	[Token(Token = "0x600480D")]
	[Address(RVA = "0x18C5CA8", Offset = "0x18C5CA8", VA = "0x18C5CA8", Slot = "4")]
	public override void HandleEvent(GameObject in_gameObject)
	{
	}
}
