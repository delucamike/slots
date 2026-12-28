using System;
using System.ComponentModel;
using System.Globalization;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000951")]
internal static class ConvertUtils
{
	[Token(Token = "0x2000952")]
	internal struct TypeConvertKey : IEquatable<TypeConvertKey>
	{
		[Token(Token = "0x4002E8E")]
		[FieldOffset(Offset = "0x0")]
		private readonly Type _initialType;

		[Token(Token = "0x4002E8F")]
		[FieldOffset(Offset = "0x8")]
		private readonly Type _targetType;

		[Token(Token = "0x17000791")]
		public Type InitialType
		{
			[Token(Token = "0x6003C4B")]
			[Address(RVA = "0xBC135C", Offset = "0xBC135C", VA = "0xBC135C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000792")]
		public Type TargetType
		{
			[Token(Token = "0x6003C4C")]
			[Address(RVA = "0xBC1364", Offset = "0xBC1364", VA = "0xBC1364")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6003C4A")]
		[Address(RVA = "0xBC1354", Offset = "0xBC1354", VA = "0xBC1354")]
		public TypeConvertKey(Type initialType, Type targetType)
		{
		}

		[Token(Token = "0x6003C4D")]
		[Address(RVA = "0xBC13C8", Offset = "0xBC13C8", VA = "0xBC13C8", Slot = "2")]
		public override int GetHashCode()
		{
			return default;
		}

		[Token(Token = "0x6003C4E")]
		[Address(RVA = "0xBC148C", Offset = "0xBC148C", VA = "0xBC148C", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default;
		}

		[Token(Token = "0x6003C4F")]
		[Address(RVA = "0xBC1494", Offset = "0xBC1494", VA = "0xBC1494", Slot = "4")]
		public bool Equals(TypeConvertKey other)
		{
			return default;
		}
	}

	[Token(Token = "0x4002E8C")]
	[FieldOffset(Offset = "0x0")]
	private static readonly ThreadSafeStore<TypeConvertKey, Func<object, object>> CastConverters;

	[Token(Token = "0x4002E8D")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A280", Offset = "0x85A280")]
	private static Func<TypeConvertKey, Func<object, object>> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x6003C37")]
	[Address(RVA = "0xBBF7F0", Offset = "0xBBF7F0", VA = "0xBBF7F0")]
	private static Func<object, object> CreateCastConverter(TypeConvertKey t)
	{
		return null;
	}

	[Token(Token = "0x6003C38")]
	[Address(RVA = "0xBBFA40", Offset = "0xBBFA40", VA = "0xBBFA40")]
	public static bool CanConvertType(Type initialType, Type targetType, bool allowTypeNameToString)
	{
		return default;
	}

	[Token(Token = "0x6003C39")]
	[Address(RVA = "0xBBFEC4", Offset = "0xBBFEC4", VA = "0xBBFEC4")]
	private static bool IsComponentConverter(TypeConverter converter)
	{
		return default;
	}

	[Token(Token = "0x6003C3A")]
	public static T Convert<T>(object initialValue)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C3B")]
	public static T Convert<T>(object initialValue, CultureInfo culture)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C3C")]
	[Address(RVA = "0xBBFFC4", Offset = "0xBBFFC4", VA = "0xBBFFC4")]
	public static object Convert(object initialValue, CultureInfo culture, Type targetType)
	{
		return null;
	}

	[Token(Token = "0x6003C3D")]
	public static bool TryConvert<T>(object initialValue, out T convertedValue)
	{
		return default;
	}

	[Token(Token = "0x6003C3E")]
	public static bool TryConvert<T>(object initialValue, CultureInfo culture, out T convertedValue)
	{
		return default;
	}

	[Token(Token = "0x6003C3F")]
	[Address(RVA = "0xBC0E68", Offset = "0xBC0E68", VA = "0xBC0E68")]
	public static bool TryConvert(object initialValue, CultureInfo culture, Type targetType, out object convertedValue)
	{
		return default;
	}

	[Token(Token = "0x6003C40")]
	public static T ConvertOrCast<T>(object initialValue)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C41")]
	public static T ConvertOrCast<T>(object initialValue, CultureInfo culture)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C42")]
	[Address(RVA = "0xBB1AE4", Offset = "0xBB1AE4", VA = "0xBB1AE4")]
	public static object ConvertOrCast(object initialValue, CultureInfo culture, Type targetType)
	{
		return null;
	}

	[Token(Token = "0x6003C43")]
	public static bool TryConvertOrCast<T>(object initialValue, out T convertedValue)
	{
		return default;
	}

	[Token(Token = "0x6003C44")]
	public static bool TryConvertOrCast<T>(object initialValue, CultureInfo culture, out T convertedValue)
	{
		return default;
	}

	[Token(Token = "0x6003C45")]
	[Address(RVA = "0xBC0F64", Offset = "0xBC0F64", VA = "0xBC0F64")]
	public static bool TryConvertOrCast(object initialValue, CultureInfo culture, Type targetType, out object convertedValue)
	{
		return default;
	}

	[Token(Token = "0x6003C46")]
	[Address(RVA = "0xBC0BE8", Offset = "0xBC0BE8", VA = "0xBC0BE8")]
	private static object EnsureTypeAssignable(object value, Type initialType, Type targetType)
	{
		return null;
	}

	[Token(Token = "0x6003C47")]
	[Address(RVA = "0xBB9BA8", Offset = "0xBB9BA8", VA = "0xBB9BA8")]
	internal static TypeConverter GetConverter(Type t)
	{
		return null;
	}

	[Token(Token = "0x6003C48")]
	[Address(RVA = "0xBC0B6C", Offset = "0xBC0B6C", VA = "0xBC0B6C")]
	public static bool IsInteger(object value)
	{
		return default;
	}
}
