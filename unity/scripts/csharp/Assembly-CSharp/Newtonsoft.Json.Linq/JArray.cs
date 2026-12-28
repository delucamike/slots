using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008F2")]
[Attribute(Name = "DefaultMemberAttribute", RVA = "0x8568DC", Offset = "0x8568DC")]
public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
{
	[Token(Token = "0x4002D21")]
	[FieldOffset(Offset = "0x48")]
	private IList<JToken> _values;

	[Token(Token = "0x170006B0")]
	private bool System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002EIsReadOnly
	{
		[Token(Token = "0x60037B9")]
		[Address(RVA = "0xE9D024", Offset = "0xE9D024", VA = "0xE9D024", Slot = "30")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006B1")]
	protected override IList<JToken> ChildrenTokens
	{
		[Token(Token = "0x60037A5")]
		[Address(RVA = "0xE9C2C8", Offset = "0xE9C2C8", VA = "0xE9C2C8", Slot = "51")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006B2")]
	public override JTokenType Type
	{
		[Token(Token = "0x60037A6")]
		[Address(RVA = "0xE9C2D0", Offset = "0xE9C2D0", VA = "0xE9C2D0", Slot = "13")]
		get
		{
			return default;
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006B3")]
	[Token(Token = "0x60037AE")]
	[Address(RVA = "0xE9CC3C", Offset = "0xE9CC3C", VA = "0xE9CC3C", Slot = "15")]
	public override JToken get_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x60037AF")]
	[Address(RVA = "0xE9CDE8", Offset = "0xE9CDE8", VA = "0xE9CDE8", Slot = "16")]
	public override void set_Item(object key, JToken value)
	{
	}

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006B4")]
	[Token(Token = "0x60037B0")]
	[Address(RVA = "0xE9CF9C", Offset = "0xE9CF9C", VA = "0xE9CF9C", Slot = "27")]
	public JToken get_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x60037B1")]
	[Address(RVA = "0xE9CFAC", Offset = "0xE9CFAC", VA = "0xE9CFAC", Slot = "28")]
	public void set_Item(int index, JToken value)
	{
	}

	[Token(Token = "0x60037A1")]
	[Address(RVA = "0xE9C140", Offset = "0xE9C140", VA = "0xE9C140")]
	public JArray()
	{
	}

	[Token(Token = "0x60037A2")]
	[Address(RVA = "0xE9C1B0", Offset = "0xE9C1B0", VA = "0xE9C1B0")]
	public JArray(JArray other)
	{
	}

	[Token(Token = "0x60037A3")]
	[Address(RVA = "0xE9C230", Offset = "0xE9C230", VA = "0xE9C230")]
	public JArray(params object[] content)
	{
	}

	[Token(Token = "0x60037A4")]
	[Address(RVA = "0xE9C234", Offset = "0xE9C234", VA = "0xE9C234")]
	public JArray(object content)
	{
	}

	[Token(Token = "0x60037A7")]
	[Address(RVA = "0xE9C2D8", Offset = "0xE9C2D8", VA = "0xE9C2D8", Slot = "12")]
	internal override bool DeepEquals(JToken node)
	{
		return default;
	}

	[Token(Token = "0x60037A8")]
	[Address(RVA = "0xE9C37C", Offset = "0xE9C37C", VA = "0xE9C37C", Slot = "11")]
	internal override JToken CloneToken()
	{
		return null;
	}

	[Token(Token = "0x60037A9")]
	[Address(RVA = "0xE9C3DC", Offset = "0xE9C3DC", VA = "0xE9C3DC")]
	public new static JArray Load(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x60037AA")]
	[Address(RVA = "0xE9C664", Offset = "0xE9C664", VA = "0xE9C664")]
	public new static JArray Parse(string json)
	{
		return null;
	}

	[Token(Token = "0x60037AB")]
	[Address(RVA = "0xE9C6E4", Offset = "0xE9C6E4", VA = "0xE9C6E4")]
	public new static JArray FromObject(object o)
	{
		return null;
	}

	[Token(Token = "0x60037AC")]
	[Address(RVA = "0xE9C744", Offset = "0xE9C744", VA = "0xE9C744")]
	public new static JArray FromObject(object o, JsonSerializer jsonSerializer)
	{
		return null;
	}

	[Token(Token = "0x60037AD")]
	[Address(RVA = "0xE9C974", Offset = "0xE9C974", VA = "0xE9C974", Slot = "22")]
	public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
	{
	}

	[Token(Token = "0x60037B2")]
	[Address(RVA = "0xE9CFBC", Offset = "0xE9CFBC", VA = "0xE9CFBC", Slot = "24")]
	public int IndexOf(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037B3")]
	[Address(RVA = "0xE9CFC4", Offset = "0xE9CFC4", VA = "0xE9CFC4", Slot = "25")]
	public void Insert(int index, JToken item)
	{
	}

	[Token(Token = "0x60037B4")]
	[Address(RVA = "0xE9CFD4", Offset = "0xE9CFD4", VA = "0xE9CFD4", Slot = "26")]
	public void RemoveAt(int index)
	{
	}

	[Token(Token = "0x60037B5")]
	[Address(RVA = "0xE9CFE4", Offset = "0xE9CFE4", VA = "0xE9CFE4", Slot = "31")]
	public void Add(JToken item)
	{
	}

	[Token(Token = "0x60037B6")]
	[Address(RVA = "0xE9CFF4", Offset = "0xE9CFF4", VA = "0xE9CFF4", Slot = "32")]
	public void Clear()
	{
	}

	[Token(Token = "0x60037B7")]
	[Address(RVA = "0xE9D004", Offset = "0xE9D004", VA = "0xE9D004", Slot = "33")]
	public bool Contains(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037B8")]
	[Address(RVA = "0xE9D014", Offset = "0xE9D014", VA = "0xE9D014", Slot = "34")]
	private void System_002ECollections_002EGeneric_002EICollection_003CNewtonsoft_002EJson_002ELinq_002EJToken_003E_002ECopyTo(JToken[] array, int arrayIndex)
	{
	}

	[Token(Token = "0x60037BA")]
	[Address(RVA = "0xE9D02C", Offset = "0xE9D02C", VA = "0xE9D02C", Slot = "35")]
	public bool Remove(JToken item)
	{
		return default;
	}

	[Token(Token = "0x60037BB")]
	[Address(RVA = "0xE9D03C", Offset = "0xE9D03C", VA = "0xE9D03C", Slot = "23")]
	internal override int GetDeepHashCode()
	{
		return default;
	}
}
