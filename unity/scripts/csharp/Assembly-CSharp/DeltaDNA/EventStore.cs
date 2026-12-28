using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x200080D")]
public class EventStore : IDisposable
{
	[Token(Token = "0x400293D")]
	[FieldOffset(Offset = "0x0")]
	private static readonly string PF_KEY_IN_FILE;

	[Token(Token = "0x400293E")]
	[FieldOffset(Offset = "0x8")]
	private static readonly string PF_KEY_OUT_FILE;

	[Token(Token = "0x400293F")]
	[FieldOffset(Offset = "0x10")]
	private static readonly string FILE_A;

	[Token(Token = "0x4002940")]
	[FieldOffset(Offset = "0x18")]
	private static readonly string FILE_B;

	[Token(Token = "0x4002941")]
	[FieldOffset(Offset = "0x20")]
	private static readonly long MAX_FILE_SIZE_BYTES;

	[Token(Token = "0x4002942")]
	[FieldOffset(Offset = "0x10")]
	private bool _initialised;

	[Token(Token = "0x4002943")]
	[FieldOffset(Offset = "0x11")]
	private bool _disposed;

	[Token(Token = "0x4002944")]
	[FieldOffset(Offset = "0x18")]
	private Stream _infs;

	[Token(Token = "0x4002945")]
	[FieldOffset(Offset = "0x20")]
	private Stream _outfs;

	[Token(Token = "0x4002946")]
	[FieldOffset(Offset = "0x28")]
	private static object _lock;

	[Token(Token = "0x17000504")]
	public bool IsInitialised
	{
		[Token(Token = "0x6002F42")]
		[Address(RVA = "0xC78630", Offset = "0xC78630", VA = "0xC78630")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002F41")]
	[Address(RVA = "0xC7851C", Offset = "0xC7851C", VA = "0xC7851C")]
	public EventStore(string dir)
	{
	}

	[Token(Token = "0x6002F43")]
	[Address(RVA = "0xC8494C", Offset = "0xC8494C", VA = "0xC8494C")]
	public bool Push(string obj)
	{
		return default;
	}

	[Token(Token = "0x6002F44")]
	[Address(RVA = "0xC7EE08", Offset = "0xC7EE08", VA = "0xC7EE08")]
	public bool Swap()
	{
		return default;
	}

	[Token(Token = "0x6002F45")]
	[Address(RVA = "0xC7F058", Offset = "0xC7F058", VA = "0xC7F058")]
	public List<string> Read()
	{
		return null;
	}

	[Token(Token = "0x6002F46")]
	[Address(RVA = "0xC7F4B4", Offset = "0xC7F4B4", VA = "0xC7F4B4")]
	public void ClearOut()
	{
	}

	[Token(Token = "0x6002F47")]
	[Address(RVA = "0xC7C44C", Offset = "0xC7C44C", VA = "0xC7C44C")]
	public void ClearAll()
	{
	}

	[Token(Token = "0x6002F48")]
	[Address(RVA = "0xC78EA8", Offset = "0xC78EA8", VA = "0xC78EA8")]
	public void FlushBuffers()
	{
	}

	[Token(Token = "0x6002F49")]
	[Address(RVA = "0xC850F0", Offset = "0xC850F0", VA = "0xC850F0", Slot = "1")]
	~EventStore()
	{
	}

	[Token(Token = "0x6002F4A")]
	[Address(RVA = "0xC79518", Offset = "0xC79518", VA = "0xC79518", Slot = "4")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6002F4B")]
	[Address(RVA = "0xC85160", Offset = "0xC85160", VA = "0xC85160", Slot = "5")]
	protected virtual void Dispose(bool disposing)
	{
	}

	[Token(Token = "0x6002F4C")]
	[Address(RVA = "0xC845B0", Offset = "0xC845B0", VA = "0xC845B0")]
	private bool InitialiseFileStreams(string dir)
	{
		return default;
	}

	[Token(Token = "0x6002F4D")]
	[Address(RVA = "0xC84A88", Offset = "0xC84A88", VA = "0xC84A88")]
	public static bool PushEvent(string obj, Stream stream)
	{
		return default;
	}

	[Token(Token = "0x6002F4E")]
	[Address(RVA = "0xC84D68", Offset = "0xC84D68", VA = "0xC84D68")]
	public static void ReadEvents(Stream stream, IList<string> events)
	{
	}

	[Token(Token = "0x6002F4F")]
	[Address(RVA = "0xC84CA0", Offset = "0xC84CA0", VA = "0xC84CA0")]
	public static void SwapStreams(ref Stream sin, ref Stream sout)
	{
	}

	[Token(Token = "0x6002F50")]
	[Address(RVA = "0xC85080", Offset = "0xC85080", VA = "0xC85080")]
	public static void ClearStream(Stream stream)
	{
	}
}
