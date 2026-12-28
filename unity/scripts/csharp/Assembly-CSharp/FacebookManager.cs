using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Facebook.Unity;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000736")]
public sealed class FacebookManager
{
	[Token(Token = "0x2000737")]
	public delegate void OnPostLogInEvent(bool success);

	[Token(Token = "0x2000DE9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847828", Offset = "0x847828")]
	private sealed class _003CTakeScreenshot_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004552")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Cwidth_003E__0;

		[Token(Token = "0x4004553")]
		[FieldOffset(Offset = "0x14")]
		internal int _003Cheight_003E__0;

		[Token(Token = "0x4004554")]
		[FieldOffset(Offset = "0x18")]
		internal Texture2D _003Ctex_003E__0;

		[Token(Token = "0x4004555")]
		[FieldOffset(Offset = "0x20")]
		internal byte[] _003Cscreenshot_003E__0;

		[Token(Token = "0x4004556")]
		[FieldOffset(Offset = "0x28")]
		internal WWWForm _003CwwwForm_003E__0;

		[Token(Token = "0x4004557")]
		[FieldOffset(Offset = "0x30")]
		internal FacebookManager _0024this;

		[Token(Token = "0x4004558")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4004559")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400455A")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000D77")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600597E")]
			[Address(RVA = "0xA07CA4", Offset = "0xA07CA4", VA = "0xA07CA4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D78")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600597F")]
			[Address(RVA = "0xA07CAC", Offset = "0xA07CAC", VA = "0xA07CAC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600597C")]
		[Address(RVA = "0xA079A0", Offset = "0xA079A0", VA = "0xA079A0")]
		[DebuggerHidden]
		public _003CTakeScreenshot_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600597D")]
		[Address(RVA = "0xA07A08", Offset = "0xA07A08", VA = "0xA07A08", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005980")]
		[Address(RVA = "0xA07CB4", Offset = "0xA07CB4", VA = "0xA07CB4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005981")]
		[Address(RVA = "0xA07CC8", Offset = "0xA07CC8", VA = "0xA07CC8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400261E")]
	[FieldOffset(Offset = "0x0")]
	private static FacebookManager _instance;

	[Token(Token = "0x400261F")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8477DC", Offset = "0x8477DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8477DC", Offset = "0x8477DC")]
	private OnPostLogInEvent m_OnLogInCompleted;

	[Token(Token = "0x4002620")]
	[FieldOffset(Offset = "0x18")]
	private bool isInit;

	[Token(Token = "0x4002621")]
	[FieldOffset(Offset = "0x20")]
	public string FriendSelectorTitle;

	[Token(Token = "0x4002622")]
	[FieldOffset(Offset = "0x28")]
	public string FriendSelectorMessage;

	[Token(Token = "0x4002623")]
	[FieldOffset(Offset = "0x30")]
	public string FriendSelectorFilters;

	[Token(Token = "0x4002624")]
	[FieldOffset(Offset = "0x38")]
	public string FriendSelectorData;

	[Token(Token = "0x4002625")]
	[FieldOffset(Offset = "0x40")]
	public string FriendSelectorExcludeIds;

	[Token(Token = "0x4002626")]
	[FieldOffset(Offset = "0x48")]
	public string FriendSelectorMax;

	[Token(Token = "0x4002627")]
	[FieldOffset(Offset = "0x50")]
	public OGActionType FriendSelectorActionType;

	[Token(Token = "0x4002628")]
	[FieldOffset(Offset = "0x58")]
	public string FriendSelectorObjectId;

	[Token(Token = "0x4002629")]
	[FieldOffset(Offset = "0x60")]
	public string DirectRequestTitle;

	[Token(Token = "0x400262A")]
	[FieldOffset(Offset = "0x68")]
	public string DirectRequestMessage;

	[Token(Token = "0x400262B")]
	[FieldOffset(Offset = "0x70")]
	private string DirectRequestTo;

	[Token(Token = "0x400262C")]
	[FieldOffset(Offset = "0x78")]
	public string FeedToId;

	[Token(Token = "0x400262D")]
	[FieldOffset(Offset = "0x80")]
	public string FeedLink;

	[Token(Token = "0x400262E")]
	[FieldOffset(Offset = "0x88")]
	public string FeedLinkName;

	[Token(Token = "0x400262F")]
	[FieldOffset(Offset = "0x90")]
	public string FeedLinkCaption;

	[Token(Token = "0x4002630")]
	[FieldOffset(Offset = "0x98")]
	public string FeedLinkDescription;

	[Token(Token = "0x4002631")]
	[FieldOffset(Offset = "0xA0")]
	public string FeedPicture;

	[Token(Token = "0x4002632")]
	[FieldOffset(Offset = "0xA8")]
	public string FeedMediaSource;

	[Token(Token = "0x4002633")]
	[FieldOffset(Offset = "0xB0")]
	public string FeedActionName;

	[Token(Token = "0x4002634")]
	[FieldOffset(Offset = "0xB8")]
	public string FeedActionLink;

	[Token(Token = "0x4002635")]
	[FieldOffset(Offset = "0xC0")]
	public string FeedReference;

	[Token(Token = "0x4002636")]
	[FieldOffset(Offset = "0xC8")]
	public string PayProduct;

	[Token(Token = "0x4002637")]
	[FieldOffset(Offset = "0xD0")]
	public string ApiQuery;

	[Token(Token = "0x4002638")]
	[FieldOffset(Offset = "0xD8")]
	public float PlayerLevel;

	[Token(Token = "0x4002639")]
	[FieldOffset(Offset = "0xE0")]
	private string status;

	[Token(Token = "0x400263A")]
	[FieldOffset(Offset = "0xE8")]
	private string lastResponse;

	[Token(Token = "0x400263B")]
	[FieldOffset(Offset = "0xF0")]
	public GUIStyle textStyle;

	[Token(Token = "0x400263C")]
	[FieldOffset(Offset = "0xF8")]
	private Texture2D lastResponseTexture;

	[Token(Token = "0x400263D")]
	[FieldOffset(Offset = "0x100")]
	private Vector2 scrollPosition;

	[Token(Token = "0x400263E")]
	[FieldOffset(Offset = "0x108")]
	private int buttonHeight;

	[Token(Token = "0x400263F")]
	[FieldOffset(Offset = "0x10C")]
	private int mainWindowWidth;

	[Token(Token = "0x4002640")]
	[FieldOffset(Offset = "0x110")]
	private int mainWindowFullWidth;

	[Token(Token = "0x170003CF")]
	public static FacebookManager Instance
	{
		[Token(Token = "0x600287F")]
		[Address(RVA = "0xA047F4", Offset = "0xA047F4", VA = "0xA047F4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003D0")]
	private int TextWindowHeight
	{
		[Token(Token = "0x6002895")]
		[Address(RVA = "0xA05E18", Offset = "0xA05E18", VA = "0xA05E18")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000F2")]
	public event OnPostLogInEvent OnLogInCompleted
	{
		[Token(Token = "0x6002880")]
		[Address(RVA = "0xA0485C", Offset = "0xA0485C", VA = "0xA0485C")]
		add
		{
		}
		[Token(Token = "0x6002881")]
		[Address(RVA = "0xA04944", Offset = "0xA04944", VA = "0xA04944")]
		remove
		{
		}
	}

	[Token(Token = "0x600287E")]
	[Address(RVA = "0xA04594", Offset = "0xA04594", VA = "0xA04594")]
	private FacebookManager()
	{
	}

	[Token(Token = "0x6002882")]
	[Address(RVA = "0xA04A2C", Offset = "0xA04A2C", VA = "0xA04A2C")]
	public bool IsLoggedIn()
	{
		return default;
	}

	[Token(Token = "0x6002883")]
	[Address(RVA = "0xA04A90", Offset = "0xA04A90", VA = "0xA04A90")]
	public string GetAccessToken()
	{
		return null;
	}

	[Token(Token = "0x6002884")]
	[Address(RVA = "0xA04AC8", Offset = "0xA04AC8", VA = "0xA04AC8")]
	public string GetUserID()
	{
		return null;
	}

	[Token(Token = "0x6002885")]
	[Address(RVA = "0xA04B00", Offset = "0xA04B00", VA = "0xA04B00")]
	public void CallFBInit()
	{
	}

	[Token(Token = "0x6002886")]
	[Address(RVA = "0xA04C28", Offset = "0xA04C28", VA = "0xA04C28")]
	private void OnInitComplete()
	{
	}

	[Token(Token = "0x6002887")]
	[Address(RVA = "0xA04DE0", Offset = "0xA04DE0", VA = "0xA04DE0")]
	private void OnHideUnity(bool isGameShown)
	{
	}

	[Token(Token = "0x6002888")]
	[Address(RVA = "0xA04CE4", Offset = "0xA04CE4", VA = "0xA04CE4")]
	public void CallFBLogin()
	{
	}

	[Token(Token = "0x6002889")]
	[Address(RVA = "0xA04E04", Offset = "0xA04E04", VA = "0xA04E04")]
	public void CallFBLoginWithPublish()
	{
	}

	[Token(Token = "0x600288A")]
	[Address(RVA = "0xA04F48", Offset = "0xA04F48", VA = "0xA04F48")]
	private void LoginCallback(ILoginResult result)
	{
	}

	[Token(Token = "0x600288B")]
	[Address(RVA = "0xA04CCC", Offset = "0xA04CCC", VA = "0xA04CCC")]
	private void OnPostLogIn(bool success)
	{
	}

	[Token(Token = "0x600288C")]
	[Address(RVA = "0xA053F4", Offset = "0xA053F4", VA = "0xA053F4")]
	public void CallFBLogout()
	{
	}

	[Token(Token = "0x600288D")]
	[Address(RVA = "0xA05458", Offset = "0xA05458", VA = "0xA05458")]
	public void CallFBActivateApp()
	{
	}

	[Token(Token = "0x600288E")]
	[Address(RVA = "0xA054BC", Offset = "0xA054BC", VA = "0xA054BC")]
	public void CallAppRequestAsFriendSelector()
	{
	}

	[Token(Token = "0x600288F")]
	[Address(RVA = "0xA0582C", Offset = "0xA0582C", VA = "0xA0582C")]
	private void CallAppRequestAsDirectRequest()
	{
	}

	[Token(Token = "0x6002890")]
	[Address(RVA = "0xA059F8", Offset = "0xA059F8", VA = "0xA059F8")]
	private void CallFBFeed()
	{
	}

	[Token(Token = "0x6002891")]
	[Address(RVA = "0xA05B28", Offset = "0xA05B28", VA = "0xA05B28")]
	private void CallFBPay()
	{
	}

	[Token(Token = "0x6002892")]
	[Address(RVA = "0xA05BA4", Offset = "0xA05BA4", VA = "0xA05BA4")]
	private void CallFBAPI()
	{
	}

	[Token(Token = "0x6002893")]
	[Address(RVA = "0xA05C60", Offset = "0xA05C60", VA = "0xA05C60")]
	private void CallFBGetDeepLink()
	{
	}

	[Token(Token = "0x6002894")]
	[Address(RVA = "0xA05D0C", Offset = "0xA05D0C", VA = "0xA05D0C")]
	public void CallAppEventLogEvent()
	{
	}

	[Token(Token = "0x6002896")]
	[Address(RVA = "0xA05E74", Offset = "0xA05E74", VA = "0xA05E74")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002897")]
	[Address(RVA = "0xA05F70", Offset = "0xA05F70", VA = "0xA05F70")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6002898")]
	[Address(RVA = "0xA0738C", Offset = "0xA0738C", VA = "0xA0738C")]
	private void Callback(IResult result)
	{
	}

	[Token(Token = "0x6002899")]
	[Address(RVA = "0xA075C4", Offset = "0xA075C4", VA = "0xA075C4")]
	private void GraphCallback(IGraphResult result)
	{
	}

	[Token(Token = "0x600289A")]
	[Address(RVA = "0xA07934", Offset = "0xA07934", VA = "0xA07934")]
	[DebuggerHidden]
	private IEnumerator TakeScreenshot()
	{
		return null;
	}

	[Token(Token = "0x600289B")]
	[Address(RVA = "0xA0710C", Offset = "0xA0710C", VA = "0xA0710C")]
	private bool Button(string label)
	{
		return default;
	}

	[Token(Token = "0x600289C")]
	[Address(RVA = "0xA07240", Offset = "0xA07240", VA = "0xA07240")]
	private void LabelAndTextField(string label, ref string text)
	{
	}

	[Token(Token = "0x600289D")]
	[Address(RVA = "0xA05E50", Offset = "0xA05E50", VA = "0xA05E50")]
	private bool IsHorizontalLayout()
	{
		return default;
	}
}
