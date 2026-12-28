using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006AB")]
public class GetMultipleSplinteredStatesRequest : BaseRequest<GetMultipleSplinteredStatesRequest>
{
	[Token(Token = "0x1700037E")]
	[field: Token(Token = "0x400251F")]
	[field: FieldOffset(Offset = "0xC0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846224", Offset = "0x846224")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x846224", Offset = "0x846224")]
	public string PlayerId
	{
		[Token(Token = "0x6002613")]
		[Address(RVA = "0x9A8728", Offset = "0x9A8728", VA = "0x9A8728")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846314", Offset = "0x846314")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002614")]
		[Address(RVA = "0x9A8730", Offset = "0x9A8730", VA = "0x9A8730")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846324", Offset = "0x846324")]
		private set
		{
		}
	}

	[Token(Token = "0x1700037F")]
	[field: Token(Token = "0x4002520")]
	[field: FieldOffset(Offset = "0xC8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846260", Offset = "0x846260")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x846260", Offset = "0x846260")]
	public string StateName
	{
		[Token(Token = "0x6002615")]
		[Address(RVA = "0x9A8738", Offset = "0x9A8738", VA = "0x9A8738")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846334", Offset = "0x846334")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002616")]
		[Address(RVA = "0x9A8740", Offset = "0x9A8740", VA = "0x9A8740")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846344", Offset = "0x846344")]
		private set
		{
		}
	}

	[Token(Token = "0x17000380")]
	[field: Token(Token = "0x4002521")]
	[field: FieldOffset(Offset = "0xD0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84629C", Offset = "0x84629C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84629C", Offset = "0x84629C")]
	public string Segment
	{
		[Token(Token = "0x6002617")]
		[Address(RVA = "0x9A8748", Offset = "0x9A8748", VA = "0x9A8748")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846354", Offset = "0x846354")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002618")]
		[Address(RVA = "0x9A8750", Offset = "0x9A8750", VA = "0x9A8750")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846364", Offset = "0x846364")]
		private set
		{
		}
	}

	[Token(Token = "0x17000381")]
	[field: Token(Token = "0x4002522")]
	[field: FieldOffset(Offset = "0xD8")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8462D8", Offset = "0x8462D8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8462D8", Offset = "0x8462D8")]
	public List<SplinteredState> ResponseSplinteredStates
	{
		[Token(Token = "0x6002619")]
		[Address(RVA = "0x9A8758", Offset = "0x9A8758", VA = "0x9A8758")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846374", Offset = "0x846374")]
		get
		{
			return null;
		}
		[Token(Token = "0x600261A")]
		[Address(RVA = "0x9A8760", Offset = "0x9A8760", VA = "0x9A8760")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846384", Offset = "0x846384")]
		private set
		{
		}
	}

	[Token(Token = "0x6002612")]
	[Address(RVA = "0x9A86D8", Offset = "0x9A86D8", VA = "0x9A86D8")]
	public GetMultipleSplinteredStatesRequest()
	{
	}

	[Token(Token = "0x600261B")]
	[Address(RVA = "0x9A8768", Offset = "0x9A8768", VA = "0x9A8768")]
	public void SetupRequest(string stateName, string segment = "")
	{
	}

	[Token(Token = "0x600261C")]
	[Address(RVA = "0x9A89DC", Offset = "0x9A89DC", VA = "0x9A89DC", Slot = "21")]
	public override void PendingUpdate()
	{
	}

	[Token(Token = "0x600261D")]
	[Address(RVA = "0x9A8AA0", Offset = "0x9A8AA0", VA = "0x9A8AA0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600261E")]
	[Address(RVA = "0x9A8BCC", Offset = "0x9A8BCC", VA = "0x9A8BCC")]
	private void AddExtraInfoOnSplinteredState(string userId, string stateName, string segment)
	{
	}

	[Token(Token = "0x600261F")]
	[Address(RVA = "0x9A895C", Offset = "0x9A895C", VA = "0x9A895C")]
	private string GetRequestUrl()
	{
		return null;
	}
}
