using Il2CppDummyDll;
using UnityEngine;

namespace DDI.Slot;

[Token(Token = "0x20004A5")]
public class SlotInfoPages : MonoBehaviour
{
	[Token(Token = "0x4001C9F")]
	[FieldOffset(Offset = "0x18")]
	public GameObject[] Pages;

	[Token(Token = "0x4001CA0")]
	[FieldOffset(Offset = "0x20")]
	protected int _page;

	[Token(Token = "0x6001D26")]
	[Address(RVA = "0x959204", Offset = "0x959204", VA = "0x959204")]
	public SlotInfoPages()
	{
	}

	[Token(Token = "0x6001D27")]
	[Address(RVA = "0x95920C", Offset = "0x95920C", VA = "0x95920C")]
	public void Next()
	{
	}

	[Token(Token = "0x6001D28")]
	[Address(RVA = "0x9592F0", Offset = "0x9592F0", VA = "0x9592F0")]
	public void Prev()
	{
	}
}
