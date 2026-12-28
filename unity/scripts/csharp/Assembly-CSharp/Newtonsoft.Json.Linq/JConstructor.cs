using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008F3")]
[Attribute(Name = "DefaultMemberAttribute", RVA = "0x856934", Offset = "0x856934")]
public class JConstructor : JContainer
{
	[Token(Token = "0x4002D22")]
	[FieldOffset(Offset = "0x48")]
	private string _name;

	[Token(Token = "0x4002D23")]
	[FieldOffset(Offset = "0x50")]
	private IList<JToken> _values;

	[Token(Token = "0x170006B5")]
	protected override IList<JToken> ChildrenTokens
	{
		[Token(Token = "0x60037C1")]
		[Address(RVA = "0xE9D260", Offset = "0xE9D260", VA = "0xE9D260", Slot = "51")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006B6")]
	public string Name
	{
		[Token(Token = "0x60037C2")]
		[Address(RVA = "0xE9D148", Offset = "0xE9D148", VA = "0xE9D148")]
		get
		{
			return null;
		}
		[Token(Token = "0x60037C3")]
		[Address(RVA = "0xE9D268", Offset = "0xE9D268", VA = "0xE9D268")]
		set
		{
		}
	}

	[Token(Token = "0x170006B7")]
	public override JTokenType Type
	{
		[Token(Token = "0x60037C4")]
		[Address(RVA = "0xE9D270", Offset = "0xE9D270", VA = "0xE9D270", Slot = "13")]
		get
		{
			return default;
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006B8")]
	[Token(Token = "0x60037C8")]
	[Address(RVA = "0xE9D640", Offset = "0xE9D640", VA = "0xE9D640", Slot = "15")]
	public override JToken get_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x60037C9")]
	[Address(RVA = "0xE9D7EC", Offset = "0xE9D7EC", VA = "0xE9D7EC", Slot = "16")]
	public override void set_Item(object key, JToken value)
	{
	}

	[Token(Token = "0x60037BC")]
	[Address(RVA = "0xE9D044", Offset = "0xE9D044", VA = "0xE9D044")]
	public JConstructor()
	{
	}

	[Token(Token = "0x60037BD")]
	[Address(RVA = "0xE9D0B4", Offset = "0xE9D0B4", VA = "0xE9D0B4")]
	public JConstructor(JConstructor other)
	{
	}

	[Token(Token = "0x60037BE")]
	[Address(RVA = "0xE9D150", Offset = "0xE9D150", VA = "0xE9D150")]
	public JConstructor(string name, params object[] content)
	{
	}

	[Token(Token = "0x60037BF")]
	[Address(RVA = "0xE9D188", Offset = "0xE9D188", VA = "0xE9D188")]
	public JConstructor(string name, object content)
	{
	}

	[Token(Token = "0x60037C0")]
	[Address(RVA = "0xE9D1C0", Offset = "0xE9D1C0", VA = "0xE9D1C0")]
	public JConstructor(string name)
	{
	}

	[Token(Token = "0x60037C5")]
	[Address(RVA = "0xE9D278", Offset = "0xE9D278", VA = "0xE9D278", Slot = "12")]
	internal override bool DeepEquals(JToken node)
	{
		return default;
	}

	[Token(Token = "0x60037C6")]
	[Address(RVA = "0xE9D35C", Offset = "0xE9D35C", VA = "0xE9D35C", Slot = "11")]
	internal override JToken CloneToken()
	{
		return null;
	}

	[Token(Token = "0x60037C7")]
	[Address(RVA = "0xE9D3BC", Offset = "0xE9D3BC", VA = "0xE9D3BC", Slot = "22")]
	public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
	{
	}

	[Token(Token = "0x60037CA")]
	[Address(RVA = "0xE9D9A0", Offset = "0xE9D9A0", VA = "0xE9D9A0", Slot = "23")]
	internal override int GetDeepHashCode()
	{
		return default;
	}

	[Token(Token = "0x60037CB")]
	[Address(RVA = "0xE9D9EC", Offset = "0xE9D9EC", VA = "0xE9D9EC")]
	public new static JConstructor Load(JsonReader reader)
	{
		return null;
	}
}
