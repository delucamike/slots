using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000631")]
public class PlayerLogin
{
	[Token(Token = "0x2000632")]
	public delegate void OnLoginCompletedHandler(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x40023CF")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8458A0", Offset = "0x8458A0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8458A0", Offset = "0x8458A0")]
	private OnLoginCompletedHandler m_OnLoginCompleted;

	[Token(Token = "0x40023D0")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8458DC", Offset = "0x8458DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8458DC", Offset = "0x8458DC")]
	private Action m_OnLoginProgressStarted;

	[Token(Token = "0x40023D1")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845918", Offset = "0x845918")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845918", Offset = "0x845918")]
	private Action m_OnLoginProgressFinished;

	[Token(Token = "0x40023D2")]
	[FieldOffset(Offset = "0x28")]
	private bool _inProgress;

	[Token(Token = "0x40023D3")]
	[FieldOffset(Offset = "0x30")]
	private BaseLogin _login;

	[Token(Token = "0x40023D4")]
	[FieldOffset(Offset = "0x38")]
	protected List<IRequest> _postProcessRequests;

	[Token(Token = "0x40023D5")]
	[FieldOffset(Offset = "0x0")]
	private static PlayerLogin _instance;

	[Token(Token = "0x17000317")]
	public static PlayerLogin Instance
	{
		[Token(Token = "0x6002399")]
		[Address(RVA = "0x9866C0", Offset = "0x9866C0", VA = "0x9866C0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000318")]
	public bool InProgress
	{
		[Token(Token = "0x600239A")]
		[Address(RVA = "0x986780", Offset = "0x986780", VA = "0x986780")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000319")]
	public List<IRequest> PostProcessRequests
	{
		[Token(Token = "0x600239B")]
		[Address(RVA = "0x986788", Offset = "0x986788", VA = "0x986788")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700031A")]
	public BaseLogin LoginUsed
	{
		[Token(Token = "0x600239C")]
		[Address(RVA = "0x986790", Offset = "0x986790", VA = "0x986790")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000E1")]
	public event OnLoginCompletedHandler OnLoginCompleted
	{
		[Token(Token = "0x6002393")]
		[Address(RVA = "0x986150", Offset = "0x986150", VA = "0x986150")]
		add
		{
		}
		[Token(Token = "0x6002394")]
		[Address(RVA = "0x986238", Offset = "0x986238", VA = "0x986238")]
		remove
		{
		}
	}

	[Token(Token = "0x140000E2")]
	public event Action OnLoginProgressStarted
	{
		[Token(Token = "0x6002395")]
		[Address(RVA = "0x986320", Offset = "0x986320", VA = "0x986320")]
		add
		{
		}
		[Token(Token = "0x6002396")]
		[Address(RVA = "0x986408", Offset = "0x986408", VA = "0x986408")]
		remove
		{
		}
	}

	[Token(Token = "0x140000E3")]
	public event Action OnLoginProgressFinished
	{
		[Token(Token = "0x6002397")]
		[Address(RVA = "0x9864F0", Offset = "0x9864F0", VA = "0x9864F0")]
		add
		{
		}
		[Token(Token = "0x6002398")]
		[Address(RVA = "0x9865D8", Offset = "0x9865D8", VA = "0x9865D8")]
		remove
		{
		}
	}

	[Token(Token = "0x6002392")]
	[Address(RVA = "0x9860E0", Offset = "0x9860E0", VA = "0x9860E0")]
	public PlayerLogin()
	{
	}

	[Token(Token = "0x600239D")]
	[Address(RVA = "0x986798", Offset = "0x986798", VA = "0x986798")]
	public void ReLogin()
	{
	}

	[Token(Token = "0x600239E")]
	[Address(RVA = "0x986848", Offset = "0x986848", VA = "0x986848")]
	public void Login(BaseLogin login, bool relogin = false)
	{
	}

	[Token(Token = "0x600239F")]
	[Address(RVA = "0x986930", Offset = "0x986930", VA = "0x986930")]
	private void LoginCompleted(bool succeeded, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60023A0")]
	[Address(RVA = "0x9869E0", Offset = "0x9869E0", VA = "0x9869E0")]
	private void FetchPlayerInfo()
	{
	}

	[Token(Token = "0x60023A1")]
	[Address(RVA = "0x986D8C", Offset = "0x986D8C", VA = "0x986D8C")]
	private void OnFetchPlayerInfoCompleted(RequestResult result, FetchPlayerInfoRequest request)
	{
	}

	[Token(Token = "0x60023A2")]
	[Address(RVA = "0x986B74", Offset = "0x986B74", VA = "0x986B74")]
	private void CompletedCleanup(RequestResult result, RequestErrorCode errorCode)
	{
	}
}
