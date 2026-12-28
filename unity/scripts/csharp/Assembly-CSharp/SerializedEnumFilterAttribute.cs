using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200052C")]
public class SerializedEnumFilterAttribute : PropertyAttribute
{
	[Token(Token = "0x170002C9")]
	[field: Token(Token = "0x4001E83")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842E04", Offset = "0x842E04")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x842E04", Offset = "0x842E04")]
	public Type enumType
	{
		[Token(Token = "0x6001F96")]
		[Address(RVA = "0x96C94C", Offset = "0x96C94C", VA = "0x96C94C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842E7C", Offset = "0x842E7C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001F97")]
		[Address(RVA = "0x96C938", Offset = "0x96C938", VA = "0x96C938")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842E8C", Offset = "0x842E8C")]
		private set
		{
		}
	}

	[Token(Token = "0x170002CA")]
	[field: Token(Token = "0x4001E84")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842E40", Offset = "0x842E40")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x842E40", Offset = "0x842E40")]
	public bool isMask
	{
		[Token(Token = "0x6001F98")]
		[Address(RVA = "0x96C954", Offset = "0x96C954", VA = "0x96C954")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842E9C", Offset = "0x842E9C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001F99")]
		[Address(RVA = "0x96C940", Offset = "0x96C940", VA = "0x96C940")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842EAC", Offset = "0x842EAC")]
		private set
		{
		}
	}

	[Token(Token = "0x6001F95")]
	[Address(RVA = "0x96C8F8", Offset = "0x96C8F8", VA = "0x96C8F8")]
	public SerializedEnumFilterAttribute(Type enumType, bool isMask = false)
	{
	}
}
