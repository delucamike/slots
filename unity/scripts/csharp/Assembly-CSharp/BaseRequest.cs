using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine.Networking;

[Token(Token = "0x2000646")]
public abstract class BaseRequest<T> : IRequest where T : class, IRequest
{
	[Token(Token = "0x2000647")]
	public delegate void OnCompletedHandler(RequestResult result, T request);

	[Token(Token = "0x2000648")]
	public delegate void OnProgressStartedHandler(RequestProgressFeedback progressFeedback, string progressText);

	[Token(Token = "0x2000649")]
	public delegate void OnErrorHandler(string errorMessage, T request);

	[Token(Token = "0x200064A")]
	public delegate void OnProgressFinishedHandler();

	[Token(Token = "0x2000DD1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845E88", Offset = "0x845E88")]
	private sealed class _003CSendRequest_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004518")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal float timeoutDelay;

		[Token(Token = "0x4004519")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal BaseRequest<T> _0024this;

		[Token(Token = "0x400451A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal object _0024current;

		[Token(Token = "0x400451B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x400451C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000D71")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005939")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D72")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600593A")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005937")]
		[DebuggerHidden]
		public _003CSendRequest_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005938")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600593B")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600593C")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002436")]
	public const string kEmptyCookieString = "EMPTY";

	[Token(Token = "0x4002437")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845D10", Offset = "0x845D10")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845D10", Offset = "0x845D10")]
	private OnCompletedHandler m_OnCompleted;

	[Token(Token = "0x4002438")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845D4C", Offset = "0x845D4C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845D4C", Offset = "0x845D4C")]
	private OnProgressStartedHandler m_OnProgressStarted;

	[Token(Token = "0x4002439")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845D88", Offset = "0x845D88")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845D88", Offset = "0x845D88")]
	private OnErrorHandler m_OnError;

	[Token(Token = "0x400243A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845DC4", Offset = "0x845DC4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845DC4", Offset = "0x845DC4")]
	private OnProgressFinishedHandler m_OnProgressFinished;

	[Token(Token = "0x400243B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845E00", Offset = "0x845E00")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845E00", Offset = "0x845E00")]
	private OnDismissedHandler m_OnDismissed;

	[Token(Token = "0x400243C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845E3C", Offset = "0x845E3C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845E3C", Offset = "0x845E3C")]
	private OnErrorCodeHandler m_OnErrorCode;

	[Token(Token = "0x400243D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected UnityWebRequest _www;

	[Token(Token = "0x400243E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected RequestParameter _requestParameter;

	[Token(Token = "0x400243F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected Dictionary<string, object> _customData;

	[Token(Token = "0x4002440")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected RequestPreprocessState _preprocessState;

	[Token(Token = "0x4002441")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected RequestState _currentState;

	[Token(Token = "0x4002442")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected Flags _postprocess;

	[Token(Token = "0x4002443")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected bool _blockRequest;

	[Token(Token = "0x4002444")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected int _requestSentCount;

	[Token(Token = "0x4002445")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected float _requestStartTime;

	[Token(Token = "0x4002446")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected RequestTerminatedMode _requestTerminatedMode;

	[Token(Token = "0x4002447")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected float _timeoutDelay;

	[Token(Token = "0x4002448")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected float _retryDelay;

	[Token(Token = "0x4002449")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected bool _skipOnCompleted;

	[Token(Token = "0x400244A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected bool _waitingErrorFeedback;

	[Token(Token = "0x400244B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected RequestResult _result;

	[Token(Token = "0x400244C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected Dictionary<string, string> _responseHeader;

	[Token(Token = "0x400244D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected Dictionary<string, object> _responseBody;

	[Token(Token = "0x400244E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected Flags _condition;

	[Token(Token = "0x400244F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected List<IRequest> _postConditionalRequests;

	[Token(Token = "0x4002450")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	protected bool _validateHeaders;

	[Token(Token = "0x4002451")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private string _responseText;

	[Token(Token = "0x4002452")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private string _responseError;

	[Token(Token = "0x1700032E")]
	public int RequestSentCount
	{
		[Token(Token = "0x600242B")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700032F")]
	public bool WaitingErrorFeedback
	{
		[Token(Token = "0x600242C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000330")]
	public RequestResult Result
	{
		[Token(Token = "0x600242D")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000331")]
	public Dictionary<string, object> CustomData
	{
		[Token(Token = "0x600242E")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000332")]
	public Dictionary<string, string> ResponseHeader
	{
		[Token(Token = "0x600242F")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000333")]
	public Dictionary<string, object> ResponseBody
	{
		[Token(Token = "0x6002430")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000334")]
	public Flags Condition
	{
		[Token(Token = "0x6002431")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000335")]
	public List<IRequest> PostConditionalRequests
	{
		[Token(Token = "0x6002432")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000336")]
	public bool BlockRequest
	{
		[Token(Token = "0x6002433")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002434")]
		set
		{
		}
	}

	[Token(Token = "0x17000337")]
	public bool InProgress
	{
		[Token(Token = "0x6002435")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000338")]
	public bool HasServerUnavailableErrorCode
	{
		[Token(Token = "0x6002436")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000339")]
	public bool MustRetry
	{
		[Token(Token = "0x6002437")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700033A")]
	protected string ResponseText
	{
		[Token(Token = "0x600243D")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700033B")]
	protected string ResponseError
	{
		[Token(Token = "0x600243E")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000E7")]
	public event OnCompletedHandler OnCompleted
	{
		[Token(Token = "0x600241F")]
		add
		{
		}
		[Token(Token = "0x6002420")]
		remove
		{
		}
	}

	[Token(Token = "0x140000E8")]
	public event OnProgressStartedHandler OnProgressStarted
	{
		[Token(Token = "0x6002421")]
		add
		{
		}
		[Token(Token = "0x6002422")]
		remove
		{
		}
	}

	[Token(Token = "0x140000E9")]
	public event OnErrorHandler OnError
	{
		[Token(Token = "0x6002423")]
		add
		{
		}
		[Token(Token = "0x6002424")]
		remove
		{
		}
	}

	[Token(Token = "0x140000EA")]
	public event OnProgressFinishedHandler OnProgressFinished
	{
		[Token(Token = "0x6002425")]
		add
		{
		}
		[Token(Token = "0x6002426")]
		remove
		{
		}
	}

	[Token(Token = "0x140000EB")]
	public event OnDismissedHandler OnDismissed
	{
		[Token(Token = "0x6002427")]
		add
		{
		}
		[Token(Token = "0x6002428")]
		remove
		{
		}
	}

	[Token(Token = "0x140000EC")]
	public event OnErrorCodeHandler OnErrorCode
	{
		[Token(Token = "0x6002429")]
		add
		{
		}
		[Token(Token = "0x600242A")]
		remove
		{
		}
	}

	[Token(Token = "0x600241E")]
	protected BaseRequest()
	{
	}

	[Token(Token = "0x6002438")]
	public virtual void PendingUpdate()
	{
	}

	[Token(Token = "0x6002439")]
	protected virtual void Preprocess()
	{
	}

	[Token(Token = "0x600243A")]
	protected virtual RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600243B")]
	protected virtual RequestResult OnFailed()
	{
		return default;
	}

	[Token(Token = "0x600243C")]
	protected virtual void OnErrorConfirm()
	{
	}

	[Token(Token = "0x600243F")]
	public virtual bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002440")]
	public virtual bool CanSendRequest()
	{
		return default;
	}

	[Token(Token = "0x6002441")]
	public virtual bool RetryDelayIsOver()
	{
		return default;
	}

	[Token(Token = "0x6002442")]
	public virtual RequestErrorCode GetErrorCode()
	{
		return default;
	}

	[Token(Token = "0x6002443")]
	private bool AreHeadersValid()
	{
		return default;
	}

	[Token(Token = "0x6002444")]
	public virtual void Update()
	{
	}

	[Token(Token = "0x6002445")]
	private void InitialiseRequest()
	{
	}

	[Token(Token = "0x6002446")]
	[DebuggerHidden]
	public virtual IEnumerator SendRequest(float timeoutDelay)
	{
		return null;
	}

	[Token(Token = "0x6002447")]
	public virtual void TerminateRequest(RequestTerminatedMode terminatedMode)
	{
	}

	[Token(Token = "0x6002448")]
	public virtual void ExecuteCallbacks(RequestResult result, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6002449")]
	protected virtual void ExecuteOnCompleted(RequestResult result)
	{
	}

	[Token(Token = "0x600244A")]
	protected virtual void ExecuteOnDismissed()
	{
	}

	[Token(Token = "0x600244B")]
	protected virtual void ExecuteOnErrorCode()
	{
	}

	[Token(Token = "0x600244C")]
	protected virtual void SetPreprocessState(RequestPreprocessState state)
	{
	}

	[Token(Token = "0x600244D")]
	protected virtual void SetCurrentState(RequestState state)
	{
	}

	[Token(Token = "0x600244E")]
	protected virtual Dictionary<string, string> GetResponseHeader()
	{
		return null;
	}

	[Token(Token = "0x600244F")]
	protected virtual Dictionary<string, object> GetResponseBody()
	{
		return null;
	}

	[Token(Token = "0x6002450")]
	private bool ContainError(string error)
	{
		return default;
	}

	[Token(Token = "0x6002451")]
	protected virtual bool IsResponseBodyValid()
	{
		return default;
	}

	[Token(Token = "0x6002452")]
	private RequestErrorCode ValidateEncoding()
	{
		return default;
	}

	[Token(Token = "0x6002453")]
	protected virtual bool HandleError(Dictionary<string, object> responseBody)
	{
		return default;
	}

	[Token(Token = "0x6002454")]
	protected virtual void ShowErrorFeedback(RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6002455")]
	protected virtual void ShowErrorFeedback(RequestErrorCode errorCode, string errorMessage)
	{
	}

	[Token(Token = "0x6002456")]
	public virtual void SetErrorFeedback(RequestErrorFeedback feedback)
	{
	}

	[Token(Token = "0x6002457")]
	public virtual void SetProgressFeedback(RequestProgressFeedback progressFeedback, [Optional] string progressText)
	{
	}

	[Token(Token = "0x6002458")]
	protected void OnErrorFeedbackCompleted()
	{
	}

	[Token(Token = "0x6002459")]
	protected void OnProgressFeedbackCancelled()
	{
	}

	[Token(Token = "0x600245A")]
	private string DEBUG_DisplayDictionnary(Dictionary<string, string> data)
	{
		return null;
	}
}
