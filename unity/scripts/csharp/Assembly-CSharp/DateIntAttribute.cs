using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200051C")]
public class DateIntAttribute : PropertyAttribute
{
	[Token(Token = "0x4001E5F")]
	[FieldOffset(Offset = "0x0")]
	public static DateTime sUnixDateTime;

	[Token(Token = "0x4001E60")]
	[FieldOffset(Offset = "0x14")]
	public int Year;

	[Token(Token = "0x4001E61")]
	[FieldOffset(Offset = "0x18")]
	public int Month;

	[Token(Token = "0x4001E62")]
	[FieldOffset(Offset = "0x1C")]
	public int Day;

	[Token(Token = "0x4001E63")]
	[FieldOffset(Offset = "0x20")]
	public int Hour;

	[Token(Token = "0x4001E64")]
	[FieldOffset(Offset = "0x24")]
	public int Minute;

	[Token(Token = "0x4001E65")]
	[FieldOffset(Offset = "0x28")]
	public int Second;

	[Token(Token = "0x6001F74")]
	[Address(RVA = "0x957720", Offset = "0x957720", VA = "0x957720")]
	public DateIntAttribute()
	{
	}

	[Token(Token = "0x6001F75")]
	[Address(RVA = "0x957728", Offset = "0x957728", VA = "0x957728")]
	public void SetValues(long timestamp)
	{
	}
}
