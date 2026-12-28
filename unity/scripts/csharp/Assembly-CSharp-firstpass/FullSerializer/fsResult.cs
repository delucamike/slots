using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000037")]
public struct fsResult
{
	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0x0")]
	private static readonly string[] EmptyStringArray;

	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0x0")]
	private bool _success;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x8")]
	private List<string> _messages;

	[Token(Token = "0x400004D")]
	[FieldOffset(Offset = "0x8")]
	public static fsResult Success;

	[Token(Token = "0x17000014")]
	public bool Failed
	{
		[Token(Token = "0x6000121")]
		[Address(RVA = "0xD28948", Offset = "0xD28948", VA = "0xD28948")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000015")]
	public bool Succeeded
	{
		[Token(Token = "0x6000122")]
		[Address(RVA = "0xD28958", Offset = "0xD28958", VA = "0xD28958")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000016")]
	public bool HasWarnings
	{
		[Token(Token = "0x6000123")]
		[Address(RVA = "0xD289C8", Offset = "0xD289C8", VA = "0xD289C8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000017")]
	public Exception AsException
	{
		[Token(Token = "0x6000126")]
		[Address(RVA = "0xD28C64", Offset = "0xD28C64", VA = "0xD28C64")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000018")]
	public IEnumerable<string> RawMessages
	{
		[Token(Token = "0x6000127")]
		[Address(RVA = "0xD28C6C", Offset = "0xD28C6C", VA = "0xD28C6C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000019")]
	public string FormattedMessages
	{
		[Token(Token = "0x6000128")]
		[Address(RVA = "0xD28C74", Offset = "0xD28C74", VA = "0xD28C74")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600011B")]
	[Address(RVA = "0xD2870C", Offset = "0xD2870C", VA = "0xD2870C")]
	public void AddMessage(string message)
	{
	}

	[Token(Token = "0x600011C")]
	[Address(RVA = "0xD287C4", Offset = "0xD287C4", VA = "0xD287C4")]
	public void AddMessages(fsResult result)
	{
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0xD2888C", Offset = "0xD2888C", VA = "0xD2888C")]
	public fsResult Merge(fsResult other)
	{
		return default;
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0xD28894", Offset = "0xD28894", VA = "0xD28894")]
	public static fsResult Warn(string warning)
	{
		return default;
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0xD20768", Offset = "0xD20768", VA = "0xD20768")]
	public static fsResult Fail(string warning)
	{
		return default;
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0xD28920", Offset = "0xD28920", VA = "0xD28920")]
	public static fsResult operator +(fsResult a, fsResult b)
	{
		return default;
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0xD28AB4", Offset = "0xD28AB4", VA = "0xD28AB4")]
	public fsResult AssertSuccess()
	{
		return default;
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0xD28BBC", Offset = "0xD28BBC", VA = "0xD28BBC")]
	public fsResult AssertSuccessWithoutWarnings()
	{
		return default;
	}
}
