using System;
using System.IO;
using System.Security;
using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000060")]
public class DeflateStream : Stream
{
	[Token(Token = "0x2000061")]
	internal delegate void AsyncWriteDelegate(byte[] array, int offset, int count, bool isAsync);

	[Token(Token = "0x2000062")]
	private enum WorkerType : byte
	{
		[Token(Token = "0x40000F6")]
		Managed,
		[Token(Token = "0x40000F7")]
		Unknown
	}

	[Token(Token = "0x40000E8")]
	internal const int DefaultBufferSize = 8192;

	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x18")]
	private Stream _stream;

	[Token(Token = "0x40000EA")]
	[FieldOffset(Offset = "0x20")]
	private CompressionMode _mode;

	[Token(Token = "0x40000EB")]
	[FieldOffset(Offset = "0x24")]
	private bool _leaveOpen;

	[Token(Token = "0x40000EC")]
	[FieldOffset(Offset = "0x28")]
	private Inflater inflater;

	[Token(Token = "0x40000ED")]
	[FieldOffset(Offset = "0x30")]
	private IDeflater deflater;

	[Token(Token = "0x40000EE")]
	[FieldOffset(Offset = "0x38")]
	private byte[] buffer;

	[Token(Token = "0x40000EF")]
	[FieldOffset(Offset = "0x40")]
	private int asyncOperations;

	[Token(Token = "0x40000F0")]
	[FieldOffset(Offset = "0x48")]
	private readonly AsyncCallback m_CallBack;

	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x50")]
	private readonly AsyncWriteDelegate m_AsyncWriterDelegate;

	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x58")]
	private IFileFormatWriter formatWriter;

	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x60")]
	private bool wroteHeader;

	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x61")]
	private bool wroteBytes;

