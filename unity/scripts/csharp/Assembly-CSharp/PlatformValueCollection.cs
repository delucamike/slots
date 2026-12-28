using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000665")]
[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x845F8C", Offset = "0x845F8C")]
public class PlatformValueCollection
{
	[Token(Token = "0x40024CB")]
	[FieldOffset(Offset = "0x10")]
	public List<PlatformValueSet> Collection;

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x17000351")]
	[Token(Token = "0x60024CF")]
	[Address(RVA = "0x187A410", Offset = "0x187A410", VA = "0x187A410")]
	public string get_Item(RuntimePlatform key)
	{
		return null;
	}

	[Token(Token = "0x60024CE")]
	[Address(RVA = "0x187A408", Offset = "0x187A408", VA = "0x187A408")]
	public PlatformValueCollection()
	{
	}
}
