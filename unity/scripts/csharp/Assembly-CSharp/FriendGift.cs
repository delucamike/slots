using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20001DD")]
public class FriendGift
{
	[Token(Token = "0x4000A0B")]
	[FieldOffset(Offset = "0x10")]
	public string Message;

	[Token(Token = "0x4000A0C")]
	[FieldOffset(Offset = "0x18")]
	public long Received;

	[Token(Token = "0x4000A0D")]
	[FieldOffset(Offset = "0x20")]
	public string Origin;

	[Token(Token = "0x6000A6E")]
	[Address(RVA = "0x18E5D90", Offset = "0x18E5D90", VA = "0x18E5D90")]
	public FriendGift(MessageData message)
	{
	}

	[Token(Token = "0x6000A6F")]
	[Address(RVA = "0x18E5E78", Offset = "0x18E5E78", VA = "0x18E5E78")]
	public bool IsValidFriendGiftMessage()
	{
		return default;
	}

	[Token(Token = "0x6000A70")]
	[Address(RVA = "0x18E5FF0", Offset = "0x18E5FF0", VA = "0x18E5FF0")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822804", Offset = "0x822804")]
	private bool _003CIsValidFriendGiftMessage_003Em__0(Friend x)
	{
		return default;
	}
}
