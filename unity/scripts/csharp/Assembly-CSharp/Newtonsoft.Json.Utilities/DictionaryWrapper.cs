using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000955")]
[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x85A300", Offset = "0x85A300")]
internal class DictionaryWrapper<TKey, TValue> : IDictionary<TKey, TValue>, IWrappedDictionary, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection
{
	[Token(Token = "0x2000956")]
	private struct DictionaryEnumerator<TEnumeratorKey, TEnumeratorValue> : IDictionaryEnumerator, IEnumerator
	{
		[Token(Token = "0x4002E94")]
		[FieldOffset(Offset = "0x0")]
		private readonly IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> _e;

		[Token(Token = "0x170007A0")]
		public DictionaryEntry Entry
		{
			[Token(Token = "0x6003C75")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x170007A1")]
		public object Key
		{
			[Token(Token = "0x6003C76")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170007A2")]
		public object Value
		{
			[Token(Token = "0x6003C77")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170007A3")]
		public object Current
		{
			[Token(Token = "0x6003C78")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6003C74")]
		public DictionaryEnumerator(IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> e)
		{
		}

		[Token(Token = "0x6003C79")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6003C7A")]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002E90")]
	[FieldOffset(Offset = "0x0")]
	private readonly IDictionary _dictionary;

	[Token(Token = "0x4002E91")]
	[FieldOffset(Offset = "0x0")]
	private readonly IDictionary<TKey, TValue> _genericDictionary;

	[Token(Token = "0x4002E92")]
	[FieldOffset(Offset = "0x0")]
	private object _syncRoot;

	[Token(Token = "0x4002E93")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A338", Offset = "0x85A338")]
	private static Func<DictionaryEntry, KeyValuePair<TKey, TValue>> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x17000794")]
	private bool System_002ECollections_002EIDictionary_002EIsFixedSize
	{
		[Token(Token = "0x6003C69")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000795")]
	private ICollection System_002ECollections_002EIDictionary_002EKeys
	{
		[Token(Token = "0x6003C6A")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000796")]
	private ICollection System_002ECollections_002EIDictionary_002EValues
	{
		[Token(Token = "0x6003C6C")]
		get
		{
			return null;
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x17000797")]
	[Token(Token = "0x6003C6D")]
	private object System_002ECollections_002EIDictionary_002Eget_Item(object key)
	{
		return null;
	}

	[Token(Token = "0x6003C6E")]
	private void System_002ECollections_002EIDictionary_002Eset_Item(object key, object value)
	{
	}

	[Token(Token = "0x17000798")]
	private bool System_002ECollections_002EICollection_002EIsSynchronized
	{
		[Token(Token = "0x6003C70")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000799")]
	private object System_002ECollections_002EICollection_002ESyncRoot
	{
		[Token(Token = "0x6003C71")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700079A")]
	public ICollection<TKey> Keys
	{
		[Token(Token = "0x6003C57")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700079B")]
	public ICollection<TValue> Values
	{
		[Token(Token = "0x6003C5A")]
		get
		{
			return null;
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x1700079C")]
	[Token(Token = "0x6003C5B")]
	public TValue get_Item(TKey key)
	{
		//IL_0002: Expected VT, but got Obj
		return (TValue)null;
	}

	[Token(Token = "0x6003C5C")]
	public void set_Item(TKey key, TValue value)
	{
	}

	[Token(Token = "0x1700079D")]
	public int Count
	{
		[Token(Token = "0x6003C61")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700079E")]
	public bool IsReadOnly
	{
		[Token(Token = "0x6003C62")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700079F")]
	public object UnderlyingDictionary
	{
		[Token(Token = "0x6003C72")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003C53")]
	public DictionaryWrapper(IDictionary dictionary)
	{
	}

	[Token(Token = "0x6003C54")]
	public DictionaryWrapper(IDictionary<TKey, TValue> dictionary)
	{
	}

	[Token(Token = "0x6003C55")]
	public void Add(TKey key, TValue value)
	{
	}

	[Token(Token = "0x6003C56")]
	public bool ContainsKey(TKey key)
	{
		return default;
	}

	[Token(Token = "0x6003C58")]
	public bool Remove(TKey key)
	{
		return default;
	}

	[Token(Token = "0x6003C59")]
	public bool TryGetValue(TKey key, out TValue value)
	{
		return default;
	}

	[Token(Token = "0x6003C5D")]
	public void Add(KeyValuePair<TKey, TValue> item)
	{
	}

	[Token(Token = "0x6003C5E")]
	public void Clear()
	{
	}

	[Token(Token = "0x6003C5F")]
	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return default;
	}

	[Token(Token = "0x6003C60")]
	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
	}

	[Token(Token = "0x6003C63")]
	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return default;
	}

	[Token(Token = "0x6003C64")]
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003C65")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003C66")]
	private void System_002ECollections_002EIDictionary_002EAdd(object key, object value)
	{
	}

	[Token(Token = "0x6003C67")]
	private bool System_002ECollections_002EIDictionary_002EContains(object key)
	{
		return default;
	}

	[Token(Token = "0x6003C68")]
	private IDictionaryEnumerator System_002ECollections_002EIDictionary_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003C6B")]
	public void Remove(object key)
	{
	}

	[Token(Token = "0x6003C6F")]
	private void System_002ECollections_002EICollection_002ECopyTo(Array array, int index)
	{
	}

	[Token(Token = "0x6003C73")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A348", Offset = "0x85A348")]
	private static KeyValuePair<TKey, TValue> _003CGetEnumerator_003Em__0(DictionaryEntry de)
	{
		return default;
	}
}
