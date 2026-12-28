using System;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000034")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x8175FC", Offset = "0x8175FC")]
public sealed class fsObjectAttribute : Attribute
{
	[Token(Token = "0x4000043")]
	[FieldOffset(Offset = "0x10")]
	public Type[] PreviousModels;

	[Token(Token = "0x4000044")]
	[FieldOffset(Offset = "0x18")]
	public string VersionString;

	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0x20")]
	public fsMemberSerialization MemberSerialization;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x28")]
	public Type Converter;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x30")]
	public Type Processor;

	[Token(Token = "0x6000110")]
	[Address(RVA = "0xD284B4", Offset = "0xD284B4", VA = "0xD284B4")]
	public fsObjectAttribute()
	{
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0xD284C4", Offset = "0xD284C4", VA = "0xD284C4")]
	public fsObjectAttribute(string versionString, params Type[] previousModels)
	{
	}
}
