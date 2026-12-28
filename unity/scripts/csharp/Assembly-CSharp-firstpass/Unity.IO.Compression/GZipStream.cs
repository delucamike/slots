using System;
using System.IO;
using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x200006C")]
public class GZipStream : Stream
{
	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x18")]
	private DeflateStream deflateStream;

	[Token(Token = "0x1700006D")]
	public override bool CanRead
	{
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0x19BF210", Offset = "0x19BF210", VA = "0x19BF210", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006E")]
	public override bool CanWrite
	{
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x19BF22C", Offset = "0x19BF22C", VA = "0x19BF22C", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006F")]
	public override bool CanSeek
	{
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x19BF248", Offset = "0x19BF248", VA = "0x19BF248", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000070")]
	public override long Length
	{
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x19BF264", Offset = "0x19BF264", VA = "0x19BF264", Slot = "10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000071")]
	public override long Position
	{
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x19BF2D8", Offset = "0x19BF2D8", VA = "0x19BF2D8", Slot = "11")]
		get
		{
			return default;
		}
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x19BF34C", Offset = "0x19BF34C", VA = "0x19BF34C", Slot = "12")]
		set
		{
		}
	}

	[Token(Token = "0x17000072")]
	public Stream BaseStream
	{
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x19BFA58", Offset = "0x19BFA58", VA = "0x19BFA58")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x19BF074", Offset = "0x19BF074", VA = "0x19BF074")]
	public GZipStream(Stream stream, CompressionMode mode)
	{
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x19BF07C", Offset = "0x19BF07C", VA = "0x19BF07C")]
	public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen)
	{
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x19BF134", Offset = "0x19BF134", VA = "0x19BF134")]
	private void SetDeflateStreamFileFormatter(CompressionMode mode)
	{
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x19BF3C0", Offset = "0x19BF3C0", VA = "0x19BF3C0", Slot = "17")]
	public override void Flush()
	{
	}

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x19BF45C", Offset = "0x19BF45C", VA = "0x19BF45C", Slot = "20")]
	public override long Seek(long offset, SeekOrigin origin)
	{
		return default;
	}

	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x19BF4D0", Offset = "0x19BF4D0", VA = "0x19BF4D0", Slot = "21")]
	public override void SetLength(long value)
	{
	}

	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x19BF544", Offset = "0x19BF544", VA = "0x19BF544", Slot = "24")]
	public override IAsyncResult BeginRead(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
	{
		return null;
	}

	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x19BF61C", Offset = "0x19BF61C", VA = "0x19BF61C", Slot = "26")]
	public override int EndRead(IAsyncResult asyncResult)
	{
		return default;
	}

	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x19BF6C4", Offset = "0x19BF6C4", VA = "0x19BF6C4", Slot = "25")]
	public override IAsyncResult BeginWrite(byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState)
	{
		return null;
	}

	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x19BF79C", Offset = "0x19BF79C", VA = "0x19BF79C", Slot = "27")]
	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x19BF844", Offset = "0x19BF844", VA = "0x19BF844", Slot = "18")]
	public override int Read(byte[] array, int offset, int count)
	{
		return default;
	}

	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x19BF908", Offset = "0x19BF908", VA = "0x19BF908", Slot = "22")]
	public override void Write(byte[] array, int offset, int count)
	{
	}

	[Token(Token = "0x60002C7")]
	[Address(RVA = "0x19BF9CC", Offset = "0x19BF9CC", VA = "0x19BF9CC", Slot = "13")]
	protected override void Dispose(bool disposing)
	{
	}
}
