using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace Newtonsoft.Json;

[Token(Token = "0x20008E0")]
public abstract class JsonReader : IDisposable
{
	[Token(Token = "0x20008E1")]
	protected enum State
	{
		[Token(Token = "0x4002C94")]
		Start,
		[Token(Token = "0x4002C95")]
		Complete,
		[Token(Token = "0x4002C96")]
		Property,
		[Token(Token = "0x4002C97")]
		ObjectStart,
		[Token(Token = "0x4002C98")]
		Object,
		[Token(Token = "0x4002C99")]
		ArrayStart,
		[Token(Token = "0x4002C9A")]
		Array,
		[Token(Token = "0x4002C9B")]
		Closed,
		[Token(Token = "0x4002C9C")]
		PostValue,
		[Token(Token = "0x4002C9D")]
		ConstructorStart,
		[Token(Token = "0x4002C9E")]
		Constructor,
		[Token(Token = "0x4002C9F")]
		Error,
		[Token(Token = "0x4002CA0")]
		Finished
	}

	[Token(Token = "0x4002C8A")]
	[FieldOffset(Offset = "0x10")]
	private JsonToken _token;

	[Token(Token = "0x4002C8B")]
	[FieldOffset(Offset = "0x18")]
	private object _value;

	[Token(Token = "0x4002C8C")]
	[FieldOffset(Offset = "0x20")]
	private Type _valueType;

	[Token(Token = "0x4002C8D")]
	[FieldOffset(Offset = "0x28")]
	private char _quoteChar;

	[Token(Token = "0x4002C8E")]
	[FieldOffset(Offset = "0x2C")]
	private State _currentState;

	[Token(Token = "0x4002C8F")]
	[FieldOffset(Offset = "0x30")]
	private JTokenType _currentTypeContext;

	[Token(Token = "0x4002C90")]
	[FieldOffset(Offset = "0x34")]
	private int _top;

	[Token(Token = "0x4002C91")]
	[FieldOffset(Offset = "0x38")]
	private readonly List<JTokenType> _stack;

