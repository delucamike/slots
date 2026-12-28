using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000807")]
internal class ConcurrentQueue<T>
{
	[Token(Token = "0x4002925")]
	[FieldOffset(Offset = "0x0")]
	private readonly object queueLock;

	[Token(Token = "0x4002926")]
	[FieldOffset(Offset = "0x0")]
	private Queue<T> queue;

	[Token(Token = "0x17000500")]
	public int Count
	{
		[Token(Token = "0x6002F21")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002F20")]
	public ConcurrentQueue()
	{
	}

	[Token(Token = "0x6002F22")]
	public T Peek()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002F23")]
	public void Enqueue(T obj)
	{
	}

	[Token(Token = "0x6002F24")]
	public T Dequeue()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6002F25")]
	public void Clear()
	{
	}
}
