using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007FF")]
public class Engagement<T> where T : Engagement<T>
{
	[Token(Token = "0x40028E6")]
	[FieldOffset(Offset = "0x0")]
	private readonly Params parameters;

	[Token(Token = "0x40028E7")]
	[FieldOffset(Offset = "0x0")]
	private string response;

	[Token(Token = "0x170004EE")]
	[field: Token(Token = "0x40028E8")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D420", Offset = "0x84D420")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D420", Offset = "0x84D420")]
	public string DecisionPoint
	{
		[Token(Token = "0x6002EA7")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D54C", Offset = "0x84D54C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002EA8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D55C", Offset = "0x84D55C")]
		private set
		{
		}
	}

	[Token(Token = "0x170004EF")]
	[field: Token(Token = "0x40028E9")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D45C", Offset = "0x84D45C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D45C", Offset = "0x84D45C")]
	public string Flavour
	{
		[Token(Token = "0x6002EA9")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D56C", Offset = "0x84D56C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002EAA")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D57C", Offset = "0x84D57C")]
		internal set
		{
		}
	}

	[Token(Token = "0x170004F0")]
	public string Raw
	{
		[Token(Token = "0x6002EAD")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002EAE")]
		set
		{
		}
	}

	[Token(Token = "0x170004F1")]
	[field: Token(Token = "0x40028EA")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D498", Offset = "0x84D498")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D498", Offset = "0x84D498")]
	public int StatusCode
	{
		[Token(Token = "0x6002EAF")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D58C", Offset = "0x84D58C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002EB0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D59C", Offset = "0x84D59C")]
		set
		{
		}
	}

	[Token(Token = "0x170004F2")]
	[field: Token(Token = "0x40028EB")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D4D4", Offset = "0x84D4D4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D4D4", Offset = "0x84D4D4")]
	public string Error
	{
		[Token(Token = "0x6002EB1")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D5AC", Offset = "0x84D5AC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002EB2")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D5BC", Offset = "0x84D5BC")]
		set
		{
		}
	}

	[Token(Token = "0x170004F3")]
	[field: Token(Token = "0x40028EC")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D510", Offset = "0x84D510")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84D510", Offset = "0x84D510")]
	public Dictionary<string, object> JSON
	{
		[Token(Token = "0x6002EB3")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D5CC", Offset = "0x84D5CC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002EB4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84D5DC", Offset = "0x84D5DC")]
		internal set
		{
		}
	}

	[Token(Token = "0x6002EA5")]
	public Engagement(string decisionPoint)
	{
	}

	[Token(Token = "0x6002EA6")]
	internal Engagement(string decisionPoint, Params parameters)
	{
	}

	[Token(Token = "0x6002EAB")]
	public T AddParam(string key, object value)
	{
		return null;
	}

	[Token(Token = "0x6002EAC")]
	public Dictionary<string, object> AsDictionary()
	{
		return null;
	}

	[Token(Token = "0x6002EB5")]
	internal string GetDecisionPointAndFlavour()
	{
		return null;
	}

	[Token(Token = "0x6002EB6")]
	public override string ToString()
	{
		return null;
	}
}
[Token(Token = "0x2000800")]
public class Engagement : Engagement<Engagement>
{
	[Token(Token = "0x6002EB7")]
	[Address(RVA = "0xC7C038", Offset = "0xC7C038", VA = "0xC7C038")]
	public Engagement(string decisionPoint)
	{
	}

	[Token(Token = "0x6002EB8")]
	[Address(RVA = "0xC832F4", Offset = "0xC832F4", VA = "0xC832F4")]
	internal Engagement(string decisionPoint, Params parameters)
	{
	}
}
