using System;
using System.Collections.Generic;
using System.Reflection;
using FullSerializer.Internal;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000045")]
public class fsMetaType
{
	[Token(Token = "0x2000046")]
	public class AotFailureException : Exception
	{
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0xD27738", Offset = "0xD27738", VA = "0xD27738")]
		public AotFailureException(string reason)
		{
		}
	}

	[Token(Token = "0x400007B")]
	[FieldOffset(Offset = "0x0")]
	private static Dictionary<fsConfig, Dictionary<Type, fsMetaType>> _configMetaTypes;

	[Token(Token = "0x400007C")]
	[FieldOffset(Offset = "0x10")]
	public Type ReflectedType;

	[Token(Token = "0x400007E")]
	[FieldOffset(Offset = "0x20")]
	private bool? _hasDefaultConstructorCache;

	[Token(Token = "0x400007F")]
	[FieldOffset(Offset = "0x22")]
	private bool? _isDefaultConstructorPublicCache;

	[Token(Token = "0x17000025")]
	[field: Token(Token = "0x400007D")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817AFC", Offset = "0x817AFC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x817AFC", Offset = "0x817AFC")]
	public fsMetaProperty[] Properties
	{
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0xD1CD44", Offset = "0xD1CD44", VA = "0xD1CD44")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817B38", Offset = "0x817B38")]
		get
		{
			return null;
		}
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0xD26B7C", Offset = "0xD26B7C", VA = "0xD26B7C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817B48", Offset = "0x817B48")]
		private set
		{
		}
	}

	[Token(Token = "0x17000026")]
	public bool HasDefaultConstructor
	{
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0xD27748", Offset = "0xD27748", VA = "0xD27748")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000027")]
	public bool IsDefaultConstructorPublic
	{
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0xD1CCCC", Offset = "0xD1CCCC", VA = "0xD1CCCC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0xD26568", Offset = "0xD26568", VA = "0xD26568")]
	private fsMetaType(fsConfig config, Type reflectedType)
	{
	}

	[Token(Token = "0x60001A6")]
	[Address(RVA = "0xD1CEC4", Offset = "0xD1CEC4", VA = "0xD1CEC4")]
	public static fsMetaType Get(fsConfig config, Type type)
	{
		return null;
	}

	[Token(Token = "0x60001A7")]
	[Address(RVA = "0xD26B84", Offset = "0xD26B84", VA = "0xD26B84")]
	public static void ClearCache()
	{
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0xD2663C", Offset = "0xD2663C", VA = "0xD2663C")]
	private static void CollectProperties(fsConfig config, List<fsMetaProperty> properties, Type reflectedType)
	{
	}

	[Token(Token = "0x60001A9")]
	[Address(RVA = "0xD275C8", Offset = "0xD275C8", VA = "0xD275C8")]
	private static bool IsAutoProperty(PropertyInfo property, MemberInfo[] members)
	{
		return default;
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0xD26D54", Offset = "0xD26D54", VA = "0xD26D54")]
	private static bool CanSerializeProperty(fsConfig config, PropertyInfo property, MemberInfo[] members, bool annotationFreeValue)
	{
		return default;
	}

	[Token(Token = "0x60001AB")]
	[Address(RVA = "0xD27258", Offset = "0xD27258", VA = "0xD27258")]
	private static bool CanSerializeField(fsConfig config, FieldInfo field, bool annotationFreeValue)
	{
		return default;
	}

	[Token(Token = "0x60001AC")]
	[Address(RVA = "0xD1D0FC", Offset = "0xD1D0FC", VA = "0xD1D0FC")]
	public void EmitAotData(bool throwException)
	{
	}

	[Token(Token = "0x60001B1")]
	[Address(RVA = "0xD27AE8", Offset = "0xD27AE8", VA = "0xD27AE8")]
	public object CreateInstance()
	{
		return null;
	}
}
