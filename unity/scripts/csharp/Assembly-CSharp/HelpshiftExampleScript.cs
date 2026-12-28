using System.Collections.Generic;
using Helpshift;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200083E")]
public class HelpshiftExampleScript : MonoBehaviour
{
	[Token(Token = "0x4002A19")]
	[FieldOffset(Offset = "0x18")]
	private HelpshiftSdk _support;

	[Token(Token = "0x60030BF")]
	[Address(RVA = "0x9BBA64", Offset = "0x9BBA64", VA = "0x9BBA64")]
	public HelpshiftExampleScript()
	{
	}

	[Token(Token = "0x60030C0")]
	[Address(RVA = "0x9BBA6C", Offset = "0x9BBA6C", VA = "0x9BBA6C")]
	public void updateMetaData(string nothing)
	{
	}

	[Token(Token = "0x60030C1")]
	[Address(RVA = "0x9BBBF4", Offset = "0x9BBBF4", VA = "0x9BBBF4")]
	public void helpshiftSessionBegan(string message)
	{
	}

	[Token(Token = "0x60030C2")]
	[Address(RVA = "0x9BBC64", Offset = "0x9BBC64", VA = "0x9BBC64")]
	public void helpshiftSessionEnded(string message)
	{
	}

	[Token(Token = "0x60030C3")]
	[Address(RVA = "0x9BBCD4", Offset = "0x9BBCD4", VA = "0x9BBCD4")]
	public void alertToRateAppAction(string result)
	{
	}

	[Token(Token = "0x60030C4")]
	[Address(RVA = "0x9BBD84", Offset = "0x9BBD84", VA = "0x9BBD84")]
	public void didReceiveNotificationCount(string count)
	{
	}

	[Token(Token = "0x60030C5")]
	[Address(RVA = "0x9BBE34", Offset = "0x9BBE34", VA = "0x9BBE34")]
	public void didReceiveInAppNotificationCount(string count)
	{
	}

	[Token(Token = "0x60030C6")]
	[Address(RVA = "0x9BBEE4", Offset = "0x9BBEE4", VA = "0x9BBEE4")]
	public void conversationEnded()
	{
	}

	[Token(Token = "0x60030C7")]
	[Address(RVA = "0x9BBF54", Offset = "0x9BBF54", VA = "0x9BBF54")]
	public void didReceiveUnreadMessagesCount(string count)
	{
	}

	[Token(Token = "0x60030C8")]
	[Address(RVA = "0x9BC004", Offset = "0x9BC004", VA = "0x9BC004")]
	public void didCheckIfConversationActive(string active)
	{
	}

	[Token(Token = "0x60030C9")]
	[Address(RVA = "0x9BC0B4", Offset = "0x9BC0B4", VA = "0x9BC0B4")]
	public void displayAttachmentFile(string path)
	{
	}

	[Token(Token = "0x60030CA")]
	[Address(RVA = "0x9BC1BC", Offset = "0x9BC1BC", VA = "0x9BC1BC")]
	public void newConversationStarted(string message)
	{
	}

	[Token(Token = "0x60030CB")]
	[Address(RVA = "0x9BC22C", Offset = "0x9BC22C", VA = "0x9BC22C")]
	public void userRepliedToConversation(string newMessage)
	{
	}

	[Token(Token = "0x60030CC")]
	[Address(RVA = "0x9BC29C", Offset = "0x9BC29C", VA = "0x9BC29C")]
	public void userCompletedCustomerSatisfactionSurvey(string json)
	{
	}

	[Token(Token = "0x60030CD")]
	[Address(RVA = "0x9BC3DC", Offset = "0x9BC3DC", VA = "0x9BC3DC")]
	public void authenticationFailed(string serializedJSONUserData)
	{
	}

	[Token(Token = "0x60030CE")]
	[Address(RVA = "0x9BC6E4", Offset = "0x9BC6E4", VA = "0x9BC6E4")]
	private void Awake()
	{
	}

	[Token(Token = "0x60030CF")]
	[Address(RVA = "0x9BCA7C", Offset = "0x9BCA7C", VA = "0x9BCA7C")]
	private void Start()
	{
	}

	[Token(Token = "0x60030D0")]
	[Address(RVA = "0x9BCAB8", Offset = "0x9BCAB8", VA = "0x9BCAB8")]
	public void onShowFAQsClick()
	{
	}

	[Token(Token = "0x60030D1")]
	[Address(RVA = "0x9BCB40", Offset = "0x9BCB40", VA = "0x9BCB40")]
	public void onCustomContactUsClick()
	{
	}

	[Token(Token = "0x60030D2")]
	[Address(RVA = "0x9BCBF4", Offset = "0x9BCBF4", VA = "0x9BCBF4")]
	protected Dictionary<string, object>[] getDynamicFlows()
	{
		return null;
	}

	[Token(Token = "0x60030D3")]
	[Address(RVA = "0x9BD2F8", Offset = "0x9BD2F8", VA = "0x9BD2F8")]
	public void onShowDynamicClick()
	{
	}

	[Token(Token = "0x60030D4")]
	[Address(RVA = "0x9BD35C", Offset = "0x9BD35C", VA = "0x9BD35C")]
	public void onShowConversationClick()
	{
	}

	[Token(Token = "0x60030D5")]
	[Address(RVA = "0x9BD654", Offset = "0x9BD654", VA = "0x9BD654")]
	public void onShowFAQSectionClick()
	{
	}

	[Token(Token = "0x60030D6")]
	[Address(RVA = "0x9BD83C", Offset = "0x9BD83C", VA = "0x9BD83C")]
	public void onShowFAQClick()
	{
	}

	[Token(Token = "0x60030D7")]
	[Address(RVA = "0x9BDA24", Offset = "0x9BDA24", VA = "0x9BDA24")]
	public void onShowReviewReminderClick()
	{
	}

	[Token(Token = "0x60030D8")]
	[Address(RVA = "0x9BDA7C", Offset = "0x9BDA7C", VA = "0x9BDA7C")]
	public void onCampaignsTabClick()
	{
	}

	[Token(Token = "0x60030D9")]
	[Address(RVA = "0x9BD3EC", Offset = "0x9BD3EC", VA = "0x9BD3EC")]
	private Dictionary<string, object> getApiConfig()
	{
		return null;
	}

	[Token(Token = "0x60030DA")]
	[Address(RVA = "0x9BC7A4", Offset = "0x9BC7A4", VA = "0x9BC7A4")]
	private Dictionary<string, object> getInstallConfig()
	{
		return null;
	}
}
