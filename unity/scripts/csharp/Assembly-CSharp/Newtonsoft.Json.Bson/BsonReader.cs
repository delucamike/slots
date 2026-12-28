using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008B5")]
public class BsonReader : JsonReader
{
	[Token(Token = "0x20008B6")]
	private enum BsonReaderState
	{
		[Token(Token = "0x4002C1D")]
		Normal,
		[Token(Token = "0x4002C1E")]
		ReferenceStart,
		[Token(Token = "0x4002C1F")]
		ReferenceRef,
		[Token(Token = "0x4002C20")]
		ReferenceId,
		[Token(Token = "0x4002C21")]
		CodeWScopeStart,
		[Token(Token = "0x4002C22")]
		CodeWScopeCode,
		[Token(Token = "0x4002C23")]
		CodeWScopeScope,
		[Token(Token = "0x4002C24")]
		CodeWScopeScopeObject,
		[Token(Token = "0x4002C25")]
		CodeWScopeScopeEnd
	}

	[Token(Token = "0x20008B7")]
	private class ContainerContext
	{
		[Token(Token = "0x4002C26")]
		[FieldOffset(Offset = "0x10")]
		public readonly BsonType Type;

		[Token(Token = "0x4002C27")]
		[FieldOffset(Offset = "0x14")]
		public int Length;

		[Token(Token = "0x4002C28")]
		[FieldOffset(Offset = "0x18")]
		public int Position;

		[Token(Token = "0x60034FA")]
		[Address(RVA = "0xE767B4", Offset = "0xE767B4", VA = "0xE767B4")]
		public ContainerContext(BsonType type)
		{
		}
	}

	[Token(Token = "0x4002C0D")]
	private const int MaxCharBytesSize = 128;

	[Token(Token = "0x4002C0E")]
	[FieldOffset(Offset = "0x0")]
	private static readonly byte[] _seqRange1;

	[Token(Token = "0x4002C0F")]
	[FieldOffset(Offset = "0x8")]
	private static readonly byte[] _seqRange2;

	[Token(Token = "0x4002C10")]
	[FieldOffset(Offset = "0x10")]
	private static readonly byte[] _seqRange3;

	[Token(Token = "0x4002C11")]
	[FieldOffset(Offset = "0x18")]
	private static readonly byte[] _seqRange4;

	[Token(Token = "0x4002C12")]
	[FieldOffset(Offset = "0x48")]
	private readonly BinaryReader _reader;

	[Token(Token = "0x4002C13")]
	[FieldOffset(Offset = "0x50")]
	private readonly List<ContainerContext> _stack;

	[Token(Token = "0x4002C14")]
	[FieldOffset(Offset = "0x58")]
	private byte[] _byteBuffer;

	[Token(Token = "0x4002C15")]
	[FieldOffset(Offset = "0x60")]
	private char[] _charBuffer;

	[Token(Token = "0x4002C16")]
	[FieldOffset(Offset = "0x68")]
	private BsonType _currentElementType;

	[Token(Token = "0x4002C17")]
	[FieldOffset(Offset = "0x6C")]
	private BsonReaderState _bsonReaderState;

	[Token(Token = "0x4002C18")]
	[FieldOffset(Offset = "0x70")]
	private ContainerContext _currentContext;

	[Token(Token = "0x4002C19")]
	[FieldOffset(Offset = "0x78")]
	private bool _readRootValueAsArray;

	[Token(Token = "0x4002C1A")]
	[FieldOffset(Offset = "0x79")]
	private bool _jsonNet35BinaryCompatibility;

	[Token(Token = "0x4002C1B")]
	[FieldOffset(Offset = "0x7C")]
	private DateTimeKind _dateTimeKindHandling;

	[Token(Token = "0x17000625")]
	public bool JsonNet35BinaryCompatibility
	{
		[Token(Token = "0x60034D8")]
		[Address(RVA = "0xE74E58", Offset = "0xE74E58", VA = "0xE74E58")]
		get
		{
			return default;
		}
		[Token(Token = "0x60034D9")]
		[Address(RVA = "0xE74E60", Offset = "0xE74E60", VA = "0xE74E60")]
		set
		{
		}
	}

	[Token(Token = "0x17000626")]
	public bool ReadRootValueAsArray
	{
		[Token(Token = "0x60034DA")]
		[Address(RVA = "0xE74E6C", Offset = "0xE74E6C", VA = "0xE74E6C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60034DB")]
		[Address(RVA = "0xE74E74", Offset = "0xE74E74", VA = "0xE74E74")]
		set
		{
		}
	}

	[Token(Token = "0x17000627")]
	public DateTimeKind DateTimeKindHandling
	{
		[Token(Token = "0x60034DC")]
		[Address(RVA = "0xE74E80", Offset = "0xE74E80", VA = "0xE74E80")]
		get
		{
			return default;
		}
		[Token(Token = "0x60034DD")]
		[Address(RVA = "0xE74E88", Offset = "0xE74E88", VA = "0xE74E88")]
		set
		{
		}
	}

	[Token(Token = "0x60034D6")]
	[Address(RVA = "0xE74CEC", Offset = "0xE74CEC", VA = "0xE74CEC")]
	public BsonReader(Stream stream)
	{
	}

	[Token(Token = "0x60034D7")]
	[Address(RVA = "0xE74CF8", Offset = "0xE74CF8", VA = "0xE74CF8")]
	public BsonReader(Stream stream, bool readRootValueAsArray, DateTimeKind dateTimeKindHandling)
	{
	}

	[Token(Token = "0x60034DE")]
	[Address(RVA = "0xE74E90", Offset = "0xE74E90", VA = "0xE74E90")]
	private string ReadElement()
	{
		return null;
	}

