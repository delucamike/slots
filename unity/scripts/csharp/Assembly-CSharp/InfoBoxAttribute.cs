using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200051D")]
public class InfoBoxAttribute : PropertyAttribute
{
	[Token(Token = "0x200051E")]
	public enum InfoBoxMessageType
	{
		[Token(Token = "0x4001E6A")]
		None,
		[Token(Token = "0x4001E6B")]
		Info,
		[Token(Token = "0x4001E6C")]
		Warning,
		[Token(Token = "0x4001E6D")]
		Error
	}

	[Token(Token = "0x4001E66")]
	[FieldOffset(Offset = "0x14")]
	public InfoBoxMessageType InfoMessageType;

	[Token(Token = "0x4001E67")]
	[FieldOffset(Offset = "0x18")]
	public int Lines;

	[Token(Token = "0x4001E68")]
	[FieldOffset(Offset = "0x20")]
	public string Message;

	[Token(Token = "0x6001F77")]
	[Address(RVA = "0x8FAC14", Offset = "0x8FAC14", VA = "0x8FAC14")]
	public InfoBoxAttribute(string message, InfoBoxMessageType messageType, int lines)
	{
	}
}
