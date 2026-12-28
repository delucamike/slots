using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x2000903")]
public static class LinqExtensions
{
	[Token(Token = "0x2000E88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856FFC", Offset = "0x856FFC")]
	private sealed class _003CValues_003Ec__Iterator0<T, U> : IEnumerable, IEnumerable<U>, IEnumerator, IDisposable, IEnumerator<U> where T : JToken
	{
		[Token(Token = "0x4004807")]
		[FieldOffset(Offset = "0x0")]
		internal IEnumerable<T> source;

		[Token(Token = "0x4004808")]
		[FieldOffset(Offset = "0x0")]
		internal IEnumerator<T> _0024locvar0;

		[Token(Token = "0x4004809")]
		[FieldOffset(Offset = "0x0")]
		internal JToken _003Ctoken_003E__1;

		[Token(Token = "0x400480A")]
		[FieldOffset(Offset = "0x0")]
		internal object key;

		[Token(Token = "0x400480B")]
		[FieldOffset(Offset = "0x0")]
		internal IEnumerator<JToken> _0024locvar1;

		[Token(Token = "0x400480C")]
		[FieldOffset(Offset = "0x0")]
		internal JToken _003Ct_003E__2;

		[Token(Token = "0x400480D")]
		[FieldOffset(Offset = "0x0")]
		internal JToken _003Cvalue_003E__3;

		[Token(Token = "0x400480E")]
		[FieldOffset(Offset = "0x0")]
		internal U _0024current;

		[Token(Token = "0x400480F")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x4004810")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000E04")]
		private U System_002ECollections_002EGeneric_002EIEnumerator_003CU_003E_002ECurrent
		{
			[Token(Token = "0x6005BFD")]
			[DebuggerHidden]
			get
			{
				//IL_0002: Expected VT, but got Obj
				return (U)null;
			}
		}

