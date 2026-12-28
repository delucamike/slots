using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200054D")]
public class SymbolData
{
	[Token(Token = "0x4001EFB")]
	[FieldOffset(Offset = "0x10")]
	public int Column;

	[Token(Token = "0x4001EFC")]
	[FieldOffset(Offset = "0x14")]
	public int Row;

	[Token(Token = "0x4001EFD")]
	[FieldOffset(Offset = "0x18")]
	public string SymbolName;

	[Token(Token = "0x6002007")]
	[Address(RVA = "0xA49894", Offset = "0xA49894", VA = "0xA49894")]
	public SymbolData(int c, int r, string n)
	{
	}
}
