using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200000E")]
public class SpriteMaskingComponent : MonoBehaviour
{
	[Token(Token = "0x4000053")]
	[FieldOffset(Offset = "0x18")]
	public SpriteMask owner;

	[Token(Token = "0x17000017")]
	public virtual bool isEnabled
	{
		[Token(Token = "0x600006A")]
		[Address(RVA = "0xA9F838", Offset = "0xA9F838", VA = "0xA9F838", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000069")]
	[Address(RVA = "0xA995A8", Offset = "0xA995A8", VA = "0xA995A8")]
	public SpriteMaskingComponent()
	{
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0xA9F8DC", Offset = "0xA9F8DC", VA = "0xA9F8DC", Slot = "5")]
	protected virtual void doUpdateSprite(Transform t, CompareFunction comp, int stencil)
	{
	}
}
