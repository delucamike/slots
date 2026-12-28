using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007C6")]
public static class SerializedDictionary
{
	[Serializable]
	[Token(Token = "0x20007C7")]
	public abstract class Data<T> : IComparable where T : IComparable
	{
		[Serializable]
		[Token(Token = "0x20007C8")]
		[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x84B744", Offset = "0x84B744")]
		public abstract class Dictionary<U> : IEnumerable<U>, ISerializationCallbackReceiver, IEnumerable where U : Data<T>, new()
		{
			[Token(Token = "0x4002847")]
			[FieldOffset(Offset = "0x0")]
			[SerializeField]
			[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x84B77C", Offset = "0x84B77C")]
			protected List<U> _list;

			[Token(Token = "0x4002848")]
			[FieldOffset(Offset = "0x0")]
			private Dictionary<T, U> _dictionaryCached;

			[Token(Token = "0x1700049C")]
			protected Dictionary<T, U> _dictionary
			{
				[Token(Token = "0x6002C82")]
				get
				{
					return null;
				}
			}

			// C# has no syntax for parameterized property 'Item'.
			// Its 'property:' attributes below are ignored by the compiler (CS0657).
			[property: Token(Token = "0x1700049D")]
			[Token(Token = "0x6002C84")]
			public U get_Item(T key)
			{
				return null;
			}

			[Token(Token = "0x6002C85")]
			public void set_Item(T key, U value)
			{
			}

			[Token(Token = "0x1700049E")]
			public int Count
			{
				[Token(Token = "0x6002C8A")]
				get
				{
					return default;
				}
			}

			[Token(Token = "0x1700049F")]
			public Dictionary<T, U>.KeyCollection Keys
			{
				[Token(Token = "0x6002C96")]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x170004A0")]
			public Dictionary<T, U>.ValueCollection Values
			{
				[Token(Token = "0x6002C97")]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x6002C81")]
			public Dictionary()
			{
			}

			[Token(Token = "0x6002C83")]
			protected virtual void ListAssign(List<U> distinctList)
			{
			}

			[Token(Token = "0x6002C86")]
			protected virtual U Get(T key)
			{
				return null;
			}

			[Token(Token = "0x6002C87")]
			protected virtual void Set(T key, U value)
			{
			}

			[Token(Token = "0x6002C88")]
			protected virtual void ListAdd(U value)
			{
			}

			[Token(Token = "0x6002C89")]
			protected virtual void ListRemove(U alreadyExistingValue)
			{
			}

			[Token(Token = "0x6002C8B")]
			public bool ContainsKey(T key)
			{
				return default;
			}

			[Token(Token = "0x6002C8C")]
			public virtual void Add(T key)
			{
			}

			[Token(Token = "0x6002C8D")]
			public virtual U GetOrAdd(T key)
			{
				return null;
			}

			[Token(Token = "0x6002C8E")]
			public virtual bool Remove(T key)
			{
				return default;
			}

			[Token(Token = "0x6002C8F")]
			public bool TryGetValue(T key, out U value)
			{
				return default;
			}

			[Token(Token = "0x6002C90")]
			public virtual void Clear()
			{
			}

			[Token(Token = "0x6002C91")]
			protected virtual void ListClear()
			{
			}

			[Token(Token = "0x6002C92")]
			public IEnumerator<U> GetEnumerator()
			{
				return null;
			}

			[Token(Token = "0x6002C93")]
			private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
			{
				return null;
			}

			[Token(Token = "0x6002C94")]
			public virtual void OnBeforeSerialize()
			{
			}

			[Token(Token = "0x6002C95")]
			public virtual void OnAfterDeserialize()
			{
			}

			[Token(Token = "0x6002C98")]
			public X Clone<X>() where X : Dictionary<U>, new()
			{
				return null;
			}
		}

		[Token(Token = "0x4002846")]
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x84B6F8", Offset = "0x84B6F8")]
		private T _key;

		[Token(Token = "0x1700049B")]
		public T Key
		{
			[Token(Token = "0x6002C7F")]
			get
			{
				//IL_0002: Expected VT, but got Obj
				return (T)null;
			}
		}

		[Token(Token = "0x6002C7E")]
		protected Data()
		{
		}

		[Token(Token = "0x6002C80")]
		public int CompareTo(object obj)
		{
			return default;
		}
	}

	[Token(Token = "0x20007C9")]
	public abstract class Data<T, U> : Data<T> where T : IComparable
	{
		[Token(Token = "0x4002849")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x84B7C8", Offset = "0x84B7C8")]
		public U Value;

		[Token(Token = "0x6002C99")]
		protected Data()
		{
		}
	}
}
