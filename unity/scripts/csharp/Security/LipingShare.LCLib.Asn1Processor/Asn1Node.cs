using System.Collections;
using System.IO;
using Il2CppDummyDll;

namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000012")]
internal class Asn1Node : IAsn1Node
{
	[Token(Token = "0x400002A")]
	[FieldOffset(Offset = "0x10")]
	private byte tag;

	[Token(Token = "0x400002B")]
	[FieldOffset(Offset = "0x18")]
	private long dataOffset;

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x20")]
	private long dataLength;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x28")]
	private long lengthFieldBytes;

	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x30")]
	private byte[] data;

	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x38")]
	private ArrayList childNodeList;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x40")]
	private byte unusedBits;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x48")]
	private long deepness;

	[Token(Token = "0x4000032")]
	[FieldOffset(Offset = "0x50")]
	private string path;

	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x58")]
	private Asn1Node parentNode;

	[Token(Token = "0x4000034")]
	[FieldOffset(Offset = "0x60")]
	private bool requireRecalculatePar;

	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x61")]
	private bool isIndefiniteLength;

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x62")]
	private bool parseEncapsulatedData;

	[Token(Token = "0x17000025")]
	public byte Tag
	{
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x17B2EC0", Offset = "0x17B2EC0", VA = "0x17B2EC0", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000026")]
	public byte MaskedTag
	{
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x17B2EC8", Offset = "0x17B2EC8", VA = "0x17B2EC8", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000027")]
	public long ChildNodeCount
	{
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x17B3220", Offset = "0x17B3220", VA = "0x17B3220", Slot = "10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000028")]
	public string TagName
	{
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x17B3668", Offset = "0x17B3668", VA = "0x17B3668", Slot = "12")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000029")]
	public Asn1Node ParentNode
	{
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x17B3D44", Offset = "0x17B3D44", VA = "0x17B3D44", Slot = "13")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700002A")]
	public long DataLength
	{
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x17B6148", Offset = "0x17B6148", VA = "0x17B6148", Slot = "16")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002B")]
	public byte[] Data
	{
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x17B6150", Offset = "0x17B6150", VA = "0x17B6150", Slot = "17")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700002C")]
	public long Deepness
	{
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x17B1EE0", Offset = "0x17B1EE0", VA = "0x17B1EE0", Slot = "18")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002D")]
	protected bool RequireRecalculatePar
	{
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x17B2F54", Offset = "0x17B2F54", VA = "0x17B2F54")]
		set
		{
		}
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x17B1DB0", Offset = "0x17B1DB0", VA = "0x17B1DB0")]
	private Asn1Node(Asn1Node parentNode, long dataOffset)
	{
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x17B1E4C", Offset = "0x17B1E4C", VA = "0x17B1E4C")]
	private void Init()
	{
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x17B1EE8", Offset = "0x17B1EE8", VA = "0x17B1EE8")]
	private string GetHexPrintingStr(Asn1Node startNode, string baseLine, string lStr, int lineLen)
	{
		return null;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x17B28F8", Offset = "0x17B28F8", VA = "0x17B28F8")]
	private string FormatLineString(string lStr, int indent, int lineLen, string msg)
	{
		return null;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x17B2544", Offset = "0x17B2544", VA = "0x17B2544")]
	private string FormatLineHexString(string lStr, int indent, int lineLen, string msg)
	{
		return null;
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x17B2E4C", Offset = "0x17B2E4C", VA = "0x17B2E4C")]
	public Asn1Node()
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x17B2ED4", Offset = "0x17B2ED4", VA = "0x17B2ED4", Slot = "6")]
	public bool LoadData(Stream xdata)
	{
		return default;
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x17B30AC", Offset = "0x17B30AC", VA = "0x17B30AC", Slot = "7")]
	public bool SaveData(Stream xdata)
	{
		return default;
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x17B34C8", Offset = "0x17B34C8", VA = "0x17B34C8", Slot = "8")]
	public void ClearAll()
	{
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x17B3618", Offset = "0x17B3618", VA = "0x17B3618", Slot = "9")]
	public void AddChild(Asn1Node xdata)
	{
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x17B33B4", Offset = "0x17B33B4", VA = "0x17B33B4", Slot = "11")]
	public Asn1Node GetChildNode(int index)
	{
		return null;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x17B3D4C", Offset = "0x17B3D4C", VA = "0x17B3D4C", Slot = "14")]
	public string GetText(Asn1Node startNode, int lineLen)
	{
		return null;
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x17B5C20", Offset = "0x17B5C20", VA = "0x17B5C20", Slot = "15")]
	public string GetDataStr(bool pureHexMode)
	{
		return null;
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x17B304C", Offset = "0x17B304C", VA = "0x17B304C")]
	protected void RecalculateTreePar()
	{
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x17B635C", Offset = "0x17B635C", VA = "0x17B635C")]
	protected static long ResetBranchDataLength(Asn1Node node)
	{
		return default;
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x17B6634", Offset = "0x17B6634", VA = "0x17B6634")]
	protected static void ResetDataLengthFieldWidth(Asn1Node node)
	{
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x17B6480", Offset = "0x17B6480", VA = "0x17B6480")]
	protected void ResetChildNodePar(Asn1Node xNode, long subOffset)
	{
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x17B5A88", Offset = "0x17B5A88", VA = "0x17B5A88")]
	protected string GetListStr(Asn1Node startNode, int lineLen)
	{
		return null;
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x17B227C", Offset = "0x17B227C", VA = "0x17B227C")]
	protected string GetIndentStr(Asn1Node startNode)
	{
		return null;
	}

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x17B6704", Offset = "0x17B6704", VA = "0x17B6704")]
	protected bool GeneralDecode(Stream xdata)
	{
		return default;
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x17B69F4", Offset = "0x17B69F4", VA = "0x17B69F4")]
	protected bool ListDecode(Stream xdata)
	{
		return default;
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0x17B2F60", Offset = "0x17B2F60", VA = "0x17B2F60")]
	protected bool InternalLoadData(Stream xdata)
	{
		return default;
	}
}
