using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000520")]
public class PopupAttribute : PropertyAttribute
{
	[Token(Token = "0x4001E71")]
	[FieldOffset(Offset = "0x18")]
	public string ArrayName;

	[Token(Token = "0x4001E72")]
	[FieldOffset(Offset = "0x20")]
	public string[] Options;

	[Token(Token = "0x6001F7E")]
	[Address(RVA = "0x98B4F0", Offset = "0x98B4F0", VA = "0x98B4F0")]
	public PopupAttribute(string arrayName)
	{
	}

	[Token(Token = "0x6001F7F")]
	[Address(RVA = "0x98B51C", Offset = "0x98B51C", VA = "0x98B51C")]
	public PopupAttribute(string[] options)
	{
	}
}
