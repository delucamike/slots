using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200052D")]
public abstract class SerializedFilter
{
	[Token(Token = "0x200052E")]
	public enum ComparatorType
	{
		[Token(Token = "0x4001E86")]
		IsEqualTo,
		[Token(Token = "0x4001E87")]
		IsNotEqualTo,
		[Token(Token = "0x4001E88")]
		IsLowerThan,
		[Token(Token = "0x4001E89")]
		IsLowerOrEqualTo,
		[Token(Token = "0x4001E8A")]
		IsGreaterOrEqualTo,
		[Token(Token = "0x4001E8B")]
		IsGreaterThan,
		[Token(Token = "0x4001E8C")]
		IsIn,
		[Token(Token = "0x4001E8D")]
		IsNotIn
	}

	[Token(Token = "0x6001F9A")]
	[Address(RVA = "0x96D0F8", Offset = "0x96D0F8", VA = "0x96D0F8")]
	protected SerializedFilter()
	{
	}
}
[Serializable]
[Token(Token = "0x200052F")]
public class SerializedFilter<T> : SerializedFilter where T : IComparable
{
	[Token(Token = "0x4001E8E")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected bool _isEnabled;

	[Token(Token = "0x4001E8F")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected ComparatorType _comparator;

	[Token(Token = "0x4001E90")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected T _value;

	[Token(Token = "0x4001E91")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x842EEC", Offset = "0x842EEC")]
	protected List<T> _values;

	[Token(Token = "0x4001E92")]
	[FieldOffset(Offset = "0x0")]
	private T[] _valuesCached;

	[Token(Token = "0x170002CB")]
	public bool isEnabled
	{
		[Token(Token = "0x6001F9C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002CC")]
	public ComparatorType Comparator
	{
		[Token(Token = "0x6001F9D")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002CD")]
	public T Value
	{
		[Token(Token = "0x6001F9E")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (T)null;
		}
	}

	[Token(Token = "0x170002CE")]
	public T[] Values
	{
		[Token(Token = "0x6001F9F")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001F9B")]
	public SerializedFilter()
	{
	}

	[Token(Token = "0x6001FA0")]
	public virtual bool Validate(T value, bool valueIfDisable = true)
	{
		return default;
	}

	[Token(Token = "0x6001FA1")]
	protected virtual bool ValidateIsNotEqualTo(T value)
	{
		return default;
	}

	[Token(Token = "0x6001FA2")]
	protected virtual bool ValidateIsLowerThan(T value)
	{
		return default;
	}

	[Token(Token = "0x6001FA3")]
	protected virtual bool ValidateIsLowerOrEqualTo(T value)
	{
		return default;
	}

	[Token(Token = "0x6001FA4")]
	protected virtual bool ValidateIsGreaterThan(T value)
	{
		return default;
	}

	[Token(Token = "0x6001FA5")]
	protected virtual bool ValidateIsGreaterOrEqualTo(T value)
	{
		return default;
	}

	[Token(Token = "0x6001FA6")]
	protected virtual bool ValidateIsEqualTo(T value)
	{
		return default;
	}

	[Token(Token = "0x6001FA7")]
	protected virtual bool ValidateIsNotIn(T value)
	{
		return default;
	}

	[Token(Token = "0x6001FA8")]
	protected virtual bool ValidateIsIn(T value)
	{
		return default;
	}
}
