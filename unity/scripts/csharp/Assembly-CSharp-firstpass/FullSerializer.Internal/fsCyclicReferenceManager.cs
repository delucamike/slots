using System.Collections.Generic;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200003A")]
public class fsCyclicReferenceManager
{
	[Token(Token = "0x200003B")]
	private class ObjectReferenceEqualityComparator : IEqualityComparer<object>
	{
		[Token(Token = "0x4000065")]
		[FieldOffset(Offset = "0x0")]
		public static readonly IEqualityComparer<object> Instance;

		[Token(Token = "0x600015C")]
		[Address(RVA = "0xD32854", Offset = "0xD32854", VA = "0xD32854")]
		public ObjectReferenceEqualityComparator()
		{
		}

		[Token(Token = "0x600015D")]
		[Address(RVA = "0xD3285C", Offset = "0xD3285C", VA = "0xD3285C", Slot = "4")]
		private bool System_002ECollections_002EGeneric_002EIEqualityComparer_003Cobject_003E_002EEquals(object x, object y)
		{
			return default;
		}

		[Token(Token = "0x600015E")]
		[Address(RVA = "0xD32868", Offset = "0xD32868", VA = "0xD32868", Slot = "5")]
		private int System_002ECollections_002EGeneric_002EIEqualityComparer_003Cobject_003E_002EGetHashCode(object obj)
		{
			return default;
		}
	}

	[Token(Token = "0x4000061")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<object, int> _objectIds;

	[Token(Token = "0x4000062")]
	[FieldOffset(Offset = "0x18")]
	private int _nextId;

	[Token(Token = "0x4000063")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<int, object> _marked;

	[Token(Token = "0x4000064")]
	[FieldOffset(Offset = "0x28")]
	private int _depth;

	[Token(Token = "0x6000154")]
	[Address(RVA = "0xD2971C", Offset = "0xD2971C", VA = "0xD2971C")]
	public fsCyclicReferenceManager()
	{
	}

	[Token(Token = "0x6000155")]
	[Address(RVA = "0xD2BA30", Offset = "0xD2BA30", VA = "0xD2BA30")]
	public void Enter()
	{
	}

	[Token(Token = "0x6000156")]
	[Address(RVA = "0xD2C1EC", Offset = "0xD2C1EC", VA = "0xD2C1EC")]
	public bool Exit()
	{
		return default;
	}

	[Token(Token = "0x6000157")]
	[Address(RVA = "0xD2CE10", Offset = "0xD2CE10", VA = "0xD2CE10")]
	public object GetReferenceObject(int id)
	{
		return null;
	}

	[Token(Token = "0x6000158")]
	[Address(RVA = "0xD2DF84", Offset = "0xD2DF84", VA = "0xD2DF84")]
	public void AddReferenceWithId(int id, object reference)
	{
	}

	[Token(Token = "0x6000159")]
	[Address(RVA = "0xD2BC70", Offset = "0xD2BC70", VA = "0xD2BC70")]
	public int GetReferenceId(object item)
	{
		return default;
	}

	[Token(Token = "0x600015A")]
	[Address(RVA = "0xD2BBF4", Offset = "0xD2BBF4", VA = "0xD2BBF4")]
	public bool IsReference(object item)
	{
		return default;
	}

	[Token(Token = "0x600015B")]
	[Address(RVA = "0xD2BF60", Offset = "0xD2BF60", VA = "0xD2BF60")]
	public void MarkSerialized(object item)
	{
	}
}
