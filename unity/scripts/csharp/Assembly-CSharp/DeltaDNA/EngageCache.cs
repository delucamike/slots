using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x200080C")]
internal class EngageCache
{
	[Token(Token = "0x4002932")]
	private const string TIMES = "times";

	[Token(Token = "0x4002933")]
	[FieldOffset(Offset = "0x0")]
	private static object LOCK;

	[Token(Token = "0x4002934")]
	[FieldOffset(Offset = "0x10")]
	private readonly Settings settings;

	[Token(Token = "0x4002935")]
	[FieldOffset(Offset = "0x18")]
	private readonly string location;

	[Token(Token = "0x4002936")]
	[FieldOffset(Offset = "0x20")]
	private readonly IDictionary<string, string> cache;

	[Token(Token = "0x4002937")]
	[FieldOffset(Offset = "0x28")]
	private readonly IDictionary<string, DateTime> times;

	[Token(Token = "0x4002938")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DD84", Offset = "0x84DD84")]
	private static Func<string, string> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4002939")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DD94", Offset = "0x84DD94")]
	private static Func<string, string> _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x400293A")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DDA4", Offset = "0x84DDA4")]
	private static Func<string, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x400293B")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DDB4", Offset = "0x84DDB4")]
	private static Func<string, DateTime> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x400293C")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DDC4", Offset = "0x84DDC4")]
	private static Func<KeyValuePair<string, DateTime>, string> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x6002F36")]
	[Address(RVA = "0xC78638", Offset = "0xC78638", VA = "0xC78638")]
	internal EngageCache(Settings settings)
	{
	}

	[Token(Token = "0x6002F37")]
	[Address(RVA = "0xC81380", Offset = "0xC81380", VA = "0xC81380")]
	internal void Put(string decisionPoint, string flavour, string data)
	{
	}

	[Token(Token = "0x6002F38")]
	[Address(RVA = "0xC81670", Offset = "0xC81670", VA = "0xC81670")]
	internal string Get(string decisionPoint, string flavour)
	{
		return null;
	}

	[Token(Token = "0x6002F39")]
	[Address(RVA = "0xC78FC8", Offset = "0xC78FC8", VA = "0xC78FC8")]
	internal void Save()
	{
	}

	[Token(Token = "0x6002F3A")]
	[Address(RVA = "0xC79718", Offset = "0xC79718", VA = "0xC79718")]
	internal void Clear()
	{
	}

	[Token(Token = "0x6002F3B")]
	[Address(RVA = "0xC81F4C", Offset = "0xC81F4C", VA = "0xC81F4C")]
	private void CreateDirectory()
	{
	}

	[Token(Token = "0x6002F3C")]
	[Address(RVA = "0xC81F98", Offset = "0xC81F98", VA = "0xC81F98")]
	private static string Key(string decisionPoint, string flavour)
	{
		return null;
	}

	[Token(Token = "0x6002F3E")]
	[Address(RVA = "0xC820BC", Offset = "0xC820BC", VA = "0xC820BC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DDD4", Offset = "0x84DDD4")]
	private static string _003CEngageCache_003Em__0(string e)
	{
		return null;
	}

	[Token(Token = "0x6002F3F")]
	[Address(RVA = "0xC82180", Offset = "0xC82180", VA = "0xC82180")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DDE4", Offset = "0x84DDE4")]
	private static DateTime _003CEngageCache_003Em__1(string e)
	{
		return default;
	}

	[Token(Token = "0x6002F40")]
	[Address(RVA = "0xC82298", Offset = "0xC82298", VA = "0xC82298")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DDF4", Offset = "0x84DDF4")]
	private static string _003CSave_003Em__2(KeyValuePair<string, DateTime> e)
	{
		return null;
	}
}
