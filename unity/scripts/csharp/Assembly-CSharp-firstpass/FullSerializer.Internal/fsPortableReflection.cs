using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200003E")]
public static class fsPortableReflection
{
	[Token(Token = "0x200003F")]
	private struct AttributeQuery
	{
		[Token(Token = "0x400006C")]
		[FieldOffset(Offset = "0x0")]
		public MemberInfo MemberInfo;

		[Token(Token = "0x400006D")]
		[FieldOffset(Offset = "0x8")]
		public Type AttributeType;
	}

	[Token(Token = "0x2000040")]
	private class AttributeQueryComparator : IEqualityComparer<AttributeQuery>
	{
		[Token(Token = "0x600017E")]
		[Address(RVA = "0xD38EE4", Offset = "0xD38EE4", VA = "0xD38EE4")]
		public AttributeQueryComparator()
		{
		}

		[Token(Token = "0x600017F")]
		[Address(RVA = "0xD392A8", Offset = "0xD392A8", VA = "0xD392A8", Slot = "4")]
		public bool Equals(AttributeQuery x, AttributeQuery y)
		{
			return default;
		}

		[Token(Token = "0x6000180")]
		[Address(RVA = "0xD392C0", Offset = "0xD392C0", VA = "0xD392C0", Slot = "5")]
		public int GetHashCode(AttributeQuery obj)
		{
			return default;
		}
	}

	[Token(Token = "0x200008F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81774C", Offset = "0x81774C")]
	private sealed class _003CGetFlattenedMethods_003Ec__Iterator0 : IEnumerable, IEnumerable<MethodInfo>, IEnumerator, IDisposable, IEnumerator<MethodInfo>
	{
		[Token(Token = "0x400020A")]
		[FieldOffset(Offset = "0x10")]
		internal Type type;

		[Token(Token = "0x400020B")]
		[FieldOffset(Offset = "0x18")]
		internal MethodInfo[] _003Cmethods_003E__1;

