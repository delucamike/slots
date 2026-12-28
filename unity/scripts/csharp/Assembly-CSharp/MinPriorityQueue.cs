using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20007B8")]
public class MinPriorityQueue<TValue, TPriority> where TValue : class where TPriority : IComparable<TPriority>
{
	[Token(Token = "0x20007B9")]
	private class Node : IComparable<Node>
	{
		[Token(Token = "0x4002829")]
		[FieldOffset(Offset = "0x0")]
		public TValue Value;

		[Token(Token = "0x400282A")]
		[FieldOffset(Offset = "0x0")]
		public TPriority Priority;

		[Token(Token = "0x400282B")]
		[FieldOffset(Offset = "0x0")]
		public int Order;

		[Token(Token = "0x6002C60")]
		public Node()
		{
		}

		[Token(Token = "0x6002C61")]
		public int CompareTo(Node other)
		{
			return default;
		}
	}

	[Token(Token = "0x4002826")]
	[FieldOffset(Offset = "0x0")]
	private int _nextArrivalOrder;

	[Token(Token = "0x4002827")]
	[FieldOffset(Offset = "0x0")]
	private bool _isFrozen;

	[Token(Token = "0x4002828")]
	[FieldOffset(Offset = "0x0")]
	private List<Node> _minHeap;

	[Token(Token = "0x17000492")]
	public bool IsFrozen
	{
		[Token(Token = "0x6002C50")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002C51")]
		set
		{
		}
	}

	[Token(Token = "0x17000493")]
	public int Count
	{
		[Token(Token = "0x6002C52")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002C4F")]
	public MinPriorityQueue()
	{
	}

	[Token(Token = "0x6002C53")]
	public void Enqueue(TValue value, TPriority priority)
	{
	}

	[Token(Token = "0x6002C54")]
	public bool Contains(TValue value)
	{
		return default;
	}

	[Token(Token = "0x6002C55")]
	public TValue RemoveElement(TValue value)
	{
		return null;
	}

	[Token(Token = "0x6002C56")]
	public void UpdatePriority(TValue value, TPriority priority)
	{
	}

	[Token(Token = "0x6002C57")]
	public TValue Dequeue()
	{
		return null;
	}

	[Token(Token = "0x6002C58")]
	public TValue Peek()
	{
		return null;
	}

	[Token(Token = "0x6002C59")]
	public TPriority MinPriority()
	{
		//IL_0002: Expected VT, but got Obj
		return (TPriority)null;
	}

	[Token(Token = "0x6002C5A")]
	public TPriority GetPriority(TValue value)
	{
		//IL_0002: Expected VT, but got Obj
		return (TPriority)null;
	}

	[Token(Token = "0x6002C5B")]
	private void DestroyRoot()
	{
	}

	[Token(Token = "0x6002C5C")]
	private void DestroyNode(int pos)
	{
	}

	[Token(Token = "0x6002C5D")]
	private void HeapifyEndToBeginning(int pos)
	{
	}

	[Token(Token = "0x6002C5E")]
	private void HeapifyBeginningToEnd(int pos)
	{
	}

	[Token(Token = "0x6002C5F")]
	private void ExchangePosition(int pos1, int pos2)
	{
	}
}
