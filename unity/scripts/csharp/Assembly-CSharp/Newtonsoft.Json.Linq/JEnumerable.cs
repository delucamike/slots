using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008F6")]
[Attribute(Name = "DefaultMemberAttribute", RVA = "0x856A1C", Offset = "0x856A1C")]
public struct JEnumerable<T> : IJEnumerable<T>, IEnumerable<T>, IEnumerable where T : JToken
{
	[Token(Token = "0x4002D27")]
	[FieldOffset(Offset = "0x0")]
	public static readonly JEnumerable<T> Empty;

	[Token(Token = "0x4002D28")]
	[FieldOffset(Offset = "0x0")]
	private IEnumerable<T> _enumerable;

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006C5")]
	[Token(Token = "0x6003811")]
	public IJEnumerable<JToken> get_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x600380E")]
	public JEnumerable(IEnumerable<T> enumerable)
	{
	}

	[Token(Token = "0x600380F")]
	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003810")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003812")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6003813")]
	public override int GetHashCode()
	{
		return default;
	}
}
