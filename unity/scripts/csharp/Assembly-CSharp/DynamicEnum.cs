using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20007B2")]
public abstract class DynamicEnum
{
	[Token(Token = "0x4002819")]
	[FieldOffset(Offset = "0x1")]
	private static bool Initializing;

	[Token(Token = "0x400281A")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	protected string _value;

	[Token(Token = "0x1700048A")]
	[field: Token(Token = "0x4002818")]
	[field: FieldOffset(Offset = "0x0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B39C", Offset = "0x84B39C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84B39C", Offset = "0x84B39C")]
	protected static bool Initialized
	{
		[Token(Token = "0x6002C1C")]
		[Address(RVA = "0x931C24", Offset = "0x931C24", VA = "0x931C24")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B3E8", Offset = "0x84B3E8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002C1D")]
		[Address(RVA = "0x931C8C", Offset = "0x931C8C", VA = "0x931C8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B3F8", Offset = "0x84B3F8")]
		private set
		{
		}
	}

	[Token(Token = "0x6002C1A")]
	[Address(RVA = "0x931930", Offset = "0x931930", VA = "0x931930")]
	static DynamicEnum()
	{
	}

	[Token(Token = "0x6002C1B")]
	[Address(RVA = "0x931C1C", Offset = "0x931C1C", VA = "0x931C1C")]
	protected DynamicEnum()
	{
	}

	[Token(Token = "0x6002C1E")]
	[Address(RVA = "0x931934", Offset = "0x931934", VA = "0x931934")]
	protected static void Initialize()
	{
	}

	[Token(Token = "0x6002C1F")]
	[Address(RVA = "0x931CFC", Offset = "0x931CFC", VA = "0x931CFC")]
	public static object Define(string value, Type t, bool setPersistent = false)
	{
		return null;
	}

	[Token(Token = "0x6002C20")]
	[Address(RVA = "0x9320B4", Offset = "0x9320B4", VA = "0x9320B4")]
	public static Array GetValues(Type t, bool persistentOnly = false)
	{
		return null;
	}

	[Token(Token = "0x6002C21")]
	[Address(RVA = "0x93224C", Offset = "0x93224C", VA = "0x93224C")]
	public static string[] GetNames(Type t, bool persistentOnly = false)
	{
		return null;
	}

	[Token(Token = "0x6002C22")]
	[Address(RVA = "0x932408", Offset = "0x932408", VA = "0x932408")]
	public static void RemoveNonPersistentValues(Type t)
	{
	}

	[Token(Token = "0x6002C23")]
	[Address(RVA = "0x931E8C", Offset = "0x931E8C", VA = "0x931E8C")]
	private static Type GetDynamicEnumType(Type t)
	{
		return null;
	}
}
[Serializable]
[Token(Token = "0x20007B3")]
public abstract class DynamicEnum<T> : DynamicEnum, ISerializationCallbackReceiver where T : DynamicEnum<T>, new()
{
	[Token(Token = "0x400281B")]
	[FieldOffset(Offset = "0x0")]
	private static Dictionary<string, WeakReference> Values;

	[Token(Token = "0x400281C")]
	[FieldOffset(Offset = "0x0")]
	private static HashSet<T> PersistentValues;

	[Token(Token = "0x1700048B")]
	[field: Token(Token = "0x400281D")]
	[field: FieldOffset(Offset = "0x0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B408", Offset = "0x84B408")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84B408", Offset = "0x84B408")]
	public bool IsInitial
	{
		[Token(Token = "0x6002C26")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B444", Offset = "0x84B444")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002C27")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B454", Offset = "0x84B454")]
		private set
		{
		}
	}

	[Token(Token = "0x1700048C")]
	public bool IsPersistent
	{
		[Token(Token = "0x6002C28")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002C24")]
	static DynamicEnum()
	{
	}

	[Token(Token = "0x6002C25")]
	protected DynamicEnum()
	{
	}

	[Token(Token = "0x6002C29")]
	public bool Remove()
	{
		return default;
	}

	[Token(Token = "0x6002C2A")]
	public void SetPersistent()
	{
	}

	[Token(Token = "0x6002C2B")]
	public static implicit operator T(DynamicEnum<T> value)
	{
		return null;
	}

	[Token(Token = "0x6002C2C")]
	public static implicit operator DynamicEnum<T>(string value)
	{
		return null;
	}

	[Token(Token = "0x6002C2D")]
	public static T Define(string stringValue, bool setPersistent = false)
	{
		return null;
	}

	[Token(Token = "0x6002C2E")]
	private static void Register(T result)
	{
	}

	[Token(Token = "0x6002C2F")]
	public static implicit operator string(DynamicEnum<T> value)
	{
		return null;
	}

	[Token(Token = "0x6002C30")]
	public static bool operator ==(DynamicEnum<T> a, DynamicEnum<T> b)
	{
		return default;
	}

	[Token(Token = "0x6002C31")]
	public static bool operator !=(DynamicEnum<T> a, DynamicEnum<T> b)
	{
		return default;
	}

	[Token(Token = "0x6002C32")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6002C33")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6002C34")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6002C35")]
	public static T[] GetValues(bool persistentOnly = false)
	{
		return null;
	}

	[Token(Token = "0x6002C36")]
	public static string[] GetNames(bool persistentOnly = false)
	{
		return null;
	}

	[Token(Token = "0x6002C37")]
	public static void RemoveNonPersistentValues()
	{
	}

	[Token(Token = "0x6002C38")]
	private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
	{
	}

	[Token(Token = "0x6002C39")]
	private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
	{
	}
}
