using System.IO;
using Il2CppDummyDll;

namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000013")]
internal class Asn1Parser
{
	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x10")]
	private byte[] rawData;

	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x18")]
	private Asn1Node rootNode;

	[Token(Token = "0x1700002E")]
	public Asn1Node RootNode
	{
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x17B6F14", Offset = "0x17B6F14", VA = "0x17B6F14")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0x17B6D64", Offset = "0x17B6D64", VA = "0x17B6D64")]
	public Asn1Parser()
	{
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0x17B6DC8", Offset = "0x17B6DC8", VA = "0x17B6DC8")]
	public void LoadData(Stream stream)
	{
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x17B6F1C", Offset = "0x17B6F1C", VA = "0x17B6F1C")]
	public static string GetNodeTextHeader(int lineLen)
	{
		return null;
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x17B7020", Offset = "0x17B7020", VA = "0x17B7020", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x17B702C", Offset = "0x17B702C", VA = "0x17B702C")]
	public static string GetNodeText(Asn1Node node, int lineLen)
	{
		return null;
	}
}
