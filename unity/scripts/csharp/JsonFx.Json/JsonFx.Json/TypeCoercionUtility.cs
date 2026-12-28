using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x200000E")]
public class TypeCoercionUtility
{
	[Token(Token = "0x4000027")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<Type, Dictionary<string, MemberInfo>> memberMapCache;

	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0x18")]
	private bool allowNullValueTypes;

	[Token(Token = "0x1700000B")]
	private Dictionary<Type, Dictionary<string, MemberInfo>> MemberMapCache
	{
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x17ACC3C", Offset = "0x17ACC3C", VA = "0x17ACC3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x17A8350", Offset = "0x17A8350", VA = "0x17A8350")]
	public TypeCoercionUtility()
	{
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x17A80C0", Offset = "0x17A80C0", VA = "0x17A80C0")]
	public object ProcessTypeHint(IDictionary result, string typeInfo, out Type objectType, out Dictionary<string, MemberInfo> memberMap)
	{
		return null;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x17ACCB0", Offset = "0x17ACCB0", VA = "0x17ACCB0", Slot = "4")]
	public virtual object InstantiateObject(Type objectType, out Dictionary<string, MemberInfo> memberMap)
	{
		return null;
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x17AD09C", Offset = "0x17AD09C", VA = "0x17AD09C")]
	protected Dictionary<string, MemberInfo> CreateMemberMap(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x17A7E84", Offset = "0x17A7E84", VA = "0x17A7E84")]
	public static Type GetMemberInfo(Dictionary<string, MemberInfo> memberMap, string memberName, out MemberInfo memberInfo)
	{
		return null;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x17AD3EC", Offset = "0x17AD3EC", VA = "0x17AD3EC", Slot = "5")]
	public virtual void SetMemberValue(object result, Type memberType, MemberInfo memberInfo, object value)
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x17AD6B0", Offset = "0x17AD6B0", VA = "0x17AD6B0", Slot = "6")]
	public virtual object CoerceType(Type targetType, object value)
	{
		return null;
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x17AE574", Offset = "0x17AE574", VA = "0x17AE574", Slot = "7")]
	protected virtual object CoerceType(Type targetType, IDictionary value, out Dictionary<string, MemberInfo> memberMap)
	{
		return null;
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x17AE964", Offset = "0x17AE964", VA = "0x17AE964", Slot = "8")]
	protected virtual object CoerceList(Type targetType, Type arrayType, IEnumerable value)
	{
		return null;
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x17AF66C", Offset = "0x17AF66C", VA = "0x17AF66C", Slot = "9")]
	protected virtual Array CoerceArray(Type elementType, IEnumerable value)
	{
		return null;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x17AE4B0", Offset = "0x17AE4B0", VA = "0x17AE4B0")]
	private static bool IsNullable(Type type)
	{
		return default;
	}
}