	[Token(Token = "0x1700066D")]
	protected State CurrentState
	{
		[Token(Token = "0x6003649")]
		[Address(RVA = "0xE76798", Offset = "0xE76798", VA = "0xE76798")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700066E")]
	[field: Token(Token = "0x4002C92")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855FD0", Offset = "0x855FD0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855FD0", Offset = "0x855FD0")]
	public bool CloseInput
	{
		[Token(Token = "0x600364A")]
		[Address(RVA = "0xE766F0", Offset = "0xE766F0", VA = "0xE766F0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85600C", Offset = "0x85600C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600364B")]
		[Address(RVA = "0xE89888", Offset = "0xE89888", VA = "0xE89888")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85601C", Offset = "0x85601C")]
		set
		{
		}
	}

	[Token(Token = "0x1700066F")]
	public virtual char QuoteChar
	{
		[Token(Token = "0x600364C")]
		[Address(RVA = "0xE89910", Offset = "0xE89910", VA = "0xE89910", Slot = "5")]
		get
		{
			return default;
		}
		[Token(Token = "0x600364D")]
		[Address(RVA = "0xE89918", Offset = "0xE89918", VA = "0xE89918", Slot = "6")]
		protected internal set
		{
		}
	}

	[Token(Token = "0x17000670")]
	public virtual JsonToken TokenType
	{
		[Token(Token = "0x600364E")]
		[Address(RVA = "0xE89920", Offset = "0xE89920", VA = "0xE89920", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000671")]
	public virtual object Value
	{
		[Token(Token = "0x600364F")]
		[Address(RVA = "0xE89928", Offset = "0xE89928", VA = "0xE89928", Slot = "8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000672")]
	public virtual Type ValueType
	{
		[Token(Token = "0x6003650")]
		[Address(RVA = "0xE89930", Offset = "0xE89930", VA = "0xE89930", Slot = "9")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000673")]
	public virtual int Depth
	{
		[Token(Token = "0x6003651")]
		[Address(RVA = "0xE89938", Offset = "0xE89938", VA = "0xE89938", Slot = "10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003648")]
	[Address(RVA = "0xE74DD0", Offset = "0xE74DD0", VA = "0xE74DD0")]
	protected JsonReader()
	{
	}

	[Token(Token = "0x6003652")]
	[Address(RVA = "0xE89894", Offset = "0xE89894", VA = "0xE89894")]
	private void Push(JTokenType value)
	{
	}

	[Token(Token = "0x6003653")]
	[Address(RVA = "0xE89A44", Offset = "0xE89A44", VA = "0xE89A44")]
	private JTokenType Pop()
	{
		return default;
	}

	[Token(Token = "0x6003654")]
	[Address(RVA = "0xE89B24", Offset = "0xE89B24", VA = "0xE89B24")]
	private JTokenType Peek()
	{
		return default;
	}

	[Token(Token = "0x6003655")]
	public abstract bool Read();

	[Token(Token = "0x6003656")]
	public abstract byte[] ReadAsBytes();

	[Token(Token = "0x6003657")]
	public abstract decimal? ReadAsDecimal();

	[Token(Token = "0x6003658")]
	public abstract DateTimeOffset? ReadAsDateTimeOffset();

	[Token(Token = "0x6003659")]
	[Address(RVA = "0xE89B2C", Offset = "0xE89B2C", VA = "0xE89B2C")]
	public void Skip()
	{
	}

	[Token(Token = "0x600365A")]
	[Address(RVA = "0xE767A0", Offset = "0xE767A0", VA = "0xE767A0")]
	protected void SetToken(JsonToken newToken)
	{
	}

	[Token(Token = "0x600365B")]
	[Address(RVA = "0xE89BA0", Offset = "0xE89BA0", VA = "0xE89BA0", Slot = "15")]
	protected virtual void SetToken(JsonToken newToken, object value)
	{
	}

	[Token(Token = "0x600365C")]
	[Address(RVA = "0xE89CA8", Offset = "0xE89CA8", VA = "0xE89CA8")]
	private void ValidateEnd(JsonToken endToken)
	{
	}

	[Token(Token = "0x600365D")]
	[Address(RVA = "0xE8A03C", Offset = "0xE8A03C", VA = "0xE8A03C")]
	protected void SetStateBasedOnCurrent()
	{
	}

	[Token(Token = "0x600365E")]
	[Address(RVA = "0xE8A1F0", Offset = "0xE8A1F0", VA = "0xE8A1F0")]
	internal static bool IsPrimitiveToken(JsonToken token)
	{
		return default;
	}

	[Token(Token = "0x600365F")]
	[Address(RVA = "0xE89978", Offset = "0xE89978", VA = "0xE89978")]
	internal static bool IsStartToken(JsonToken token)
	{
		return default;
	}

	[Token(Token = "0x6003660")]
	[Address(RVA = "0xE89E94", Offset = "0xE89E94", VA = "0xE89E94")]
	private JTokenType GetTypeForCloseToken(JsonToken token)
	{
		return default;
	}

	[Token(Token = "0x6003661")]
	[Address(RVA = "0xE8A210", Offset = "0xE8A210", VA = "0xE8A210", Slot = "4")]
	private void System_002EIDisposable_002EDispose()
	{
	}

	[Token(Token = "0x6003662")]
	[Address(RVA = "0xE8A224", Offset = "0xE8A224", VA = "0xE8A224", Slot = "16")]
	protected virtual void Dispose(bool disposing)
	{
	}

	[Token(Token = "0x6003663")]
	[Address(RVA = "0xE766DC", Offset = "0xE766DC", VA = "0xE766DC", Slot = "17")]
	public virtual void Close()
	{
	}
}
