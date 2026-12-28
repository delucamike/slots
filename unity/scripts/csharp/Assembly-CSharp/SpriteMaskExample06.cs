using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000003")]
public class SpriteMaskExample06 : MonoBehaviour
{
	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x18")]
	public SpriteMask mask1;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x20")]
	public SpriteMask mask2;

	[Token(Token = "0x6000004")]
	[Address(RVA = "0xA9E4A8", Offset = "0xA9E4A8", VA = "0xA9E4A8")]
	public SpriteMaskExample06()
	{
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0xA9E4B0", Offset = "0xA9E4B0", VA = "0xA9E4B0")]
	private void OnGUI()
	{
	}
}
