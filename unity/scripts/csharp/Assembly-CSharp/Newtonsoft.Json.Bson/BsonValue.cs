using Il2CppDummyDll;

namespace Newtonsoft.Json.Bson;

[Token(Token = "0x20008BB")]
internal class BsonValue : BsonToken
{
	[Token(Token = "0x4002C2D")]
	[FieldOffset(Offset = "0x20")]
	private object _value;

	[Token(Token = "0x4002C2E")]
	[FieldOffset(Offset = "0x28")]
	private BsonType _type;

	[Token(Token = "0x1700062D")]
	public object Value
	{
		[Token(Token = "0x600350C")]
		[Address(RVA = "0xE77B58", Offset = "0xE77B58", VA = "0xE77B58")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700062E")]
	public override BsonType Type
	{
		[Token(Token = "0x600350D")]
		[Address(RVA = "0xE77B60", Offset = "0xE77B60", VA = "0xE77B60", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600350B")]
	[Address(RVA = "0xE77AE0", Offset = "0xE77AE0", VA = "0xE77AE0")]
	public BsonValue(object value, BsonType type)
	{
	}
}
