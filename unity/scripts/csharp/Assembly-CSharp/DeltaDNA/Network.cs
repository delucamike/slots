using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace DeltaDNA;

[Token(Token = "0x2000813")]
internal static class Network
{
	[Token(Token = "0x2000E4D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E124", Offset = "0x84E124")]
	private sealed class _003CSendRequest_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004780")]
		[FieldOffset(Offset = "0x10")]
		internal UnityWebRequest _003Cwww_003E__0;

		[Token(Token = "0x4004781")]
		[FieldOffset(Offset = "0x18")]
		internal HttpRequest request;

		[Token(Token = "0x4004782")]
		[FieldOffset(Offset = "0x20")]
		internal Action<int, string, string> completionHandler;

		[Token(Token = "0x4004783")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004784")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004785")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000DED")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B48")]
			[Address(RVA = "0xC95CE0", Offset = "0xC95CE0", VA = "0xC95CE0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DEE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B49")]
			[Address(RVA = "0xC95CE8", Offset = "0xC95CE8", VA = "0xC95CE8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B46")]
		[Address(RVA = "0xC95500", Offset = "0xC95500", VA = "0xC95500")]
		[DebuggerHidden]
		public _003CSendRequest_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005B47")]
		[Address(RVA = "0xC958B8", Offset = "0xC958B8", VA = "0xC958B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B4A")]
		[Address(RVA = "0xC95CF0", Offset = "0xC95CF0", VA = "0xC95CF0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B4B")]
		[Address(RVA = "0xC95D04", Offset = "0xC95D04", VA = "0xC95D04", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002959")]
	private const string HeaderKey = "STATUS";

	[Token(Token = "0x400295A")]
	private const string StatusRegex = "^.*\\s(\\d{3})\\s.*$";

	[Token(Token = "0x400295B")]
	private const string ErrorRegex = "^(\\d{3})\\s.*$";

	[Token(Token = "0x6002F70")]
	[Address(RVA = "0xC7E6A0", Offset = "0xC7E6A0", VA = "0xC7E6A0")]
	[DebuggerHidden]
	internal static IEnumerator SendRequest(HttpRequest request, Action<int, string, string> completionHandler)
	{
		return null;
	}

	[Token(Token = "0x6002F71")]
	[Address(RVA = "0xC95508", Offset = "0xC95508", VA = "0xC95508")]
	private static int ReadStatusCode(WWW www)
	{
		return default;
	}
}
