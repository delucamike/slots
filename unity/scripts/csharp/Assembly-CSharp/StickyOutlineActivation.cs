using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004B6")]
public class StickyOutlineActivation : MonoBehaviour
{
	[Token(Token = "0x4001CE8")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Layer _layer;

	[Token(Token = "0x4001CE9")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _stickyOutline;

	[Token(Token = "0x6001D84")]
	[Address(RVA = "0xA3C1FC", Offset = "0xA3C1FC", VA = "0xA3C1FC")]
	public StickyOutlineActivation()
	{
	}

	[Token(Token = "0x6001D85")]
	[Address(RVA = "0xA3C204", Offset = "0xA3C204", VA = "0xA3C204")]
	private void Start()
	{
	}
}
