using System;
using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x200000D")]
public class JsonWriterSettings
{
	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0x10")]
	private WriteDelegate<DateTime> dateTimeSerializer;

	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0x18")]
	private int maxDepth;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0x20")]
	private string newLine;

	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0x28")]
	private bool prettyPrint;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0x30")]
	private string tab;

	[Token(Token = "0x4000025")]
	[FieldOffset(Offset = "0x38")]
	private string typeHintName;

	[Token(Token = "0x4000026")]
	[FieldOffset(Offset = "0x40")]
	private bool useXmlSerializationAttributes;

	[Token(Token = "0x17000004")]
	public virtual string TypeHintName
	{
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x17ACC04", Offset = "0x17ACC04", VA = "0x17ACC04", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000005")]
	public virtual bool PrettyPrint
	{
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x17ACC0C", Offset = "0x17ACC0C", VA = "0x17ACC0C", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000006")]
	public virtual string Tab
	{
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x17ACC14", Offset = "0x17ACC14", VA = "0x17ACC14", Slot = "6")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000007")]
	public virtual string NewLine
	{
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x17ACC1C", Offset = "0x17ACC1C", VA = "0x17ACC1C", Slot = "7")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000008")]
	public virtual int MaxDepth
	{
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x17ACC24", Offset = "0x17ACC24", VA = "0x17ACC24", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000009")]
	public virtual bool UseXmlSerializationAttributes
	{
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x17ACC2C", Offset = "0x17ACC2C", VA = "0x17ACC2C", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000A")]
	public virtual WriteDelegate<DateTime> DateTimeSerializer
	{
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x17ACC34", Offset = "0x17ACC34", VA = "0x17ACC34", Slot = "10")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x17A8558", Offset = "0x17A8558", VA = "0x17A8558")]
	public JsonWriterSettings()
	{
	}
}
