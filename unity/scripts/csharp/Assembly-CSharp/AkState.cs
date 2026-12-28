using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A1E")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B608", Offset = "0x85B608")]
public class AkState : AkUnityEventHandler
{
	[Token(Token = "0x4003339")]
	[FieldOffset(Offset = "0x2C")]
	public int groupID;

	[Token(Token = "0x400333A")]
	[FieldOffset(Offset = "0x30")]
	public int valueID;

	[Token(Token = "0x6004804")]
	[Address(RVA = "0x18C4648", Offset = "0x18C4648", VA = "0x18C4648")]
	public AkState()
	{
	}

	[Token(Token = "0x6004805")]
	[Address(RVA = "0x18C4740", Offset = "0x18C4740", VA = "0x18C4740", Slot = "4")]
	public override void HandleEvent(GameObject in_gameObject)
	{
	}
}