	[Token(Token = "0x60034DF")]
	[Address(RVA = "0xE751F8", Offset = "0xE751F8", VA = "0xE751F8", Slot = "12")]
	public override byte[] ReadAsBytes()
	{
		return null;
	}

	[Token(Token = "0x60034E0")]
	[Address(RVA = "0xE7547C", Offset = "0xE7547C", VA = "0xE7547C")]
	private bool IsWrappedInTypeObject()
	{
		return default;
	}

	[Token(Token = "0x60034E1")]
	[Address(RVA = "0xE75790", Offset = "0xE75790", VA = "0xE75790", Slot = "13")]
	public override decimal? ReadAsDecimal()
	{
		return null;
	}

	[Token(Token = "0x60034E2")]
	[Address(RVA = "0xE75ABC", Offset = "0xE75ABC", VA = "0xE75ABC", Slot = "14")]
	public override DateTimeOffset? ReadAsDateTimeOffset()
	{
		return null;
	}

	[Token(Token = "0x60034E3")]
	[Address(RVA = "0xE75E00", Offset = "0xE75E00", VA = "0xE75E00", Slot = "11")]
	public override bool Read()
	{
		return default;
	}

	[Token(Token = "0x60034E4")]
	[Address(RVA = "0xE766AC", Offset = "0xE766AC", VA = "0xE766AC", Slot = "17")]
	public override void Close()
	{
	}

	[Token(Token = "0x60034E5")]
	[Address(RVA = "0xE764A4", Offset = "0xE764A4", VA = "0xE764A4")]
	private bool ReadCodeWScope()
	{
		return default;
	}

	[Token(Token = "0x60034E6")]
	[Address(RVA = "0xE7627C", Offset = "0xE7627C", VA = "0xE7627C")]
	private bool ReadReference()
	{
		return default;
	}

	[Token(Token = "0x60034E7")]
	[Address(RVA = "0xE7603C", Offset = "0xE7603C", VA = "0xE7603C")]
	private bool ReadNormal()
	{
		return default;
	}

	[Token(Token = "0x60034E8")]
	[Address(RVA = "0xE76DC8", Offset = "0xE76DC8", VA = "0xE76DC8")]
	private void PopContext()
	{
	}

	[Token(Token = "0x60034E9")]
	[Address(RVA = "0xE767E0", Offset = "0xE767E0", VA = "0xE767E0")]
	private void PushContext(ContainerContext newContext)
	{
	}

	[Token(Token = "0x60034EA")]
	[Address(RVA = "0xE76D8C", Offset = "0xE76D8C", VA = "0xE76D8C")]
	private byte ReadByte()
	{
		return default;
	}

	[Token(Token = "0x60034EB")]
	[Address(RVA = "0xE76894", Offset = "0xE76894", VA = "0xE76894")]
	private void ReadType(BsonType type)
	{
	}

	[Token(Token = "0x60034EC")]
	[Address(RVA = "0xE76F7C", Offset = "0xE76F7C", VA = "0xE76F7C")]
	private byte[] ReadBinary()
	{
		return null;
	}

	[Token(Token = "0x60034ED")]
	[Address(RVA = "0xE74EF8", Offset = "0xE74EF8", VA = "0xE74EF8")]
	private string ReadString()
	{
		return null;
	}

	[Token(Token = "0x60034EE")]
	[Address(RVA = "0xE76738", Offset = "0xE76738", VA = "0xE76738")]
	private string ReadLengthString()
	{
		return null;
	}

	[Token(Token = "0x60034EF")]
	[Address(RVA = "0xE77238", Offset = "0xE77238", VA = "0xE77238")]
	private string GetString(int length)
	{
		return null;
	}

	[Token(Token = "0x60034F0")]
	[Address(RVA = "0xE77198", Offset = "0xE77198", VA = "0xE77198")]
	private int GetLastFullCharStop(int start)
	{
		return default;
	}

	[Token(Token = "0x60034F1")]
	[Address(RVA = "0xE77580", Offset = "0xE77580", VA = "0xE77580")]
	private int BytesInSequence(byte b)
	{
		return default;
	}

	[Token(Token = "0x60034F2")]
	[Address(RVA = "0xE770A4", Offset = "0xE770A4", VA = "0xE770A4")]
	private void EnsureBuffers()
	{
	}

	[Token(Token = "0x60034F3")]
	[Address(RVA = "0xE76F3C", Offset = "0xE76F3C", VA = "0xE76F3C")]
	private double ReadDouble()
	{
		return default;
	}

	[Token(Token = "0x60034F4")]
	[Address(RVA = "0xE766F8", Offset = "0xE766F8", VA = "0xE766F8")]
	private int ReadInt32()
	{
		return default;
	}

	[Token(Token = "0x60034F5")]
	[Address(RVA = "0xE76FD0", Offset = "0xE76FD0", VA = "0xE76FD0")]
	private long ReadInt64()
	{
		return default;
	}

	[Token(Token = "0x60034F6")]
	[Address(RVA = "0xE74EB8", Offset = "0xE74EB8", VA = "0xE74EB8")]
	private BsonType ReadType()
	{
		return default;
	}

	[Token(Token = "0x60034F7")]
	[Address(RVA = "0xE76EF0", Offset = "0xE76EF0", VA = "0xE76EF0")]
	private void MovePosition(int count)
	{
	}

	[Token(Token = "0x60034F8")]
	[Address(RVA = "0xE76854", Offset = "0xE76854", VA = "0xE76854")]
	private byte[] ReadBytes(int count)
	{
		return null;
	}
}
