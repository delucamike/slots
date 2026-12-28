using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008B9")]
internal class BsonObject : BsonToken, IEnumerable<BsonProperty>, IEnumerable
{
	[Token(Token = "0x4002C2B")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<BsonProperty> _children;

	[Token(Token = "0x1700062B")]
	public override BsonType Type
	{
		[Token(Token = "0x6003503")]
		[Address(RVA = "0xE74B64", Offset = "0xE74B64", VA = "0xE74B64", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003501")]
	[Address(RVA = "0xE74994", Offset = "0xE74994", VA = "0xE74994")]
	public BsonObject()
	{
	}

	[Token(Token = "0x6003502")]
	[Address(RVA = "0xE74A0C", Offset = "0xE74A0C", VA = "0xE74A0C")]
	public void Add(string name, BsonToken token)
	{
	}

	[Token(Token = "0x6003504")]
	[Address(RVA = "0xE74B6C", Offset = "0xE74B6C", VA = "0xE74B6C", Slot = "5")]
	public IEnumerator<BsonProperty> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6003505")]
	[Address(RVA = "0xE74BFC", Offset = "0xE74BFC", VA = "0xE74BFC", Slot = "6")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}
}
