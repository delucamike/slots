using System.IO;
using Il2CppDummyDll;

namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000016")]
internal class RelativeOid : Oid
{
	[Token(Token = "0x6000082")]
	[Address(RVA = "0x17B5820", Offset = "0x17B5820", VA = "0x17B5820")]
	public RelativeOid()
	{
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x17B75E4", Offset = "0x17B75E4", VA = "0x17B75E4", Slot = "4")]
	public override string Decode(Stream bt)
	{
		return null;
	}
}