	[Token(Token = "0x1700005C")]
	public Stream BaseStream
	{
		[Token(Token = "0x6000258")]
		[Address(RVA = "0x19BA168", Offset = "0x19BA168", VA = "0x19BA168")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700005D")]
	public override bool CanRead
	{
		[Token(Token = "0x6000259")]
		[Address(RVA = "0x19BA170", Offset = "0x19BA170", VA = "0x19BA170", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700005E")]
	public override bool CanWrite
	{
		[Token(Token = "0x600025A")]
		[Address(RVA = "0x19BA198", Offset = "0x19BA198", VA = "0x19BA198", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700005F")]
	public override bool CanSeek
	{
		[Token(Token = "0x600025B")]
		[Address(RVA = "0x19BA1C4", Offset = "0x19BA1C4", VA = "0x19BA1C4", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000060")]
	public override long Length
	{
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x19BA1CC", Offset = "0x19BA1CC", VA = "0x19BA1CC", Slot = "10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000061")]
	public override long Position
	{
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x19BA240", Offset = "0x19BA240", VA = "0x19BA240", Slot = "11")]
		get
		{
			return default;
		}
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x19BA2B4", Offset = "0x19BA2B4", VA = "0x19BA2B4", Slot = "12")]
		set
		{
		}
	}

	[Token(Token = "0x6000252")]
	[Address(RVA = "0x19B9CF4", Offset = "0x19B9CF4", VA = "0x19B9CF4")]
	public DeflateStream(Stream stream, CompressionMode mode)
	{
	}

	[Token(Token = "0x6000253")]
	[Address(RVA = "0x19B9CFC", Offset = "0x19B9CFC", VA = "0x19B9CFC")]
	public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen)
	{
	}

	[Token(Token = "0x6000254")]
	[Address(RVA = "0x19BA09C", Offset = "0x19BA09C", VA = "0x19BA09C")]
	private static IDeflater CreateDeflater()
	{
		return null;
	}

	[Token(Token = "0x6000255")]
	[Address(RVA = "0x19BA104", Offset = "0x19BA104", VA = "0x19BA104")]
	[SecuritySafeCritical]
	private static WorkerType GetDeflaterType()
	{
		return default;
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x19BA10C", Offset = "0x19BA10C", VA = "0x19BA10C")]
	internal void SetFileFormatReader(IFileFormatReader reader)
	{
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x19BA15C", Offset = "0x19BA15C", VA = "0x19BA15C")]
	internal void SetFileFormatWriter(IFileFormatWriter writer)
	{
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x19BA328", Offset = "0x19BA328", VA = "0x19BA328", Slot = "17")]
	public override void Flush()
	{
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x19BA3BC", Offset = "0x19BA3BC", VA = "0x19BA3BC", Slot = "20")]
	public override long Seek(long offset, SeekOrigin origin)
	{
		return default;
	}

	[Token(Token = "0x6000261")]
	[Address(RVA = "0x19BA430", Offset = "0x19BA430", VA = "0x19BA430", Slot = "21")]
	public override void SetLength(long value)
	{
	}

	[Token(Token = "0x6000262")]
	[Address(RVA = "0x19BA4A4", Offset = "0x19BA4A4", VA = "0x19BA4A4", Slot = "18")]
	public override int Read(byte[] array, int offset, int count)
	{
		return default;
	}

	[Token(Token = "0x6000263")]
	[Address(RVA = "0x19BA654", Offset = "0x19BA654", VA = "0x19BA654")]
	private void ValidateParameters(byte[] array, int offset, int count)
	{
	}

	[Token(Token = "0x6000264")]
	[Address(RVA = "0x19BA32C", Offset = "0x19BA32C", VA = "0x19BA32C")]
	private void EnsureNotDisposed()
	{
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x19BA5C8", Offset = "0x19BA5C8", VA = "0x19BA5C8")]
	private void EnsureDecompressionMode()
	{
	}

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x19BA9C8", Offset = "0x19BA9C8", VA = "0x19BA9C8")]
	private void EnsureCompressionMode()
	{
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x19BAA58", Offset = "0x19BAA58", VA = "0x19BAA58", Slot = "24")]
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
	{
		return null;
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0x19BADD0", Offset = "0x19BADD0", VA = "0x19BADD0")]
	private void ReadCallback(IAsyncResult baseStreamResult)
	{
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0x19BB18C", Offset = "0x19BB18C", VA = "0x19BB18C", Slot = "26")]
	public override int EndRead(IAsyncResult asyncResult)
	{
		return default;
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x19BB508", Offset = "0x19BB508", VA = "0x19BB508", Slot = "22")]
	public override void Write(byte[] array, int offset, int count)
	{
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x19BB568", Offset = "0x19BB568", VA = "0x19BB568")]
	internal void InternalWrite(byte[] array, int offset, int count, bool isAsync)
	{
	}

	[Token(Token = "0x600026C")]
	[Address(RVA = "0x19BB834", Offset = "0x19BB834", VA = "0x19BB834")]
	private void WriteDeflaterOutput(bool isAsync)
	{
	}

	[Token(Token = "0x600026D")]
	[Address(RVA = "0x19BB9A0", Offset = "0x19BB9A0", VA = "0x19BB9A0")]
	private void DoWrite(byte[] array, int offset, int count, bool isAsync)
	{
	}

	[Token(Token = "0x600026E")]
	[Address(RVA = "0x19BB674", Offset = "0x19BB674", VA = "0x19BB674")]
	private void DoMaintenance(byte[] array, int offset, int count)
	{
	}

	[Token(Token = "0x600026F")]
	[Address(RVA = "0x19BBA64", Offset = "0x19BBA64", VA = "0x19BBA64")]
	private void PurgeBuffers(bool disposing)
	{
	}

	[Token(Token = "0x6000270")]
	[Address(RVA = "0x19BBC7C", Offset = "0x19BBC7C", VA = "0x19BBC7C", Slot = "13")]
	protected override void Dispose(bool disposing)
	{
	}

	[Token(Token = "0x6000271")]
	[Address(RVA = "0x19BBDF4", Offset = "0x19BBDF4", VA = "0x19BBDF4", Slot = "25")]
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
	{
		return null;
	}

	[Token(Token = "0x6000272")]
	[Address(RVA = "0x19BC0FC", Offset = "0x19BC0FC", VA = "0x19BC0FC")]
	private void WriteCallback(IAsyncResult asyncResult)
	{
	}

	[Token(Token = "0x6000273")]
	[Address(RVA = "0x19BC368", Offset = "0x19BC368", VA = "0x19BC368", Slot = "27")]
	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	[Token(Token = "0x6000274")]
	[Address(RVA = "0x19BB328", Offset = "0x19BB328", VA = "0x19BB328")]
	private void CheckEndXxxxLegalStateAndParams(IAsyncResult asyncResult)
	{
	}

	[Token(Token = "0x6000275")]
	[Address(RVA = "0x19BB444", Offset = "0x19BB444", VA = "0x19BB444")]
	private void AwaitAsyncResultCompletion(DeflateStreamAsyncResult asyncResult)
	{
	}
}
