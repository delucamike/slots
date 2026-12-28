using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Helpshift;

[Token(Token = "0x2000842")]
public class HelpshiftSdk
{
	[Token(Token = "0x4002A21")]
	public const string HS_RATE_ALERT_CLOSE = "HS_RATE_ALERT_CLOSE";

	[Token(Token = "0x4002A22")]
	public const string HS_RATE_ALERT_FEEDBACK = "HS_RATE_ALERT_FEEDBACK";

	[Token(Token = "0x4002A23")]
	public const string HS_RATE_ALERT_SUCCESS = "HS_RATE_ALERT_SUCCESS";

	[Token(Token = "0x4002A24")]
	public const string HS_RATE_ALERT_FAIL = "HS_RATE_ALERT_FAIL";

	[Token(Token = "0x4002A25")]
	public const string HSTAGSKEY = "hs-tags";

	[Token(Token = "0x4002A26")]
	public const string HSCUSTOMMETADATAKEY = "hs-custom-metadata";

	[Token(Token = "0x4002A27")]
	public const string UNITY_GAME_OBJECT = "unityGameObject";

	[Token(Token = "0x4002A28")]
	public const string ENABLE_IN_APP_NOTIFICATION = "enableInAppNotification";

	[Token(Token = "0x4002A29")]
	public const string ENABLE_DEFAULT_FALLBACK_LANGUAGE = "enableDefaultFallbackLanguage";

	[Token(Token = "0x4002A2A")]
	public const string ENABLE_LOGGING = "enableLogging";

	[Token(Token = "0x4002A2B")]
	public const string ENABLE_INBOX_POLLING = "enableInboxPolling";

	[Token(Token = "0x4002A2C")]
	public const string ENABLE_AUTOMATIC_THEME_SWITCHING = "enableAutomaticThemeSwitching";

	[Token(Token = "0x4002A2D")]
	public const string DISABLE_ENTRY_EXIT_ANIMATIONS = "disableEntryExitAnimations";

	[Token(Token = "0x4002A2E")]
	public const string HSCUSTOMISSUEFIELDKEY = "hs-custom-issue-field";

	[Token(Token = "0x4002A2F")]
	public const string HSTAGSMATCHINGKEY = "withTagsMatching";

	[Token(Token = "0x4002A30")]
	public const string CONTACT_US_ALWAYS = "always";

	[Token(Token = "0x4002A31")]
	public const string CONTACT_US_NEVER = "never";

	[Token(Token = "0x4002A32")]
	public const string CONTACT_US_AFTER_VIEWING_FAQS = "after_viewing_faqs";

	[Token(Token = "0x4002A33")]
	public const string CONTACT_US_AFTER_MARKING_ANSWER_UNHELPFUL = "after_marking_answer_unhelpful";

	[Token(Token = "0x4002A34")]
	public const string HSUserAcceptedTheSolution = "User accepted the solution";

	[Token(Token = "0x4002A35")]
	public const string HSUserRejectedTheSolution = "User rejected the solution";

	[Token(Token = "0x4002A36")]
	public const string HSUserSentScreenShot = "User sent a screenshot";

	[Token(Token = "0x4002A37")]
	public const string HSUserReviewedTheApp = "User reviewed the app";

	[Token(Token = "0x4002A38")]
	public const string HsFlowTypeDefault = "defaultFlow";

	[Token(Token = "0x4002A39")]
	public const string HsFlowTypeConversation = "conversationFlow";

	[Token(Token = "0x4002A3A")]
	public const string HsFlowTypeFaqs = "faqsFlow";

	[Token(Token = "0x4002A3B")]
	public const string HsFlowTypeFaqSection = "faqSectionFlow";

	[Token(Token = "0x4002A3C")]
	public const string HsFlowTypeSingleFaq = "singleFaqFlow";

	[Token(Token = "0x4002A3D")]
	public const string HsFlowTypeNested = "dynamicFormFlow";

	[Token(Token = "0x4002A3E")]
	public const string HsCustomContactUsFlows = "customContactUsFlows";

	[Token(Token = "0x4002A3F")]
	public const string HsFlowType = "type";

	[Token(Token = "0x4002A40")]
	public const string HsFlowConfig = "config";

	[Token(Token = "0x4002A41")]
	public const string HsFlowData = "data";

	[Token(Token = "0x4002A42")]
	public const string HsFlowTitle = "title";

