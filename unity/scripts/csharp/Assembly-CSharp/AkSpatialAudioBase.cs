using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A1A")]
public abstract class AkSpatialAudioBase : MonoBehaviour
{
	[Token(Token = "0x400332F")]
	[FieldOffset(Offset = "0x18")]
	private readonly AkRoom.PriorityList roomPriorityList;

	[Token(Token = "0x60047F0")]
	[Address(RVA = "0x18C2FE8", Offset = "0x18C2FE8", VA = "0x18C2FE8")]
	protected AkSpatialAudioBase()
	{
	}

	[Token(Token = "0x60047F1")]
	[Address(RVA = "0x18C3050", Offset = "0x18C3050", VA = "0x18C3050")]
	protected void SetGameObjectInHighestPriorityRoom()
	{
	}

	[Token(Token = "0x60047F2")]
	[Address(RVA = "0x18C30F0", Offset = "0x18C30F0", VA = "0x18C30F0")]
	public void EnteredRoom(AkRoom room)
	{
	}

	[Token(Token = "0x60047F3")]
	[Address(RVA = "0x18C3138", Offset = "0x18C3138", VA = "0x18C3138")]
	public void ExitedRoom(AkRoom room)
	{
	}

	[Token(Token = "0x60047F4")]
	[Address(RVA = "0x18C3180", Offset = "0x18C3180", VA = "0x18C3180")]
	public void SetGameObjectInRoom()
	{
	}
}
