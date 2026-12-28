using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Video;

[Token(Token = "0x200055E")]
public class VideoPlayerManager
{
	[Token(Token = "0x2000DB9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x843808", Offset = "0x843808")]
	private sealed class _003CStartVideoWhenPrepared_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000DBA")]
		private sealed class _003CStartVideoWhenPrepared_003Ec__AnonStorey1
		{
			[Token(Token = "0x40044CA")]
			[FieldOffset(Offset = "0x10")]
			internal VideoPlayer videoPlayer;

			[Token(Token = "0x60058DB")]
			[Address(RVA = "0x9D4C28", Offset = "0x9D4C28", VA = "0x9D4C28")]
			public _003CStartVideoWhenPrepared_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x60058DC")]
			[Address(RVA = "0x9D4CB8", Offset = "0x9D4CB8", VA = "0x9D4CB8")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x40044C3")]
		[FieldOffset(Offset = "0x10")]
		internal VideoPlayer videoPlayer;

		[Token(Token = "0x40044C4")]
		[FieldOffset(Offset = "0x18")]
		internal GameObject videoPlayerContainer;

		[Token(Token = "0x40044C5")]
		[FieldOffset(Offset = "0x20")]
		internal Camera _003CvideoCamera_003E__0;

		[Token(Token = "0x40044C6")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40044C7")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40044C8")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x40044C9")]
		[FieldOffset(Offset = "0x38")]
		private _003CStartVideoWhenPrepared_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x17000D59")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058D7")]
			[Address(RVA = "0x9D4C30", Offset = "0x9D4C30", VA = "0x9D4C30", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D5A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058D8")]
			[Address(RVA = "0x9D4C38", Offset = "0x9D4C38", VA = "0x9D4C38", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058D5")]
		[Address(RVA = "0x9D4964", Offset = "0x9D4964", VA = "0x9D4964")]
		[DebuggerHidden]
		public _003CStartVideoWhenPrepared_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058D6")]
		[Address(RVA = "0x9D49FC", Offset = "0x9D49FC", VA = "0x9D49FC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058D9")]
		[Address(RVA = "0x9D4C40", Offset = "0x9D4C40", VA = "0x9D4C40", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058DA")]
		[Address(RVA = "0x9D4C54", Offset = "0x9D4C54", VA = "0x9D4C54", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001F5B")]
	[FieldOffset(Offset = "0x0")]
	private static VideoPlayerManager _instance;

	[Token(Token = "0x170002E8")]
	public static VideoPlayerManager Instance
	{
		[Token(Token = "0x6002051")]
		[Address(RVA = "0x9D4858", Offset = "0x9D4858", VA = "0x9D4858")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002050")]
	[Address(RVA = "0x9D4850", Offset = "0x9D4850", VA = "0x9D4850")]
	public VideoPlayerManager()
	{
	}

	[Token(Token = "0x6002052")]
	[Address(RVA = "0x9D48D8", Offset = "0x9D48D8", VA = "0x9D48D8")]
	[DebuggerHidden]
	private static IEnumerator StartVideoWhenPrepared(VideoPlayer videoPlayer, GameObject videoPlayerContainer)
	{
		return null;
	}

	[Token(Token = "0x6002053")]
	[Address(RVA = "0x9D496C", Offset = "0x9D496C", VA = "0x9D496C")]
	public void StartVideoSimpleRoutine(VideoPlayer videoPlayer, GameObject videoPlayerContainer)
	{
	}
}
