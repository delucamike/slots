using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B0")]
public class FetchAllPlayerStatesRequest : BaseRequest<FetchAllPlayerStatesRequest>
{
	[Token(Token = "0x4002532")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	private List<State> _responseStateList;

	[Token(Token = "0x17000390")]
	public List<State> ResponseStateList
	{
		[Token(Token = "0x600264E")]
		[Address(RVA = "0xA0F968", Offset = "0xA0F968", VA = "0xA0F968")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600264D")]
	[Address(RVA = "0xA0F918", Offset = "0xA0F918", VA = "0xA0F918")]
	public FetchAllPlayerStatesRequest()
	{
	}

	[Token(Token = "0x600264F")]
	[Address(RVA = "0xA0F970", Offset = "0xA0F970", VA = "0xA0F970")]
	public void SetupRequest([Optional] string targetMirrorID)
	{
	}

	[Token(Token = "0x6002650")]
	[Address(RVA = "0xA0FA3C", Offset = "0xA0FA3C", VA = "0xA0FA3C")]
	private string GetRequestUrl([Optional] string targetMirrorID)
	{
		return null;
	}

	[Token(Token = "0x6002651")]
	[Address(RVA = "0xA0FC4C", Offset = "0xA0FC4C", VA = "0xA0FC4C", Slot = "21")]
	public override void PendingUpdate()
	{
	}

	[Token(Token = "0x6002652")]
	[Address(RVA = "0xA0FD10", Offset = "0xA0FD10", VA = "0xA0FD10", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
