using System;
using System.Threading;
using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000063")]
internal class DeflateStreamAsyncResult : IAsyncResult
{
	[Token(Token = "0x40000F8")]
	[FieldOffset(Offset = "0x10")]
	public byte[] buffer;

	[Token(Token = "0x40000F9")]
	[FieldOffset(Offset = "0x18")]
	public int offset;

	[Token(Token = "0x40000FA")]
	[FieldOffset(Offset = "0x1C")]
	public int count;

	[Token(Token = "0x40000FB")]
	[FieldOffset(Offset = "0x20")]
	public bool isWrite;

	[Token(Token = "0x40000FC")]
	[FieldOffset(Offset = "0x28")]
	private object m_AsyncState;

	[Token(Token = "0x40000FD")]
	[FieldOffset(Offset = "0x30")]
	private AsyncCallback m_AsyncCallback;

	[Token(Token = "0x40000FE")]
	[FieldOffset(Offset = "0x38")]
	private object m_Result;

	[Token(Token = "0x40000FF")]
	[FieldOffset(Offset = "0x40")]
	internal bool m_CompletedSynchronously;

	[Token(Token = "0x4000100")]
	[FieldOffset(Offset = "0x44")]
	private int m_InvokedCallback;

	[Token(Token = "0x4000101")]
	[FieldOffset(Offset = "0x48")]
	private int m_Completed;

	[Token(Token = "0x4000102")]
	[FieldOffset(Offset = "0x50")]
	private object m_Event;

	[Token(Token = "0x17000062")]
	public object AsyncState
	{
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x19BCB18", Offset = "0x19BCB18", VA = "0x19BCB18", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000063")]
	public WaitHandle AsyncWaitHandle
	{
		[Token(Token = "0x600027C")]
		[Address(RVA = "0x19BC4AC", Offset = "0x19BC4AC", VA = "0x19BC4AC", Slot = "5")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000064")]
	public bool CompletedSynchronously
	{
		[Token(Token = "0x600027D")]
		[Address(RVA = "0x19BCB20", Offset = "0x19BCB20", VA = "0x19BCB20", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000065")]
	public bool IsCompleted
	{
		[Token(Token = "0x600027E")]
		[Address(RVA = "0x19BADC0", Offset = "0x19BADC0", VA = "0x19BADC0", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000066")]
	internal object Result
	{
		[Token(Token = "0x600027F")]
		[Address(RVA = "0x19BB500", Offset = "0x19BB500", VA = "0x19BB500")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600027A")]
	[Address(RVA = "0x19BAD54", Offset = "0x19BAD54", VA = "0x19BAD54")]
	public DeflateStreamAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, byte[] buffer, int offset, int count)
	{
	}

	[Token(Token = "0x6000280")]
	[Address(RVA = "0x19BC5D4", Offset = "0x19BC5D4", VA = "0x19BC5D4")]
	internal void Close()
	{
	}

	[Token(Token = "0x6000281")]
	[Address(RVA = "0x19BADB0", Offset = "0x19BADB0", VA = "0x19BADB0")]
	internal void InvokeCallback(bool completedSynchronously, object result)
	{
	}

	[Token(Token = "0x6000282")]
	[Address(RVA = "0x19BB188", Offset = "0x19BB188", VA = "0x19BB188")]
	internal void InvokeCallback(object result)
	{
	}

	[Token(Token = "0x6000283")]
	[Address(RVA = "0x19BCB28", Offset = "0x19BCB28", VA = "0x19BCB28")]
	private void Complete(bool completedSynchronously, object result)
	{
	}

	[Token(Token = "0x6000284")]
	[Address(RVA = "0x19BCB38", Offset = "0x19BCB38", VA = "0x19BCB38")]
	private void Complete(object result)
	{
	}
}
