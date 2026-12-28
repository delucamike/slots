using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

namespace Facebook.Unity.Example;

[Token(Token = "0x200083B")]
internal class GraphRequest : MenuBase
{
	[Token(Token = "0x2000E53")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F0FC", Offset = "0x84F0FC")]
	private sealed class _003CTakeScreenshot_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004793")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Cwidth_003E__0;

		[Token(Token = "0x4004794")]
		[FieldOffset(Offset = "0x14")]
		internal int _003Cheight_003E__0;

		[Token(Token = "0x4004795")]
		[FieldOffset(Offset = "0x18")]
		internal Texture2D _003Ctex_003E__0;

		[Token(Token = "0x4004796")]
		[FieldOffset(Offset = "0x20")]
		internal byte[] _003Cscreenshot_003E__0;

		[Token(Token = "0x4004797")]
		[FieldOffset(Offset = "0x28")]
		internal WWWForm _003CwwwForm_003E__0;

		[Token(Token = "0x4004798")]
		[FieldOffset(Offset = "0x30")]
		internal GraphRequest _0024this;

		[Token(Token = "0x4004799")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400479A")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400479B")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000DF1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B5E")]
			[Address(RVA = "0xA00320", Offset = "0xA00320", VA = "0xA00320", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DF2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B5F")]
			[Address(RVA = "0xA00328", Offset = "0xA00328", VA = "0xA00328", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B5C")]
		[Address(RVA = "0xA0007C", Offset = "0xA0007C", VA = "0xA0007C")]
		[DebuggerHidden]
		public _003CTakeScreenshot_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005B5D")]
		[Address(RVA = "0xA00084", Offset = "0xA00084", VA = "0xA00084", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B60")]
		[Address(RVA = "0xA00330", Offset = "0xA00330", VA = "0xA00330", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B61")]
		[Address(RVA = "0xA00344", Offset = "0xA00344", VA = "0xA00344", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002A16")]
	[FieldOffset(Offset = "0x60")]
	private string apiQuery;

	[Token(Token = "0x4002A17")]
	[FieldOffset(Offset = "0x68")]
	private Texture2D profilePic;

	[Token(Token = "0x60030B0")]
	[Address(RVA = "0x9FF58C", Offset = "0x9FF58C", VA = "0x9FF58C")]
	public GraphRequest()
	{
	}

	[Token(Token = "0x60030B1")]
	[Address(RVA = "0x9FF600", Offset = "0x9FF600", VA = "0x9FF600", Slot = "5")]
	protected override void GetGui()
	{
	}

	[Token(Token = "0x60030B2")]
	[Address(RVA = "0x9FF9E8", Offset = "0x9FF9E8", VA = "0x9FF9E8")]
	private void ProfilePhotoCallback(IGraphResult result)
	{
	}

	[Token(Token = "0x60030B3")]
	[Address(RVA = "0x9FF97C", Offset = "0x9FF97C", VA = "0x9FF97C")]
	[DebuggerHidden]
	private IEnumerator TakeScreenshot()
	{
		return null;
	}
}
