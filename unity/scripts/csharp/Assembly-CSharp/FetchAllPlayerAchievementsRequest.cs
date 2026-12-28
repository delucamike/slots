using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200067E")]
public class FetchAllPlayerAchievementsRequest : BaseRequest<FetchAllPlayerAchievementsRequest>
{
	[Token(Token = "0x40024F3")]
	[FieldOffset(Offset = "0xC0")]
	private string _requestPlayerId;

	[Token(Token = "0x40024F4")]
	[FieldOffset(Offset = "0xC8")]
	private List<PlayerAchievement> _responsePlayerAchievementList;

	[Token(Token = "0x17000354")]
	public string RequestPlayerId
	{
		[Token(Token = "0x6002557")]
		[Address(RVA = "0xA0F22C", Offset = "0xA0F22C", VA = "0xA0F22C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000355")]
	public List<PlayerAchievement> ResponsePlayerAchievementList
	{
		[Token(Token = "0x6002558")]
		[Address(RVA = "0xA0F234", Offset = "0xA0F234", VA = "0xA0F234")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002556")]
	[Address(RVA = "0xA0F1DC", Offset = "0xA0F1DC", VA = "0xA0F1DC")]
	public FetchAllPlayerAchievementsRequest()
	{
	}

	[Token(Token = "0x6002559")]
	[Address(RVA = "0xA0F23C", Offset = "0xA0F23C", VA = "0xA0F23C")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x600255A")]
	[Address(RVA = "0xA0F3A8", Offset = "0xA0F3A8", VA = "0xA0F3A8", Slot = "27")]
	public override bool CanSendRequest()
	{
		return default;
	}

	[Token(Token = "0x600255B")]
	[Address(RVA = "0xA0F424", Offset = "0xA0F424", VA = "0xA0F424", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600255C")]
	[Address(RVA = "0xA0F548", Offset = "0xA0F548", VA = "0xA0F548", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