	[Token(Token = "0x4002A43")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static HelpshiftSdk instance;

	[Token(Token = "0x4002A44")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static HelpshiftAndroid nativeSdk;

	[Token(Token = "0x6003104")]
	[Address(RVA = "0x9B65F4", Offset = "0x9B65F4", VA = "0x9B65F4")]
	private HelpshiftSdk()
	{
	}

	[Token(Token = "0x6003105")]
	[Address(RVA = "0x9B65FC", Offset = "0x9B65FC", VA = "0x9B65FC")]
	public static HelpshiftSdk getInstance()
	{
		return null;
	}

	[Token(Token = "0x6003106")]
	[Address(RVA = "0x9B66E4", Offset = "0x9B66E4", VA = "0x9B66E4")]
	public void install(string apiKey, string domainName, string appId, [Optional] Dictionary<string, object> config)
	{
	}

	[Token(Token = "0x6003107")]
	[Address(RVA = "0x9B685C", Offset = "0x9B685C", VA = "0x9B685C")]
	public void requestUnreadMessagesCount(bool isAsync)
	{
	}

	[Token(Token = "0x6003108")]
	[Address(RVA = "0x9B68D8", Offset = "0x9B68D8", VA = "0x9B68D8")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x84F1B4", Offset = "0x84F1B4")]
	public void setNameAndEmail(string userName, string email)
	{
	}

	[Token(Token = "0x6003109")]
	[Address(RVA = "0x9B6964", Offset = "0x9B6964", VA = "0x9B6964")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x84F1C4", Offset = "0x84F1C4")]
	public void setUserIdentifier(string identifier)
	{
	}

	[Token(Token = "0x600310A")]
	[Address(RVA = "0x9B69E0", Offset = "0x9B69E0", VA = "0x9B69E0")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x84F1D4", Offset = "0x84F1D4")]
	public void login(string identifier, string name, string email)
	{
	}

	[Token(Token = "0x600310B")]
	[Address(RVA = "0x9B6A74", Offset = "0x9B6A74", VA = "0x9B6A74")]
	public void login(HelpshiftUser helpshiftUser)
	{
	}

	[Token(Token = "0x600310C")]
	[Address(RVA = "0x9B6AF0", Offset = "0x9B6AF0", VA = "0x9B6AF0")]
	public void clearAnonymousUser()
	{
	}

	[Token(Token = "0x600310D")]
	[Address(RVA = "0x9B6B64", Offset = "0x9B6B64", VA = "0x9B6B64")]
	public void logout()
	{
	}

	[Token(Token = "0x600310E")]
	[Address(RVA = "0x9B6BD8", Offset = "0x9B6BD8", VA = "0x9B6BD8")]
	public void registerDeviceToken(string deviceToken)
	{
	}

	[Token(Token = "0x600310F")]
	[Address(RVA = "0x9B6C54", Offset = "0x9B6C54", VA = "0x9B6C54")]
	public void leaveBreadCrumb(string breadCrumb)
	{
	}

	[Token(Token = "0x6003110")]
	[Address(RVA = "0x9B6CD0", Offset = "0x9B6CD0", VA = "0x9B6CD0")]
	public void clearBreadCrumbs()
	{
	}

	[Token(Token = "0x6003111")]
	[Address(RVA = "0x9B6D44", Offset = "0x9B6D44", VA = "0x9B6D44")]
	public void showConversation([Optional] Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x6003112")]
	[Address(RVA = "0x9B6DC0", Offset = "0x9B6DC0", VA = "0x9B6DC0")]
	public void showFAQSection(string sectionPublishId, [Optional] Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x6003113")]
	[Address(RVA = "0x9B6E4C", Offset = "0x9B6E4C", VA = "0x9B6E4C")]
	public void showSingleFAQ(string questionPublishId, [Optional] Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x6003114")]
	[Address(RVA = "0x9B6ED8", Offset = "0x9B6ED8", VA = "0x9B6ED8")]
	public void showFAQs([Optional] Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x6003115")]
	[Address(RVA = "0x9B6F54", Offset = "0x9B6F54", VA = "0x9B6F54")]
	public void updateMetaData(Dictionary<string, object> metaData)
	{
	}

	[Token(Token = "0x6003116")]
	[Address(RVA = "0x9B6FD0", Offset = "0x9B6FD0", VA = "0x9B6FD0")]
	public void handlePushNotification(Dictionary<string, object> pushNotificationData)
	{
	}

	[Token(Token = "0x6003117")]
	[Address(RVA = "0x9B7264", Offset = "0x9B7264", VA = "0x9B7264")]
	public void showAlertToRateAppWithURL(string url)
	{
	}

	[Token(Token = "0x6003118")]
	[Address(RVA = "0x9B72E0", Offset = "0x9B72E0", VA = "0x9B72E0")]
	public void setSDKLanguage(string locale)
	{
	}

	[Token(Token = "0x6003119")]
	[Address(RVA = "0x9B735C", Offset = "0x9B735C", VA = "0x9B735C")]
	public void setTheme(string themeName)
	{
	}

	[Token(Token = "0x600311A")]
	[Address(RVA = "0x9B73D8", Offset = "0x9B73D8", VA = "0x9B73D8")]
	public void registerDelegates()
	{
	}

	[Token(Token = "0x600311B")]
	[Address(RVA = "0x9B744C", Offset = "0x9B744C", VA = "0x9B744C")]
	public void showDynamicForm(string title, Dictionary<string, object>[] flows)
	{
	}

	[Token(Token = "0x600311C")]
	[Address(RVA = "0x9B74D8", Offset = "0x9B74D8", VA = "0x9B74D8")]
	public void onApplicationQuit()
	{
	}

	[Token(Token = "0x600311D")]
	[Address(RVA = "0x9B7548", Offset = "0x9B7548", VA = "0x9B7548")]
	public void checkIfConversationActive()
	{
	}
}
