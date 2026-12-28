using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006A1")]
public class GetMessagesRequest : BaseRequest<GetMessagesRequest>
{
	[Token(Token = "0x4002512")]
	[FieldOffset(Offset = "0xC0")]
	private MessageGetResponse _messagesResponse;

	[Token(Token = "0x17000372")]
	[field: Token(Token = "0x4002513")]
	[field: FieldOffset(Offset = "0xC8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84616C", Offset = "0x84616C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84616C", Offset = "0x84616C")]
	public string Tag
	{
		[Token(Token = "0x60025DC")]
		[Address(RVA = "0x9A8168", Offset = "0x9A8168", VA = "0x9A8168")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8461A8", Offset = "0x8461A8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60025DD")]
		[Address(RVA = "0x9A8170", Offset = "0x9A8170", VA = "0x9A8170")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8461B8", Offset = "0x8461B8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000373")]
	public List<MessageData> Messages
	{
		[Token(Token = "0x60025DE")]
		[Address(RVA = "0x9A8178", Offset = "0x9A8178", VA = "0x9A8178")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025DB")]
	[Address(RVA = "0x9A8118", Offset = "0x9A8118", VA = "0x9A8118")]
	public GetMessagesRequest()
	{
	}

	[Token(Token = "0x60025DF")]
	[Address(RVA = "0x9A81B0", Offset = "0x9A81B0", VA = "0x9A81B0")]
	public void SetupRequest(int limit, string tag = "", bool includeRead = true, bool useNextPage = false)
	{
	}

	[Token(Token = "0x60025E0")]
	[Address(RVA = "0x9A843C", Offset = "0x9A843C", VA = "0x9A843C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