		[Token(Token = "0x400020C")]
		[FieldOffset(Offset = "0x20")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x400020D")]
		[FieldOffset(Offset = "0x28")]
		internal string methodName;

		[Token(Token = "0x400020E")]
		[FieldOffset(Offset = "0x30")]
		internal MethodInfo _0024current;

		[Token(Token = "0x400020F")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4000210")]
		[FieldOffset(Offset = "0x40")]
		internal Type _003C_0024_003Etype;

		[Token(Token = "0x4000211")]
		[FieldOffset(Offset = "0x48")]
		internal int _0024PC;

		[Token(Token = "0x17000086")]
		private MethodInfo System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EReflection_002EMethodInfo_003E_002ECurrent
		{
			[Token(Token = "0x6000378")]
			[Address(RVA = "0xD3911C", Offset = "0xD3911C", VA = "0xD3911C", Slot = "10")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000087")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000379")]
			[Address(RVA = "0xD39124", Offset = "0xD39124", VA = "0xD39124", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000376")]
		[Address(RVA = "0xD38B78", Offset = "0xD38B78", VA = "0xD38B78")]
		[DebuggerHidden]
		public _003CGetFlattenedMethods_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6000377")]
		[Address(RVA = "0xD38EEC", Offset = "0xD38EEC", VA = "0xD38EEC", Slot = "7")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600037A")]
		[Address(RVA = "0xD3912C", Offset = "0xD3912C", VA = "0xD3912C", Slot = "9")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600037B")]
		[Address(RVA = "0xD39140", Offset = "0xD39140", VA = "0xD39140", Slot = "8")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600037C")]
		[Address(RVA = "0xD391A4", Offset = "0xD391A4", VA = "0xD391A4", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x600037D")]
		[Address(RVA = "0xD391A8", Offset = "0xD391A8", VA = "0xD391A8", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator<MethodInfo> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EReflection_002EMethodInfo_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4000069")]
	[FieldOffset(Offset = "0x0")]
	public static Type[] EmptyTypes;

	[Token(Token = "0x400006A")]
	[FieldOffset(Offset = "0x8")]
	private static IDictionary<AttributeQuery, Attribute> _cachedAttributeQueries;

	[Token(Token = "0x400006B")]
	[FieldOffset(Offset = "0x10")]
	private static BindingFlags DeclaredFlags;

	[Token(Token = "0x6000165")]
	public static bool HasAttribute<TAttribute>(MemberInfo element)
	{
		return default;
	}

	[Token(Token = "0x6000166")]
	public static bool HasAttribute<TAttribute>(MemberInfo element, bool shouldCache)
	{
		return default;
	}

	[Token(Token = "0x6000167")]
	[Address(RVA = "0xD2809C", Offset = "0xD2809C", VA = "0xD2809C")]
	public static bool HasAttribute(MemberInfo element, Type attributeType)
	{
		return default;
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0xD276E4", Offset = "0xD276E4", VA = "0xD276E4")]
	public static bool HasAttribute(MemberInfo element, Type attributeType, bool shouldCache)
	{
		return default;
	}

	[Token(Token = "0x6000169")]
	[Address(RVA = "0xD38558", Offset = "0xD38558", VA = "0xD38558")]
	public static Attribute GetAttribute(MemberInfo element, Type attributeType, bool shouldCache)
	{
		return null;
	}

	[Token(Token = "0x600016A")]
	public static TAttribute GetAttribute<TAttribute>(MemberInfo element, bool shouldCache) where TAttribute : Attribute
	{
		return null;
	}

	[Token(Token = "0x600016B")]
	public static TAttribute GetAttribute<TAttribute>(MemberInfo element) where TAttribute : Attribute
	{
		return null;
	}

	[Token(Token = "0x600016C")]
	[Address(RVA = "0xD380F0", Offset = "0xD380F0", VA = "0xD380F0")]
	public static PropertyInfo GetDeclaredProperty(this Type type, string propertyName)
	{
		return null;
	}

	[Token(Token = "0x600016D")]
	[Address(RVA = "0xD3789C", Offset = "0xD3789C", VA = "0xD3789C")]
	public static MethodInfo GetDeclaredMethod(this Type type, string methodName)
	{
		return null;
	}

	[Token(Token = "0x600016E")]
	[Address(RVA = "0xD27948", Offset = "0xD27948", VA = "0xD27948")]
	public static ConstructorInfo GetDeclaredConstructor(this Type type, Type[] parameters)
	{
		return null;
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0xD38854", Offset = "0xD38854", VA = "0xD38854")]
	public static ConstructorInfo[] GetDeclaredConstructors(this Type type)
	{
		return null;
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0xD388DC", Offset = "0xD388DC", VA = "0xD388DC")]
	public static MemberInfo[] GetFlattenedMember(this Type type, string memberName)
	{
		return null;
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0xD34B68", Offset = "0xD34B68", VA = "0xD34B68")]
	public static MethodInfo GetFlattenedMethod(this Type type, string methodName)
	{
		return null;
	}

	[Token(Token = "0x6000172")]
	[Address(RVA = "0xD38AC8", Offset = "0xD38AC8", VA = "0xD38AC8")]
	[DebuggerHidden]
	public static IEnumerable<MethodInfo> GetFlattenedMethods(this Type type, string methodName)
	{
		return null;
	}

	[Token(Token = "0x6000173")]
	[Address(RVA = "0xD3770C", Offset = "0xD3770C", VA = "0xD3770C")]
	public static PropertyInfo GetFlattenedProperty(this Type type, string propertyName)
	{
		return null;
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0xD38B80", Offset = "0xD38B80", VA = "0xD38B80")]
	public static MemberInfo GetDeclaredMember(this Type type, string memberName)
	{
		return null;
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0xD219A4", Offset = "0xD219A4", VA = "0xD219A4")]
	public static MethodInfo[] GetDeclaredMethods(this Type type)
	{
		return null;
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0xD387CC", Offset = "0xD387CC", VA = "0xD387CC")]
	public static PropertyInfo[] GetDeclaredProperties(this Type type)
	{
		return null;
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0xD2191C", Offset = "0xD2191C", VA = "0xD2191C")]
	public static FieldInfo[] GetDeclaredFields(this Type type)
	{
		return null;
	}

	[Token(Token = "0x6000178")]
	[Address(RVA = "0xD26CC4", Offset = "0xD26CC4", VA = "0xD26CC4")]
	public static MemberInfo[] GetDeclaredMembers(this Type type)
	{
		return null;
	}

	[Token(Token = "0x6000179")]
	[Address(RVA = "0xD38CC4", Offset = "0xD38CC4", VA = "0xD38CC4")]
	public static MemberInfo AsMemberInfo(Type type)
	{
		return null;
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0xD38CCC", Offset = "0xD38CCC", VA = "0xD38CCC")]
	public static bool IsType(MemberInfo member)
	{
		return default;
	}

	[Token(Token = "0x600017B")]
	[Address(RVA = "0xD38D4C", Offset = "0xD38D4C", VA = "0xD38D4C")]
	public static Type AsType(MemberInfo member)
	{
		return null;
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0xD2017C", Offset = "0xD2017C", VA = "0xD2017C")]
	public static Type Resolve(this Type type)
	{
		return null;
	}
}
