using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000663")]
[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x845F44", Offset = "0x845F44")]
public class StringValueCollection
{
	[Token(Token = "0x40024C8")]
	[FieldOffset(Offset = "0x10")]
	public List<StringValueSet> Collection;

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x17000350")]
	[Token(Token = "0x60024CC")]
	[Address(RVA = "0xA3EF9C", Offset = "0xA3EF9C", VA = "0xA3EF9C")]
	public string get_Item(string key)
	{
		return null;
	}

	[Token(Token = "0x60024CB")]
	[Address(RVA = "0xA3EF94", Offset = "0xA3EF94", VA = "0xA3EF94")]
	public StringValueCollection()
	{
	}
}
