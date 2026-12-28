using System;
using System.Collections.Generic;
using Bhvr;
using Helpshift;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001B1")]
public class HelpShiftManager : ManagerSingleton<HelpShiftManager>
{
	[Token(Token = "0x4000838")]
	private const string PLAYER_PREF_USERS_KEY = "HS_Users";

	[Token(Token = "0x4000839")]
	private const string API_KEY = "5fbcc8adb75956852e65bdfd88952c9c";

	[Token(Token = "0x400083A")]
	private const string DOMAIN_NAME = "doubledown.helpshift.com";

	[Token(Token = "0x400083B")]
	private const string APP_ID = "doubledown_platform_20190918183203975-ef92682020fce5c";

	[Token(Token = "0x400083C")]
	private const string UNITY_GAMEOBJECT_NAME = "HelpShiftManager";

	[Token(Token = "0x400083D")]
	[FieldOffset(Offset = "0x0")]
	protected static readonly Bhvr.Debug.ToggleLogStyle kLogger;

	[Token(Token = "0x400083F")]
	[FieldOffset(Offset = "0x20")]
	public bool ShowNotificationPanel;

	[Token(Token = "0x4000840")]
	[FieldOffset(Offset = "0x28")]
	protected HelpshiftSdk _sdk;

	[Token(Token = "0x4000841")]
	[FieldOffset(Offset = "0x30")]
	protected bool _installed;

	[Token(Token = "0x170000E8")]
	public Bhvr.Debug.ToggleLogStyle Logger
	{
		[Token(Token = "0x6000996")]
		[Address(RVA = "0x9BDAFC", Offset = "0x9BDAFC", VA = "0x9BDAFC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000E9")]
	[field: Token(Token = "0x400083E")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821784", Offset = "0x821784")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821784", Offset = "0x821784")]
	public string CurrentUserId
	{
		[Token(Token = "0x6000997")]
		[Address(RVA = "0x9BB7FC", Offset = "0x9BB7FC", VA = "0x9BB7FC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8217C0", Offset = "0x8217C0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000998")]
		[Address(RVA = "0x9BDB64", Offset = "0x9BDB64", VA = "0x9BDB64")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8217D0", Offset = "0x8217D0")]
		private set
		{
		}
	}

	[Token(Token = "0x6000995")]
	[Address(RVA = "0x9BDA8C", Offset = "0x9BDA8C", VA = "0x9BDA8C")]
	public HelpShiftManager()
	{
	}

	[Token(Token = "0x6000999")]
	[Address(RVA = "0x9BDB6C", Offset = "0x9BDB6C", VA = "0x9BDB6C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600099A")]
	[Address(RVA = "0x9BDC4C", Offset = "0x9BDC4C", VA = "0x9BDC4C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600099B")]
	[Address(RVA = "0x9BDD2C", Offset = "0x9BDD2C", VA = "0x9BDD2C", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x600099C")]
	[Address(RVA = "0x9BB804", Offset = "0x9BB804", VA = "0x9BB804")]
	public void LeaveBreadCrumb(string value, params object[] formatParams)
	{
	}

	[Token(Token = "0x600099D")]
	[Address(RVA = "0x9BDE20", Offset = "0x9BDE20", VA = "0x9BDE20")]
	public void ClearBreadCrumbs()
	{
	}

	[Token(Token = "0x600099E")]
	[Address(RVA = "0x9BDE6C", Offset = "0x9BDE6C", VA = "0x9BDE6C")]
	public void ShowFAQs()
	{
	}

	[Token(Token = "0x600099F")]
	[Address(RVA = "0x9BE018", Offset = "0x9BE018", VA = "0x9BE018")]
	public void ShowConversation()
	{
	}

	[Token(Token = "0x60009A0")]
	[Address(RVA = "0x9BDF40", Offset = "0x9BDF40", VA = "0x9BDF40")]
	public void UpdateMetaData()
	{
	}

	[Token(Token = "0x60009A1")]
	[Address(RVA = "0x9BE800", Offset = "0x9BE800", VA = "0x9BE800")]
	public void RetriveUnreadMessage(bool isAsync = true)
	{
	}

	[Token(Token = "0x60009A2")]
	[Address(RVA = "0x9BDDE8", Offset = "0x9BDDE8", VA = "0x9BDDE8")]
	private bool CheckInstall()
	{
		return default;
	}

	[Token(Token = "0x60009A3")]
	[Address(RVA = "0x9BE858", Offset = "0x9BE858", VA = "0x9BE858")]
	private void Install()
	{
	}

	[Token(Token = "0x60009A4")]
	[Address(RVA = "0x9BE014", Offset = "0x9BE014", VA = "0x9BE014")]
	private void OnSessionBegan()
	{
	}

	[Token(Token = "0x60009A5")]
	[Address(RVA = "0x9BE854", Offset = "0x9BE854", VA = "0x9BE854")]
	private void OnSessionEnded()
	{
	}

	[Token(Token = "0x60009A6")]
	[Address(RVA = "0x9BE068", Offset = "0x9BE068", VA = "0x9BE068")]
	private Dictionary<string, object> GetUserMetadata()
	{
		return null;
	}

	[Token(Token = "0x60009A7")]
	[Address(RVA = "0x9BE9F8", Offset = "0x9BE9F8", VA = "0x9BE9F8")]
	public void OnLogMessage(string logString, string stackTrace, LogType type)
	{
	}

	[Token(Token = "0x60009A8")]
	[Address(RVA = "0x9BEB28", Offset = "0x9BEB28", VA = "0x9BEB28")]
	public void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
	{
	}

	[Token(Token = "0x60009A9")]
	[Address(RVA = "0x9BEA1C", Offset = "0x9BEA1C", VA = "0x9BEA1C")]
	private void LogException(string logString, string stackTrace)
	{
	}

	[Token(Token = "0x60009AA")]
	[Address(RVA = "0x9BECE0", Offset = "0x9BECE0", VA = "0x9BECE0")]
	public void helpshiftSessionEnded(string noop)
	{
	}

	[Token(Token = "0x60009AB")]
	[Address(RVA = "0x9BECE4", Offset = "0x9BECE4", VA = "0x9BECE4")]
	public void didReceiveNotificationCount(string count)
	{
	}
}
