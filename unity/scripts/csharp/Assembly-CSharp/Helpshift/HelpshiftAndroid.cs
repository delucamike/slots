using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Helpshift;

[Token(Token = "0x200083F")]
public class HelpshiftAndroid
{
	[Token(Token = "0x4002A1A")]
	[FieldOffset(Offset = "0x10")]
	private AndroidJavaClass jc;

	[Token(Token = "0x4002A1B")]
	[FieldOffset(Offset = "0x18")]
	private AndroidJavaObject currentActivity;

	[Token(Token = "0x4002A1C")]
	[FieldOffset(Offset = "0x20")]
	private AndroidJavaObject application;

	[Token(Token = "0x4002A1D")]
	[FieldOffset(Offset = "0x28")]
	private AndroidJavaClass hsHelpshiftClass;

	[Token(Token = "0x60030DB")]
	[Address(RVA = "0x9B33F8", Offset = "0x9B33F8", VA = "0x9B33F8")]
	public HelpshiftAndroid()
	{
	}

	[Token(Token = "0x60030DC")]
	[Address(RVA = "0x9B3528", Offset = "0x9B3528", VA = "0x9B3528")]
	public void install(string apiKey, string domain, string appId, Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x60030DD")]
	[Address(RVA = "0x9B38F4", Offset = "0x9B38F4", VA = "0x9B38F4")]
	public void requestUnreadMessagesCount(bool isAsync)
	{
	}

	[Token(Token = "0x60030DE")]
	[Address(RVA = "0x9B3A80", Offset = "0x9B3A80", VA = "0x9B3A80")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x84F15C", Offset = "0x84F15C")]
	public void setNameAndEmail(string userName, string email)
	{
	}

	[Token(Token = "0x60030DF")]
	[Address(RVA = "0x9B3B9C", Offset = "0x9B3B9C", VA = "0x9B3B9C")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x84F16C", Offset = "0x84F16C")]
	public void setUserIdentifier(string identifier)
	{
	}

	[Token(Token = "0x60030E0")]
	[Address(RVA = "0x9B3C74", Offset = "0x9B3C74", VA = "0x9B3C74")]
	public void registerDeviceToken(string deviceToken)
	{
	}

	[Token(Token = "0x60030E1")]
	[Address(RVA = "0x9B3DFC", Offset = "0x9B3DFC", VA = "0x9B3DFC")]
	public void leaveBreadCrumb(string breadCrumb)
	{
	}

	[Token(Token = "0x60030E2")]
	[Address(RVA = "0x9B3ED4", Offset = "0x9B3ED4", VA = "0x9B3ED4")]
	public void clearBreadCrumbs()
	{
	}

	[Token(Token = "0x60030E3")]
	[Address(RVA = "0x9B3F64", Offset = "0x9B3F64", VA = "0x9B3F64")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x84F17C", Offset = "0x84F17C")]
	public void login(string identifier, string userName, string email)
	{
	}

	[Token(Token = "0x60030E4")]
	[Address(RVA = "0x9B4138", Offset = "0x9B4138", VA = "0x9B4138")]
	public void login(HelpshiftUser helpshiftUser)
	{
	}

	[Token(Token = "0x60030E5")]
	[Address(RVA = "0x9B43B4", Offset = "0x9B43B4", VA = "0x9B43B4")]
	public void clearAnonymousUser()
	{
	}

	[Token(Token = "0x60030E6")]
	[Address(RVA = "0x9B4444", Offset = "0x9B4444", VA = "0x9B4444")]
	public void logout()
	{
	}

	[Token(Token = "0x60030E7")]
	[Address(RVA = "0x9B44D4", Offset = "0x9B44D4", VA = "0x9B44D4")]
	private string serializeApiConfig(Dictionary<string, object> configMap)
	{
		return null;
	}

	[Token(Token = "0x60030E8")]
	[Address(RVA = "0x9B4618", Offset = "0x9B4618", VA = "0x9B4618")]
	public void showConversation(Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x60030E9")]
	[Address(RVA = "0x9B474C", Offset = "0x9B474C", VA = "0x9B474C")]
	public void showFAQSection(string sectionPublishId, Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x60030EA")]
	[Address(RVA = "0x9B48C4", Offset = "0x9B48C4", VA = "0x9B48C4")]
	public void showSingleFAQ(string questionPublishId, Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x60030EB")]
	[Address(RVA = "0x9B4A3C", Offset = "0x9B4A3C", VA = "0x9B4A3C")]
	public void showFAQs(Dictionary<string, object> configMap)
	{
	}

	[Token(Token = "0x60030EC")]
	[Address(RVA = "0x9B4B70", Offset = "0x9B4B70", VA = "0x9B4B70")]
	public void updateMetaData(Dictionary<string, object> metaData)
	{
	}

	[Token(Token = "0x60030ED")]
	[Address(RVA = "0x9B44F8", Offset = "0x9B44F8", VA = "0x9B44F8")]
	private Dictionary<string, object> cleanConfig(Dictionary<string, object> configMap)
	{
		return null;
	}

	[Token(Token = "0x60030EE")]
	[Address(RVA = "0x9B4C54", Offset = "0x9B4C54", VA = "0x9B4C54")]
	public void handlePushNotification(Dictionary<string, object> pushNotificationData)
	{
	}

	[Token(Token = "0x60030EF")]
	[Address(RVA = "0x9B4E08", Offset = "0x9B4E08", VA = "0x9B4E08")]
	public void showAlertToRateAppWithURL(string url)
	{
	}

	[Token(Token = "0x60030F0")]
	[Address(RVA = "0x9B4EE0", Offset = "0x9B4EE0", VA = "0x9B4EE0")]
	public void registerDelegates()
	{
	}

	[Token(Token = "0x60030F1")]
	[Address(RVA = "0x9B4FA0", Offset = "0x9B4FA0", VA = "0x9B4FA0")]
	public void setSDKLanguage(string locale)
	{
	}

	[Token(Token = "0x60030F2")]
	[Address(RVA = "0x9B5078", Offset = "0x9B5078", VA = "0x9B5078")]
	public void setTheme(string themeResourceName)
	{
	}

	[Token(Token = "0x60030F3")]
	[Address(RVA = "0x9B5150", Offset = "0x9B5150", VA = "0x9B5150")]
	public void showDynamicForm(string title, Dictionary<string, object>[] flows)
	{
	}

	[Token(Token = "0x60030F4")]
	[Address(RVA = "0x9B52C4", Offset = "0x9B52C4", VA = "0x9B52C4")]
	public void checkIfConversationActive()
	{
	}

	[Token(Token = "0x60030F5")]
	[Address(RVA = "0x9B5354", Offset = "0x9B5354", VA = "0x9B5354")]
	public void onApplicationQuit()
	{
	}

	[Token(Token = "0x60030F6")]
	[Address(RVA = "0x9B4294", Offset = "0x9B4294", VA = "0x9B4294")]
	private string jsonifyHelpshiftUser(HelpshiftUser helpshiftUser)
	{
		return null;
	}
}
