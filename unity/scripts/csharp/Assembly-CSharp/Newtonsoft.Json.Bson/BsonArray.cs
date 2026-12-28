using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008BA")]
internal class BsonArray : BsonToken, IEnumerable<BsonToken>, IEnumerable
{
	[Token(Token = "0x4002C2C")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<BsonToken> _children;

	[Token(Token = "0x1700062C")]
	public override BsonType Type
	{
		[Token(Token = "0x6003508")]
		[Address(RVA = "0xAE6CC0", Offset = "0xAE6CC0", VA = "0xAE6CC0", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003506")]
	[Address(RVA = "0xAE6BCC", Offset = "0xAE6BCC", VA = "0xAE6BCC")]
	public BsonArray()
	{
	}

	[Token(Token = "0x6003507")]
	[Address(RVA = "0xAE6C3C", Offset = "0xAE6C3C", VA = "0xAE6C3C")]
	public void Add(BsonToken token)
	{
	}

	[Token(Token = "0x6003509")]
	[Address(RVA = "0xAE6CC8", Offset = "0xAE6CC8", VA = "0xAE6CC8", Slot = "5")]
	public IEnumerator<BsonToken> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x600350A")]
	[Address(RVA = "0xAE6D58", Offset = "0xAE6D58", VA = "0xAE6D58", Slot = "6")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}
}
