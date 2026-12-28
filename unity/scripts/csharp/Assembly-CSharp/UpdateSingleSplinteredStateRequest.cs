using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006AF")]
public class UpdateSingleSplinteredStateRequest : BaseRequest<UpdateSingleSplinteredStateRequest>
{
	[Token(Token = "0x1700038C")]
	[field: Token(Token = "0x400252E")]
	[field: FieldOffset(Offset = "0xC0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84672C", Offset = "0x84672C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84672C", Offset = "0x84672C")]
	public string PlayerId
	{
		[Token(Token = "0x6002642")]
		[Address(RVA = "0x8EBFAC", Offset = "0x8EBFAC", VA = "0x8EBFAC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84681C", Offset = "0x84681C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002643")]
		[Address(RVA = "0x8EBFB4", Offset = "0x8EBFB4", VA = "0x8EBFB4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84682C", Offset = "0x84682C")]
		private set
		{
		}
	}

	[Token(Token = "0x1700038D")]
	[field: Token(Token = "0x400252F")]
	[field: FieldOffset(Offset = "0xC8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846768", Offset = "0x846768")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x846768", Offset = "0x846768")]
	public SplinteredState RequestState
	{
		[Token(Token = "0x6002644")]
		[Address(RVA = "0x8EBFBC", Offset = "0x8EBFBC", VA = "0x8EBFBC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84683C", Offset = "0x84683C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002645")]
		[Address(RVA = "0x8EBFC4", Offset = "0x8EBFC4", VA = "0x8EBFC4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84684C", Offset = "0x84684C")]
		private set
		{
		}
	}

	[Token(Token = "0x1700038E")]
	[field: Token(Token = "0x4002530")]
	[field: FieldOffset(Offset = "0xD0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8467A4", Offset = "0x8467A4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8467A4", Offset = "0x8467A4")]
	public SplinteredState ResponseState
	{
		[Token(Token = "0x6002646")]
		[Address(RVA = "0x8EBFCC", Offset = "0x8EBFCC", VA = "0x8EBFCC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84685C", Offset = "0x84685C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002647")]
		[Address(RVA = "0x8EBFD4", Offset = "0x8EBFD4", VA = "0x8EBFD4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84686C", Offset = "0x84686C")]
		private set
		{
		}
	}

	[Token(Token = "0x1700038F")]
	[field: Token(Token = "0x4002531")]
	[field: FieldOffset(Offset = "0xD8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8467E0", Offset = "0x8467E0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8467E0", Offset = "0x8467E0")]
	public RequestErrorCode ErrorCode
	{
		[Token(Token = "0x6002648")]
		[Address(RVA = "0x8EBFDC", Offset = "0x8EBFDC", VA = "0x8EBFDC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84687C", Offset = "0x84687C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002649")]
		[Address(RVA = "0x8EBFE4", Offset = "0x8EBFE4", VA = "0x8EBFE4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84688C", Offset = "0x84688C")]
		private set
		{
		}
	}

	[Token(Token = "0x6002641")]
	[Address(RVA = "0x8EBF5C", Offset = "0x8EBF5C", VA = "0x8EBF5C")]
	public UpdateSingleSplinteredStateRequest()
	{
	}

	[Token(Token = "0x600264A")]
	[Address(RVA = "0x8EBFEC", Offset = "0x8EBFEC", VA = "0x8EBFEC")]
	public void SetupRequest(SplinteredState state)
	{
	}

	[Token(Token = "0x600264B")]
	[Address(RVA = "0x8EC258", Offset = "0x8EC258", VA = "0x8EC258", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600264C")]
	[Address(RVA = "0x8EC394", Offset = "0x8EC394", VA = "0x8EC394", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
