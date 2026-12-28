using System;
using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000513")]
public class ListToDropDownAttribute : PropertyAttribute
{
	[Token(Token = "0x4001E42")]
	[FieldOffset(Offset = "0x18")]
	public List<string> Values;

	[Token(Token = "0x4001E43")]
	[FieldOffset(Offset = "0x20")]
	private object _fetcher;

	[Token(Token = "0x6001F4F")]
	[Address(RVA = "0x91603C", Offset = "0x91603C", VA = "0x91603C")]
	public ListToDropDownAttribute(Type fetcherType)
	{
	}

	[Token(Token = "0x6001F50")]
	[Address(RVA = "0x916128", Offset = "0x916128", VA = "0x916128")]
	public InfoFetcher GetInfoFetcher()
	{
		return null;
	}
}
