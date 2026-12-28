using System.Collections.Specialized;
using System.IO;
using Il2CppDummyDll;

namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000015")]
internal class Oid
{
	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x0")]
	private static StringDictionary oidDictionary;

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x17B572C", Offset = "0x17B572C", VA = "0x17B572C")]
	public string GetOidName(string inOidStr)
	{
		return null;
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x17B7190", Offset = "0x17B7190", VA = "0x17B7190")]
	public string Decode(byte[] data)
	{
		return null;
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x17B724C", Offset = "0x17B724C", VA = "0x17B724C", Slot = "4")]
	public virtual string Decode(Stream bt)
	{
		return null;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x17B5724", Offset = "0x17B5724", VA = "0x17B5724")]
	public Oid()
	{
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x17B752C", Offset = "0x17B752C", VA = "0x17B752C")]
	protected int DecodeValue(Stream bt, ref ulong v)
	{
		return default;
	}
}
