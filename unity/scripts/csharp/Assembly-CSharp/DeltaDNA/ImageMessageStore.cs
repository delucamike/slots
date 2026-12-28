using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace DeltaDNA;

[Token(Token = "0x200080E")]
internal class ImageMessageStore
{
	[Token(Token = "0x2000E47")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DE84", Offset = "0x84DE84")]
	private sealed class _003CGet_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000E4A")]
		private sealed class _003CGet_003Ec__AnonStorey5
		{
			[Token(Token = "0x4004777")]
			[FieldOffset(Offset = "0x10")]
			internal string url;

			[Token(Token = "0x4004778")]
			[FieldOffset(Offset = "0x18")]
			internal Action<Texture2D> onSuccess;

			[Token(Token = "0x4004779")]
			[FieldOffset(Offset = "0x20")]
			internal _003CGet_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005B40")]
			[Address(RVA = "0xC90978", Offset = "0xC90978", VA = "0xC90978")]
			public _003CGet_003Ec__AnonStorey5()
			{
			}

			[Token(Token = "0x6005B41")]
			[Address(RVA = "0xC90A08", Offset = "0xC90A08", VA = "0xC90A08")]
			internal void _003C_003Em__0(Texture2D t)
			{
			}
		}

		[Token(Token = "0x400475D")]
		[FieldOffset(Offset = "0x10")]
		internal string url;

		[Token(Token = "0x400475E")]
		[FieldOffset(Offset = "0x18")]
		internal Texture2D _003Ctexture_003E__0;

		[Token(Token = "0x400475F")]
		[FieldOffset(Offset = "0x20")]
		internal Action<Texture2D> onSuccess;

		[Token(Token = "0x4004760")]
		[FieldOffset(Offset = "0x28")]
		internal Action<string> onError;

		[Token(Token = "0x4004761")]
		[FieldOffset(Offset = "0x30")]
		internal ImageMessageStore _0024this;

		[Token(Token = "0x4004762")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4004763")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4004764")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x4004765")]
		[FieldOffset(Offset = "0x48")]
		private _003CGet_003Ec__AnonStorey5 _0024locvar0;

		[Token(Token = "0x17000DE7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B2F")]
			[Address(RVA = "0xC90980", Offset = "0xC90980", VA = "0xC90980", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DE8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B30")]
			[Address(RVA = "0xC90988", Offset = "0xC90988", VA = "0xC90988", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B2D")]
		[Address(RVA = "0xC901B0", Offset = "0xC901B0", VA = "0xC901B0")]
		[DebuggerHidden]
		public _003CGet_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005B2E")]
		[Address(RVA = "0xC90768", Offset = "0xC90768", VA = "0xC90768", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B31")]
		[Address(RVA = "0xC90990", Offset = "0xC90990", VA = "0xC90990", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B32")]
		[Address(RVA = "0xC909A4", Offset = "0xC909A4", VA = "0xC909A4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DEE4", Offset = "0x84DEE4")]
	private sealed class _003CPrefetch_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000E4B")]
		private sealed class _003CPrefetch_003Ec__AnonStorey7
		{
			[Token(Token = "0x400477A")]
			[FieldOffset(Offset = "0x10")]
			internal int downloaded;

			[Token(Token = "0x400477B")]
			[FieldOffset(Offset = "0x18")]
			internal string error;

			[Token(Token = "0x400477C")]
			[FieldOffset(Offset = "0x20")]
			internal _003CPrefetch_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6005B42")]
			[Address(RVA = "0xC90F4C", Offset = "0xC90F4C", VA = "0xC90F4C")]
			public _003CPrefetch_003Ec__AnonStorey7()
			{
			}
		}

		[Token(Token = "0x4004766")]
		[FieldOffset(Offset = "0x10")]
		internal string[] urls;

		[Token(Token = "0x4004767")]
		[FieldOffset(Offset = "0x18")]
		internal Action onSuccess;

		[Token(Token = "0x4004768")]
		[FieldOffset(Offset = "0x20")]
		internal string[] _0024locvar0;

		[Token(Token = "0x4004769")]
		[FieldOffset(Offset = "0x28")]
		internal int _0024locvar1;

		[Token(Token = "0x400476A")]
		[FieldOffset(Offset = "0x30")]
		internal Action<string> onError;

		[Token(Token = "0x400476B")]
		[FieldOffset(Offset = "0x38")]
		internal ImageMessageStore _0024this;

		[Token(Token = "0x400476C")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x400476D")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400476E")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x400476F")]
		[FieldOffset(Offset = "0x50")]
		private _003CPrefetch_003Ec__AnonStorey7 _0024locvar2;

		[Token(Token = "0x17000DE9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B35")]
			[Address(RVA = "0xC90F5C", Offset = "0xC90F5C", VA = "0xC90F5C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DEA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B36")]
			[Address(RVA = "0xC90F64", Offset = "0xC90F64", VA = "0xC90F64", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B33")]
		[Address(RVA = "0xC901B8", Offset = "0xC901B8", VA = "0xC901B8")]
		[DebuggerHidden]
		public _003CPrefetch_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005B34")]
		[Address(RVA = "0xC90B40", Offset = "0xC90B40", VA = "0xC90B40", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B37")]
		[Address(RVA = "0xC90F6C", Offset = "0xC90F6C", VA = "0xC90F6C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B38")]
		[Address(RVA = "0xC90F80", Offset = "0xC90F80", VA = "0xC90F80", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E49")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DF44", Offset = "0x84DF44")]
	private sealed class _003CFetch_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004770")]
		[FieldOffset(Offset = "0x10")]
		internal string url;

		[Token(Token = "0x4004771")]
		[FieldOffset(Offset = "0x18")]
		internal UnityWebRequest _003Cwww_003E__1;

		[Token(Token = "0x4004772")]
		[FieldOffset(Offset = "0x20")]
		internal Action<string> onError;

		[Token(Token = "0x4004773")]
		[FieldOffset(Offset = "0x28")]
		internal Action<Texture2D> onSuccess;

		[Token(Token = "0x4004774")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004775")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004776")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000DEB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B3B")]
			[Address(RVA = "0xC9068C", Offset = "0xC9068C", VA = "0xC9068C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DEC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B3C")]
			[Address(RVA = "0xC90694", Offset = "0xC90694", VA = "0xC90694", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B39")]
		[Address(RVA = "0xC90260", Offset = "0xC90260", VA = "0xC90260")]
		[DebuggerHidden]
		public _003CFetch_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005B3A")]
		[Address(RVA = "0xC90380", Offset = "0xC90380", VA = "0xC90380", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B3D")]
		[Address(RVA = "0xC9069C", Offset = "0xC9069C", VA = "0xC9069C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B3E")]
		[Address(RVA = "0xC906C0", Offset = "0xC906C0", VA = "0xC906C0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005B3F")]
		[Address(RVA = "0xC905D4", Offset = "0xC905D4", VA = "0xC905D4")]
		private void _003C_003E__Finally0()
		{
		}
	}

	[Token(Token = "0x4002947")]
	[FieldOffset(Offset = "0x10")]
	private readonly string cache;

	[Token(Token = "0x4002948")]
	[FieldOffset(Offset = "0x18")]
	private readonly MonoBehaviour parent;

	[Token(Token = "0x4002949")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DE04", Offset = "0x84DE04")]
	private static Func<string, Texture2D> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6002F52")]
	[Address(RVA = "0xC78B30", Offset = "0xC78B30", VA = "0xC78B30")]
	internal ImageMessageStore(MonoBehaviour parent)
	{
	}

	[Token(Token = "0x6002F53")]
	[Address(RVA = "0xC8FF28", Offset = "0xC8FF28", VA = "0xC8FF28", Slot = "4")]
	internal virtual bool Has(string url)
	{
		return default;
	}

	[Token(Token = "0x6002F54")]
	[Address(RVA = "0xC90030", Offset = "0xC90030", VA = "0xC90030")]
	internal Texture2D Get(string url)
	{
		return null;
	}

	[Token(Token = "0x6002F55")]
	[Address(RVA = "0xC8F908", Offset = "0xC8F908", VA = "0xC8F908")]
	[DebuggerHidden]
	internal IEnumerator Get(string url, Action<Texture2D> onSuccess, Action<string> onError)
	{
		return null;
	}

	[Token(Token = "0x6002F56")]
	[Address(RVA = "0xC7C338", Offset = "0xC7C338", VA = "0xC7C338")]
	[DebuggerHidden]
	internal IEnumerator Prefetch(Action onSuccess, Action<string> onError, params string[] urls)
	{
		return null;
	}

	[Token(Token = "0x6002F57")]
	[Address(RVA = "0xC7C558", Offset = "0xC7C558", VA = "0xC7C558")]
	internal void Clear()
	{
	}

	[Token(Token = "0x6002F58")]
	[Address(RVA = "0xC901C0", Offset = "0xC901C0", VA = "0xC901C0")]
	[DebuggerHidden]
	private IEnumerator Fetch(string url, Action<Texture2D> onSuccess, Action<string> onError)
	{
		return null;
	}

	[Token(Token = "0x6002F59")]
	[Address(RVA = "0xC90268", Offset = "0xC90268", VA = "0xC90268")]
	private static string GetName(string url)
	{
		return null;
	}

	[Token(Token = "0x6002F5A")]
	[Address(RVA = "0xC902F0", Offset = "0xC902F0", VA = "0xC902F0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DE54", Offset = "0x84DE54")]
	private static Texture2D _003CGet_003Em__0(string e)
	{
		return null;
	}
}
