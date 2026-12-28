using System;
using System.Reflection;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000024")]
public class fsConfig
{
	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0x10")]
	public Type[] SerializeAttributes;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0x18")]
	public Type[] IgnoreSerializeAttributes;

	[Token(Token = "0x4000025")]
	[FieldOffset(Offset = "0x20")]
	public Type[] IgnoreSerializeTypeAttributes;

	[Token(Token = "0x4000026")]
	[FieldOffset(Offset = "0x28")]
	public fsMemberSerialization DefaultMemberSerialization;

	[Token(Token = "0x4000027")]
	[FieldOffset(Offset = "0x30")]
	public Func<string, MemberInfo, string> GetJsonNameFromMemberName;

	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0x38")]
	public bool EnablePropertySerialization;

	[Token(Token = "0x4000029")]
	[FieldOffset(Offset = "0x39")]
	public bool SerializeNonAutoProperties;

	[Token(Token = "0x400002A")]
	[FieldOffset(Offset = "0x3A")]
	public bool SerializeNonPublicSetProperties;

	[Token(Token = "0x400002B")]
	[FieldOffset(Offset = "0x40")]
	public string CustomDateTimeFormatString;

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x48")]
	public bool Serialize64BitIntegerAsString;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x49")]
	public bool SerializeEnumsAsInteger;

	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817550", Offset = "0x817550")]
	private static Func<string, MemberInfo, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x60000AB")]
	[Address(RVA = "0xD20F70", Offset = "0xD20F70", VA = "0xD20F70")]
	public fsConfig()
	{
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0xD212A8", Offset = "0xD212A8", VA = "0xD212A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817560", Offset = "0x817560")]
	private static string _003CGetJsonNameFromMemberName_003Em__0(string name, MemberInfo info)
	{
		return null;
	}
}
