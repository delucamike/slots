using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004B5")]
[Attribute(Name = "RequireComponent", RVA = "0x8407C0", Offset = "0x8407C0")]
public class StickyCamera : MonoBehaviour
{
	[Token(Token = "0x4001CE6")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Camera _cameraToCopy;

	[Token(Token = "0x4001CE7")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Camera _stickyCamera;

	[Token(Token = "0x6001D81")]
	[Address(RVA = "0xA3C17C", Offset = "0xA3C17C", VA = "0xA3C17C")]
	public StickyCamera()
	{
	}

	[Token(Token = "0x6001D82")]
	[Address(RVA = "0xA3C184", Offset = "0xA3C184", VA = "0xA3C184")]
	public void CopyTargetTexture()
	{
	}

	[Token(Token = "0x6001D83")]
	[Address(RVA = "0xA3C1CC", Offset = "0xA3C1CC", VA = "0xA3C1CC")]
	public void OnDestroy()
	{
	}
}