		[Token(Token = "0x17000E05")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005BFE")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005BFB")]
		[DebuggerHidden]
		public _003CValues_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005BFC")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005BFF")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005C00")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005C01")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005C02")]
		[DebuggerHidden]
		private IEnumerator<U> System_002ECollections_002EGeneric_002EIEnumerable_003CU_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x2000E89")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85707C", Offset = "0x85707C")]
	private sealed class _003CConvert_003Ec__Iterator1<T, U> : IEnumerable, IEnumerable<U>, IEnumerator, IDisposable, IEnumerator<U> where T : JToken
	{
		[Token(Token = "0x4004811")]
		[FieldOffset(Offset = "0x0")]
		internal IEnumerable<T> source;

		[Token(Token = "0x4004812")]
		[FieldOffset(Offset = "0x0")]
		internal IEnumerator<T> _0024locvar0;

		[Token(Token = "0x4004813")]
		[FieldOffset(Offset = "0x0")]
		internal JToken _003Ctoken_003E__1;

		[Token(Token = "0x4004814")]
		[FieldOffset(Offset = "0x0")]
		internal U _0024current;

		[Token(Token = "0x4004815")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x4004816")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000E06")]
		private U System_002ECollections_002EGeneric_002EIEnumerator_003CU_003E_002ECurrent
		{
			[Token(Token = "0x6005C05")]
			[DebuggerHidden]
			get
			{
				//IL_0002: Expected VT, but got Obj
				return (U)null;
			}
		}

		[Token(Token = "0x17000E07")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005C06")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005C03")]
		[DebuggerHidden]
		public _003CConvert_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005C04")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005C07")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005C08")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005C09")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005C0A")]
		[DebuggerHidden]
		private IEnumerator<U> System_002ECollections_002EGeneric_002EIEnumerable_003CU_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4002D53")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856E5C", Offset = "0x856E5C")]
	private static Func<JObject, IEnumerable<JProperty>> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x600394A")]
	public static IJEnumerable<JToken> Ancestors<T>(this IEnumerable<T> source) where T : JToken
	{
		return null;
	}

	[Token(Token = "0x600394B")]
	public static IJEnumerable<JToken> Descendants<T>(this IEnumerable<T> source) where T : JContainer
	{
		return null;
	}

	[Token(Token = "0x600394C")]
	[Address(RVA = "0xDF803C", Offset = "0xDF803C", VA = "0xDF803C")]
	public static IJEnumerable<JProperty> Properties(this IEnumerable<JObject> source)
	{
		return null;
	}

	[Token(Token = "0x600394D")]
	[Address(RVA = "0xDF8134", Offset = "0xDF8134", VA = "0xDF8134")]
	public static IJEnumerable<JToken> Values(this IEnumerable<JToken> source, object key)
	{
		return null;
	}

	[Token(Token = "0x600394E")]
	[Address(RVA = "0xDF81F4", Offset = "0xDF81F4", VA = "0xDF81F4")]
	public static IJEnumerable<JToken> Values(this IEnumerable<JToken> source)
	{
		return null;
	}

	[Token(Token = "0x600394F")]
	public static IEnumerable<U> Values<U>(this IEnumerable<JToken> source, object key)
	{
		return null;
	}

	[Token(Token = "0x6003950")]
	public static IEnumerable<U> Values<U>(this IEnumerable<JToken> source)
	{
		return null;
	}

	[Token(Token = "0x6003951")]
	public static U Value<U>(this IEnumerable<JToken> value)
	{
		//IL_0002: Expected VT, but got Obj
		return (U)null;
	}

	[Token(Token = "0x6003952")]
	public static U Value<T, U>(this IEnumerable<T> value) where T : JToken
	{
		//IL_0002: Expected VT, but got Obj
		return (U)null;
	}

	[Token(Token = "0x6003953")]
	[DebuggerHidden]
	internal static IEnumerable<U> Values<T, U>(this IEnumerable<T> source, object key) where T : JToken
	{
		return null;
	}

	[Token(Token = "0x6003954")]
	public static IJEnumerable<JToken> Children<T>(this IEnumerable<T> source) where T : JToken
	{
		return null;
	}

	[Token(Token = "0x6003955")]
	public static IEnumerable<U> Children<T, U>(this IEnumerable<T> source) where T : JToken
	{
		return null;
	}

	[Token(Token = "0x6003956")]
	[DebuggerHidden]
	internal static IEnumerable<U> Convert<T, U>(this IEnumerable<T> source) where T : JToken
	{
		return null;
	}

	[Token(Token = "0x6003957")]
	internal static U Convert<T, U>(this T token) where T : JToken
	{
		//IL_0002: Expected VT, but got Obj
		return (U)null;
	}

	[Token(Token = "0x6003958")]
	[Address(RVA = "0xDF81A0", Offset = "0xDF81A0", VA = "0xDF81A0")]
	public static IJEnumerable<JToken> AsJEnumerable(this IEnumerable<JToken> source)
	{
		return null;
	}

	[Token(Token = "0x6003959")]
	public static IJEnumerable<T> AsJEnumerable<T>(this IEnumerable<T> source) where T : JToken
	{
		return null;
	}

	[Token(Token = "0x600395A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856FBC", Offset = "0x856FBC")]
	private static IEnumerable<JToken> _003CAncestors_00601_003Em__0<T>(T j) where T : JToken
	{
		return null;
	}

	[Token(Token = "0x600395B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856FCC", Offset = "0x856FCC")]
	private static IEnumerable<JToken> _003CDescendants_00601_003Em__1<T>(T j) where T : JContainer
	{
		return null;
	}

	[Token(Token = "0x600395C")]
	[Address(RVA = "0xDF81FC", Offset = "0xDF81FC", VA = "0xDF81FC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856FDC", Offset = "0x856FDC")]
	private static IEnumerable<JProperty> _003CProperties_003Em__2(JObject d)
	{
		return null;
	}

	[Token(Token = "0x600395D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856FEC", Offset = "0x856FEC")]
	private static IEnumerable<JToken> _003CChildren_00602_003Em__3<T, U>(T c) where T : JToken
	{
		return null;
	}
}
