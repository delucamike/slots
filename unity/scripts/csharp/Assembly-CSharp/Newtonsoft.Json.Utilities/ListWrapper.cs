using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200095D")]
[Attribute(Name = "DefaultMemberAttribute", RVA = "0x85A418", Offset = "0x85A418")]
internal class ListWrapper<T> : CollectionWrapper<T>, IList<T>, IWrappedList, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
{
	[Token(Token = "0x4002E9A")]
	[FieldOffset(Offset = "0x0")]
	private readonly IList<T> _genericList;

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170007A8")]
	[Token(Token = "0x6003CA1")]
	public T get_Item(int index)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003CA2")]
	public void set_Item(int index, T value)
	{
	}

	[Token(Token = "0x170007A9")]
	public override int Count
	{
		[Token(Token = "0x6003CA7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007AA")]
	public override bool IsReadOnly
	{
		[Token(Token = "0x6003CA8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007AB")]
	public object UnderlyingList
	{
		[Token(Token = "0x6003CAB")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003C9C")]
	public ListWrapper(IList list)
	{
	}

	[Token(Token = "0x6003C9D")]
	public ListWrapper(IList<T> list)
	{
	}

	[Token(Token = "0x6003C9E")]
	public int IndexOf(T item)
	{
		return default;
	}

	[Token(Token = "0x6003C9F")]
	public void Insert(int index, T item)
	{
	}

	[Token(Token = "0x6003CA0")]
	public void RemoveAt(int index)
	{
	}

	[Token(Token = "0x6003CA3")]
	public override void Add(T item)
	{
	}

	[Token(Token = "0x6003CA4")]
	public override void Clear()
	{
	}

	[Token(Token = "0x6003CA5")]
	public override bool Contains(T item)
	{
		return default;
	}

	[Token(Token = "0x6003CA6")]
	public override void CopyTo(T[] array, int arrayIndex)
	{
	}

	[Token(Token = "0x6003CA9")]
	public override bool Remove(T item)
	{
		return default;
	}

	[Token(Token = "0x6003CAA")]
	public override IEnumerator<T> GetEnumerator()
	{
		return null;
	}
}
