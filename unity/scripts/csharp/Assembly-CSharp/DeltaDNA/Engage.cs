using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x200080B")]
internal class Engage
{
	[Token(Token = "0x2000E43")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DD24", Offset = "0x84DD24")]
	private sealed class _003CRequest_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000E44")]
		private sealed class _003CRequest_003Ec__AnonStorey1
		{
			[Token(Token = "0x4004758")]
			[FieldOffset(Offset = "0x10")]
			internal EngageCache cache;

			[Token(Token = "0x4004759")]
			[FieldOffset(Offset = "0x18")]
			internal EngageRequest request;

			[Token(Token = "0x400475A")]
			[FieldOffset(Offset = "0x20")]
			internal EngageResponse response;

			[Token(Token = "0x6005B27")]
			[Address(RVA = "0xC80AE4", Offset = "0xC80AE4", VA = "0xC80AE4")]
			public _003CRequest_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6005B28")]
			[Address(RVA = "0xC80FFC", Offset = "0xC80FFC", VA = "0xC80FFC")]
			internal void _003C_003Em__0(int statusCode, string data, string error)
			{
			}
		}

		[Token(Token = "0x400474C")]
		[FieldOffset(Offset = "0x10")]
		internal EngageRequest request;

		[Token(Token = "0x400474D")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CrequestJSON_003E__0;

		[Token(Token = "0x400474E")]
		[FieldOffset(Offset = "0x20")]
		internal string _003Curl_003E__0;

		[Token(Token = "0x400474F")]
		[FieldOffset(Offset = "0x28")]
		internal HttpRequest _003ChttpRequest_003E__0;

		[Token(Token = "0x4004750")]
		[FieldOffset(Offset = "0x30")]
		internal Action<int, string, string> _003ChttpHandler_003E__0;

		[Token(Token = "0x4004751")]
		[FieldOffset(Offset = "0x38")]
		internal EngageCache cache;

		[Token(Token = "0x4004752")]
		[FieldOffset(Offset = "0x40")]
		internal EngageResponse response;

		[Token(Token = "0x4004753")]
		[FieldOffset(Offset = "0x48")]
		internal MonoBehaviour caller;

		[Token(Token = "0x4004754")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4004755")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4004756")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x4004757")]
		[FieldOffset(Offset = "0x60")]
		private _003CRequest_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x17000DE5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B23")]
			[Address(RVA = "0xC80F74", Offset = "0xC80F74", VA = "0xC80F74", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DE6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B24")]
			[Address(RVA = "0xC80F7C", Offset = "0xC80F7C", VA = "0xC80F7C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B21")]
		[Address(RVA = "0xC80854", Offset = "0xC80854", VA = "0xC80854")]
		[DebuggerHidden]
		public _003CRequest_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005B22")]
		[Address(RVA = "0xC8085C", Offset = "0xC8085C", VA = "0xC8085C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B25")]
		[Address(RVA = "0xC80F84", Offset = "0xC80F84", VA = "0xC80F84", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B26")]
		[Address(RVA = "0xC80F98", Offset = "0xC80F98", VA = "0xC80F98", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x6002F34")]
	[Address(RVA = "0xC8084C", Offset = "0xC8084C", VA = "0xC8084C")]
	public Engage()
	{
	}

	[Token(Token = "0x6002F35")]
	[Address(RVA = "0xC7AAD4", Offset = "0xC7AAD4", VA = "0xC7AAD4")]
	[DebuggerHidden]
	internal static IEnumerator Request(MonoBehaviour caller, EngageCache cache, EngageRequest request, EngageResponse response)
	{
		return null;
	}
}
