using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006AD")]
public class UpdateMultipleSplinteredStatesRequest : BaseRequest<UpdateMultipleSplinteredStatesRequest>
{
	[Token(Token = "0x20006AE")]
	private class UpdateSplinteredStatesRequestBody
	{
		[Token(Token = "0x400252D")]
		[FieldOffset(Offset = "0x10")]
		public List<SplinteredState.BatchedData> States;

		[Token(Token = "0x600263E")]
		[Address(RVA = "0x8EB22C", Offset = "0x8EB22C", VA = "0x8EB22C")]
		public UpdateSplinteredStatesRequestBody()
		{
		}

		[Token(Token = "0x600263F")]
		[Address(RVA = "0x8EADBC", Offset = "0x8EADBC", VA = "0x8EADBC")]
		public UpdateSplinteredStatesRequestBody(List<SplinteredState> states)
		{
		}

		[Token(Token = "0x6002640")]
		[Address(RVA = "0x8EAF2C", Offset = "0x8EAF2C", VA = "0x8EAF2C")]
		public void Reset(List<SplinteredState> states)
		{
		}
	}

	[Token(Token = "0x17000388")]
	[field: Token(Token = "0x4002529")]
	[field: FieldOffset(Offset = "0xC0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8465BC", Offset = "0x8465BC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8465BC", Offset = "0x8465BC")]
	public string PlayerId
	{
		[Token(Token = "0x6002633")]
		[Address(RVA = "0x8EAB88", Offset = "0x8EAB88", VA = "0x8EAB88")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8466AC", Offset = "0x8466AC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002634")]
		[Address(RVA = "0x8EAB90", Offset = "0x8EAB90", VA = "0x8EAB90")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8466BC", Offset = "0x8466BC")]
		private set
		{
		}
	}

	[Token(Token = "0x17000389")]
	[field: Token(Token = "0x400252A")]
	[field: FieldOffset(Offset = "0xC8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8465F8", Offset = "0x8465F8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8465F8", Offset = "0x8465F8")]
	public List<SplinteredState> RequestStates
	{
		[Token(Token = "0x6002635")]
		[Address(RVA = "0x8EAB98", Offset = "0x8EAB98", VA = "0x8EAB98")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8466CC", Offset = "0x8466CC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002636")]
		[Address(RVA = "0x8EABA0", Offset = "0x8EABA0", VA = "0x8EABA0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8466DC", Offset = "0x8466DC")]
		private set
		{
		}
	}

	[Token(Token = "0x1700038A")]
	[field: Token(Token = "0x400252B")]
	[field: FieldOffset(Offset = "0xD0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846634", Offset = "0x846634")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x846634", Offset = "0x846634")]
	public List<SplinteredState> ResponseStates
	{
		[Token(Token = "0x6002637")]
		[Address(RVA = "0x8EABA8", Offset = "0x8EABA8", VA = "0x8EABA8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8466EC", Offset = "0x8466EC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002638")]
		[Address(RVA = "0x8EABB0", Offset = "0x8EABB0", VA = "0x8EABB0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8466FC", Offset = "0x8466FC")]
		private set
		{
		}
	}

	[Token(Token = "0x1700038B")]
	[field: Token(Token = "0x400252C")]
	[field: FieldOffset(Offset = "0xD8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846670", Offset = "0x846670")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x846670", Offset = "0x846670")]
	public RequestErrorCode ErrorCode
	{
		[Token(Token = "0x6002639")]
		[Address(RVA = "0x8EABB8", Offset = "0x8EABB8", VA = "0x8EABB8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84670C", Offset = "0x84670C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600263A")]
		[Address(RVA = "0x8EABC0", Offset = "0x8EABC0", VA = "0x8EABC0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84671C", Offset = "0x84671C")]
		private set
		{
		}
	}

	[Token(Token = "0x6002632")]
	[Address(RVA = "0x8EAB38", Offset = "0x8EAB38", VA = "0x8EAB38")]
	public UpdateMultipleSplinteredStatesRequest()
	{
	}

	[Token(Token = "0x600263B")]
	[Address(RVA = "0x8EABC8", Offset = "0x8EABC8", VA = "0x8EABC8")]
	public void SetupRequest(List<SplinteredState> states)
	{
	}

	[Token(Token = "0x600263C")]
	[Address(RVA = "0x8EB034", Offset = "0x8EB034", VA = "0x8EB034", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600263D")]
	[Address(RVA = "0x8EB1C0", Offset = "0x8EB1C0", VA = "0x8EB1C0", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
