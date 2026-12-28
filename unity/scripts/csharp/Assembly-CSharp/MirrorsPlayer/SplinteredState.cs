using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006ED")]
public class SplinteredState
{
	[Token(Token = "0x20006EE")]
	public class SingleData
	{
		[Token(Token = "0x40025B0")]
		[FieldOffset(Offset = "0x10")]
		public int Version;

		[Token(Token = "0x40025B1")]
		[FieldOffset(Offset = "0x14")]
		public int SchemaVersion;

		[Token(Token = "0x40025B2")]
		[FieldOffset(Offset = "0x18")]
		public Dictionary<string, object> Data;

		[Token(Token = "0x600271F")]
		[Address(RVA = "0xAAA4B4", Offset = "0xAAA4B4", VA = "0xAAA4B4")]
		public SingleData()
		{
		}
	}

	[Token(Token = "0x20006EF")]
	public class BatchedData
	{
		[Token(Token = "0x40025B3")]
		[FieldOffset(Offset = "0x10")]
		public string StateName;

		[Token(Token = "0x40025B4")]
		[FieldOffset(Offset = "0x18")]
		public string ObjectId;

		[Token(Token = "0x40025B5")]
		[FieldOffset(Offset = "0x20")]
		public string Segment;

		[Token(Token = "0x40025B6")]
		[FieldOffset(Offset = "0x28")]
		public int Version;

		[Token(Token = "0x40025B7")]
		[FieldOffset(Offset = "0x2C")]
		public int SchemaVersion;

		[Token(Token = "0x40025B8")]
		[FieldOffset(Offset = "0x30")]
		public Dictionary<string, object> Data;

		[Token(Token = "0x6002720")]
		[Address(RVA = "0xAAA614", Offset = "0xAAA614", VA = "0xAAA614")]
		public BatchedData()
		{
		}
	}

	[Token(Token = "0x40025A7")]
	[FieldOffset(Offset = "0x0")]
	private static SingleData _sData;

	[Token(Token = "0x40025A8")]
	[FieldOffset(Offset = "0x8")]
	private static BatchedData _sBatchedData;

	[Token(Token = "0x40025A9")]
	[FieldOffset(Offset = "0x10")]
	public string UserId;

	[Token(Token = "0x40025AA")]
	[FieldOffset(Offset = "0x18")]
	public string StateName;

	[Token(Token = "0x40025AB")]
	[FieldOffset(Offset = "0x20")]
	public string ObjectId;

	[Token(Token = "0x40025AC")]
	[FieldOffset(Offset = "0x28")]
	public string Segment;

	[Token(Token = "0x40025AD")]
	[FieldOffset(Offset = "0x30")]
	public int Version;

	[Token(Token = "0x40025AE")]
	[FieldOffset(Offset = "0x34")]
	public int SchemaVersion;

	[Token(Token = "0x40025AF")]
	[FieldOffset(Offset = "0x38")]
	public Dictionary<string, object> Data;

	[Token(Token = "0x6002716")]
	[Address(RVA = "0xAAA348", Offset = "0xAAA348", VA = "0xAAA348")]
	public SplinteredState()
	{
	}

	[Token(Token = "0x6002717")]
	[Address(RVA = "0xAAA3F0", Offset = "0xAAA3F0", VA = "0xAAA3F0")]
	public SingleData ConvertToSingleData()
	{
		return null;
	}

	[Token(Token = "0x6002718")]
	[Address(RVA = "0xAAA4BC", Offset = "0xAAA4BC", VA = "0xAAA4BC")]
	public void ResetSingleData()
	{
	}

	[Token(Token = "0x6002719")]
	[Address(RVA = "0xAAA50C", Offset = "0xAAA50C", VA = "0xAAA50C")]
	public BatchedData ConvertBatchData()
	{
		return null;
	}

	[Token(Token = "0x600271A")]
	[Address(RVA = "0xAAA6AC", Offset = "0xAAA6AC", VA = "0xAAA6AC")]
	public void ResetBatchedData()
	{
	}

	[Token(Token = "0x600271B")]
	[Address(RVA = "0xAAA6FC", Offset = "0xAAA6FC", VA = "0xAAA6FC")]
	public static SplinteredState FromJson(string json)
	{
		return null;
	}

	[Token(Token = "0x600271C")]
	[Address(RVA = "0xAAA770", Offset = "0xAAA770", VA = "0xAAA770")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x600271D")]
	[Address(RVA = "0xAAA778", Offset = "0xAAA778", VA = "0xAAA778")]
	public static string ToJson(SplinteredState state)
	{
		return null;
	}

	[Token(Token = "0x600271E")]
	[Address(RVA = "0xAAA7E4", Offset = "0xAAA7E4", VA = "0xAAA7E4", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
