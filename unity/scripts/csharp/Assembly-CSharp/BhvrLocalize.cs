using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000728")]
public class BhvrLocalize : MonoBehaviour
{
	[Token(Token = "0x40025EE")]
	[FieldOffset(Offset = "0x18")]
	public string Key;

	[Token(Token = "0x40025EF")]
	[FieldOffset(Offset = "0x20")]
	public MonoBehaviour Widget;

	[Token(Token = "0x40025F0")]
	[FieldOffset(Offset = "0x28")]
	public object[] RuntimeParams;

	[Token(Token = "0x600281B")]
	[Address(RVA = "0x196B08C", Offset = "0x196B08C", VA = "0x196B08C")]
	public BhvrLocalize()
	{
	}

	[Token(Token = "0x600281C")]
	[Address(RVA = "0x196B0F8", Offset = "0x196B0F8", VA = "0x196B0F8")]
	private void Awake()
	{
	}

	[Token(Token = "0x600281D")]
	[Address(RVA = "0x196B1D4", Offset = "0x196B1D4", VA = "0x196B1D4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600281E")]
	[Address(RVA = "0x196B278", Offset = "0x196B278", VA = "0x196B278", Slot = "4")]
	public virtual void Localize()
	{
	}
}
