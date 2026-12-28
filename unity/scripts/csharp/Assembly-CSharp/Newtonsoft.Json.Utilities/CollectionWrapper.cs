using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000950")]
internal class CollectionWrapper<T> : ICollection<T>, IWrappedCollection, IEnumerable<T>, IEnumerable, IList, ICollection
{
	[Token(Token = "0x4002E89")]
	[FieldOffset(Offset = "0x0")]
	private readonly IList _list;

	[Token(Token = "0x4002E8A")]
	[FieldOffset(Offset = "0x0")]
	private readonly ICollection<T> _genericCollection;

	[Token(Token = "0x4002E8B")]
	[FieldOffset(Offset = "0x0")]
	private object _syncRoot;

	[Token(Token = "0x1700078A")]
	private bool System_002ECollections_002EIList_002EIsFixedSize
	{
		[Token(Token = "0x6003C2D")]
		get
		{
			return default;
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x1700078B")]
	[Token(Token = "0x6003C2F")]
	private object System_002ECollections_002EIList_002Eget_Item(int index)
	{
		return null;
	}

	[Token(Token = "0x6003C30")]
	private void System_002ECollections_002EIList_002Eset_Item(int index, object value)
	{
	}

	[Token(Token = "0x1700078C")]
	private bool System_002ECollections_002EICollection_002EIsSynchronized
	{
		[Token(Token = "0x6003C32")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700078D")]
	private object System_002ECollections_002EICollection_002ESyncRoot
	{
		[Token(Token = "0x6003C33")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700078E")]
	public virtual int Count
	{
		[Token(Token = "0x6003C22")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700078F")]
	public virtual bool IsReadOnly
	{
		[Token(Token = "0x6003C23")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000790")]
	public object UnderlyingCollection
	{
		[Token(Token = "0x6003C36")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003C1C")]
	public CollectionWrapper(IList list)
	{
	}

	[Token(Token = "0x6003C1D")]
	public CollectionWrapper(ICollection<T> list)
	{
	}

	[Token(Token = "0x6003C1E")]
	public virtual void Add(T item)
	{
	}

	[Token(Token = "0x6003C1F")]
	public virtual void Clear()
	{
	}

	[Token(Token = "0x6003C20")]
	public virtual bool Contains(T item)
	{
		return default;
	}

	[Token(Token = "0x6003C21")]
	public virtual void CopyTo(T[] array, int arrayIndex)
	{
	}

	[Token(Token = "0x6003C24")]
	public virtual bool Remove(T item)
	{
		return default;
	}

	[Token(Token = "0x6003C25")]
	public virtual IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003C26")]
	public bool IsGenericCollection()
	{
		return default;
	}

	[Token(Token = "0x6003C27")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003C28")]
	private int System_002ECollections_002EIList_002EAdd(object value)
	{
		return default;
	}

	[Token(Token = "0x6003C29")]
	private bool System_002ECollections_002EIList_002EContains(object value)
	{
		return default;
	}

	[Token(Token = "0x6003C2A")]
	private int System_002ECollections_002EIList_002EIndexOf(object value)
	{
		return default;
	}

	[Token(Token = "0x6003C2B")]
	private void System_002ECollections_002EIList_002ERemoveAt(int index)
	{
	}

	[Token(Token = "0x6003C2C")]
	private void System_002ECollections_002EIList_002EInsert(int index, object value)
	{
	}

	[Token(Token = "0x6003C2E")]
	private void System_002ECollections_002EIList_002ERemove(object value)
	{
	}

	[Token(Token = "0x6003C31")]
	private void System_002ECollections_002EICollection_002ECopyTo(Array array, int arrayIndex)
	{
	}

	[Token(Token = "0x6003C34")]
	private static void VerifyValueType(object value)
	{
	}

	[Token(Token = "0x6003C35")]
	private static bool IsCompatibleObject(object value)
	{
		return default;
	}
}
