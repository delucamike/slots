using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20007AF")]
public class Callback
{
	[Token(Token = "0x4002813")]
	[FieldOffset(Offset = "0x10")]
	private HashSet<Action> _callback;

	[Token(Token = "0x4002814")]
	[FieldOffset(Offset = "0x18")]
	private HashSet<Action> _callbackAdd;

	[Token(Token = "0x4002815")]
	[FieldOffset(Offset = "0x20")]
	private HashSet<Action> _callbackRemove;

	[Token(Token = "0x4002816")]
	[FieldOffset(Offset = "0x28")]
	private bool _callbackInvoking;

	[Token(Token = "0x6002C10")]
	[Address(RVA = "0x19162EC", Offset = "0x19162EC", VA = "0x19162EC")]
	public Callback()
	{
	}

	[Token(Token = "0x6002C11")]
	[Address(RVA = "0x1916394", Offset = "0x1916394", VA = "0x1916394")]
	public void Invoke()
	{
	}

	[Token(Token = "0x6002C12")]
	[Address(RVA = "0x19165EC", Offset = "0x19165EC", VA = "0x19165EC")]
	public static Callback operator +(Callback a, Action b)
	{
		return null;
	}

	[Token(Token = "0x6002C13")]
	[Address(RVA = "0x19166C4", Offset = "0x19166C4", VA = "0x19166C4")]
	public static Callback operator -(Callback a, Action b)
	{
		return null;
	}

	[Token(Token = "0x6002C14")]
	[Address(RVA = "0x191679C", Offset = "0x191679C", VA = "0x191679C")]
	public static implicit operator Action(Callback a)
	{
		return null;
	}
}
