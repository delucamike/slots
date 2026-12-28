using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008FA")]
public class JProperty : JContainer
{
	[Token(Token = "0x4002D2F")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<JToken> _content;

	[Token(Token = "0x4002D30")]
	[FieldOffset(Offset = "0x50")]
	private readonly string _name;

	[Token(Token = "0x170006CF")]
	protected override IList<JToken> ChildrenTokens
	{
		[Token(Token = "0x600385A")]
		[Address(RVA = "0xDEB930", Offset = "0xDEB930", VA = "0xDEB930", Slot = "51")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006D0")]
	public string Name
	{
		[Token(Token = "0x600385B")]
		[Address(RVA = "0xDE7998", Offset = "0xDE7998", VA = "0xDE7998")]
		[DebuggerStepThrough]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006D1")]
	public new JToken Value
	{
		[Token(Token = "0x600385C")]
		[Address(RVA = "0xDE5964", Offset = "0xDE5964", VA = "0xDE5964")]
		[DebuggerStepThrough]
		get
		{
			return null;
		}
		[Token(Token = "0x600385D")]
		[Address(RVA = "0xDE8080", Offset = "0xDE8080", VA = "0xDE8080")]
		set
		{
		}
	}

	[Token(Token = "0x170006D2")]
	public override JTokenType Type
	{
		[Token(Token = "0x6003867")]
		[Address(RVA = "0xDEC3A0", Offset = "0xDEC3A0", VA = "0xDEC3A0", Slot = "13")]
		[DebuggerStepThrough]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003856")]
	[Address(RVA = "0xDEB89C", Offset = "0xDEB89C", VA = "0xDEB89C")]
	public JProperty(JProperty other)
	{
	}

	[Token(Token = "0x6003857")]
	[Address(RVA = "0xDE5DC0", Offset = "0xDE5DC0", VA = "0xDE5DC0")]
	internal JProperty(string name)
	{
	}

	[Token(Token = "0x6003858")]
	[Address(RVA = "0xDEB92C", Offset = "0xDEB92C", VA = "0xDEB92C")]
	public JProperty(string name, params object[] content)
	{
	}

	[Token(Token = "0x6003859")]
	[Address(RVA = "0xDE81D8", Offset = "0xDE81D8", VA = "0xDE81D8")]
	public JProperty(string name, object content)
	{
	}

	[Token(Token = "0x600385E")]
	[Address(RVA = "0xDEB938", Offset = "0xDEB938", VA = "0xDEB938", Slot = "55")]
	internal override JToken GetItem(int index)
	{
		return null;
	}

	[Token(Token = "0x600385F")]
	[Address(RVA = "0xDEB9C0", Offset = "0xDEB9C0", VA = "0xDEB9C0", Slot = "56")]
	internal override void SetItem(int index, JToken item)
	{
	}

	[Token(Token = "0x6003860")]
	[Address(RVA = "0xDEBC48", Offset = "0xDEBC48", VA = "0xDEBC48", Slot = "54")]
	internal override bool RemoveItem(JToken item)
	{
		return default;
	}

	[Token(Token = "0x6003861")]
	[Address(RVA = "0xDEBDB8", Offset = "0xDEBDB8", VA = "0xDEBDB8", Slot = "53")]
	internal override void RemoveItemAt(int index)
	{
	}

	[Token(Token = "0x6003862")]
	[Address(RVA = "0xDEBF28", Offset = "0xDEBF28", VA = "0xDEBF28", Slot = "52")]
	internal override void InsertItem(int index, JToken item)
	{
	}

	[Token(Token = "0x6003863")]
	[Address(RVA = "0xDEC0C8", Offset = "0xDEC0C8", VA = "0xDEC0C8", Slot = "59")]
	internal override bool ContainsItem(JToken item)
	{
		return default;
	}

	[Token(Token = "0x6003864")]
	[Address(RVA = "0xDEC0F0", Offset = "0xDEC0F0", VA = "0xDEC0F0", Slot = "57")]
	internal override void ClearItems()
	{
	}

	[Token(Token = "0x6003865")]
	[Address(RVA = "0xDEC260", Offset = "0xDEC260", VA = "0xDEC260", Slot = "12")]
	internal override bool DeepEquals(JToken node)
	{
		return default;
	}

	[Token(Token = "0x6003866")]
	[Address(RVA = "0xDEC340", Offset = "0xDEC340", VA = "0xDEC340", Slot = "11")]
	internal override JToken CloneToken()
	{
		return null;
	}

	[Token(Token = "0x6003868")]
	[Address(RVA = "0xDEC3A8", Offset = "0xDEC3A8", VA = "0xDEC3A8", Slot = "22")]
	public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
	{
	}

	[Token(Token = "0x6003869")]
	[Address(RVA = "0xDEC420", Offset = "0xDEC420", VA = "0xDEC420", Slot = "23")]
	internal override int GetDeepHashCode()
	{
		return default;
	}

	[Token(Token = "0x600386A")]
	[Address(RVA = "0xDEC49C", Offset = "0xDEC49C", VA = "0xDEC49C")]
	public new static JProperty Load(JsonReader reader)
	{
		return null;
	}
}
