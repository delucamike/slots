using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Analytics;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000770")]
public sealed class WaitForDownloadResourcesAsync : CustomRoutine
{
	[Token(Token = "0x2000771")]
	internal class CommonData
	{
		[Token(Token = "0x17000448")]
		[field: Token(Token = "0x4002749")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8494F8", Offset = "0x8494F8")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8494F8", Offset = "0x8494F8")]
		public DownloadResourcesRequest Request
		{
			[Token(Token = "0x6002A4E")]
			[Address(RVA = "0x1951980", Offset = "0x1951980", VA = "0x1951980")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849570", Offset = "0x849570")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002A4F")]
			[Address(RVA = "0x195D61C", Offset = "0x195D61C", VA = "0x195D61C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849580", Offset = "0x849580")]
			private set
			{
			}
		}

		[Token(Token = "0x17000449")]
		[field: Token(Token = "0x400274A")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849534", Offset = "0x849534")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849534", Offset = "0x849534")]
		public HashSet<string> UnCachedAssetBundles
		{
			[Token(Token = "0x6002A50")]
			[Address(RVA = "0x1952398", Offset = "0x1952398", VA = "0x1952398")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849590", Offset = "0x849590")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002A51")]
			[Address(RVA = "0x195D624", Offset = "0x195D624", VA = "0x195D624")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8495A0", Offset = "0x8495A0")]
			private set
			{
			}
		}

		[Token(Token = "0x6002A4D")]
		[Address(RVA = "0x195D334", Offset = "0x195D334", VA = "0x195D334")]
		public CommonData(DownloadResourcesRequest request, HashSet<string> unCachedAssetBundles)
		{
		}
	}

	[Token(Token = "0x2000E04")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8495B0", Offset = "0x8495B0")]
	private sealed class _003CWaitForAllResourcesPackagesLoaded_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400461D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal float _003Cduration_003E__0;

		[Token(Token = "0x400461E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal HashSet<string> _003CunCachedAssetBundles_003E__0;

		[Token(Token = "0x400461F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal CommonData _003Cargument_003E__0;

		[Token(Token = "0x4004620")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal IEnumerator[] _003CallRoutines_003E__0;

		[Token(Token = "0x4004621")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal DownloadBeginEvent _003CbeginDownloadEvent_003E__0;

		[Token(Token = "0x4004622")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal DownloadEndEvent _003CdownloadEndEvent_003E__0;

		[Token(Token = "0x4004623")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal WaitForDownloadResourcesAsync _0024this;

		[Token(Token = "0x4004624")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4004625")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4004626")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000DA3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A0D")]
			[Address(RVA = "0x195D594", Offset = "0x195D594", VA = "0x195D594", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DA4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A0E")]
			[Address(RVA = "0x195D59C", Offset = "0x195D59C", VA = "0x195D59C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A0B")]
		[Address(RVA = "0x195CA48", Offset = "0x195CA48", VA = "0x195CA48")]
		[DebuggerHidden]
		public _003CWaitForAllResourcesPackagesLoaded_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A0C")]
		[Address(RVA = "0x195CB78", Offset = "0x195CB78", VA = "0x195CB78", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A0F")]
		[Address(RVA = "0x195D5A4", Offset = "0x195D5A4", VA = "0x195D5A4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A10")]
		[Address(RVA = "0x195D5B8", Offset = "0x195D5B8", VA = "0x195D5B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002745")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static HashSet<WaitForDownloadResourcesAsync> _sActiveDownloading;

	[Token(Token = "0x4002746")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public DownloadResourcesRequest Result;

	[Token(Token = "0x4002747")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private ResourcesDefinition _definition;

	[Token(Token = "0x4002748")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private SimpleRoutine _routine;

	[Token(Token = "0x17000447")]
	protected override bool MustFinish
	{
		[Token(Token = "0x6002A4B")]
		[Address(RVA = "0x195CAEC", Offset = "0x195CAEC", VA = "0x195CAEC", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002A46")]
	[Address(RVA = "0x19594DC", Offset = "0x19594DC", VA = "0x19594DC")]
	public WaitForDownloadResourcesAsync(ResourcesDefinition definition, [Optional] DownloadResourcesRequest asyncResult)
	{
	}

	[Token(Token = "0x6002A47")]
	[Address(RVA = "0x195C934", Offset = "0x195C934", VA = "0x195C934", Slot = "11")]
	protected override void OnStarted()
	{
	}

	[Token(Token = "0x6002A48")]
	[Address(RVA = "0x195C9DC", Offset = "0x195C9DC", VA = "0x195C9DC")]
	[DebuggerHidden]
	private IEnumerator WaitForAllResourcesPackagesLoaded()
	{
		return null;
	}

	[Token(Token = "0x6002A49")]
	[Address(RVA = "0x195CA50", Offset = "0x195CA50", VA = "0x195CA50", Slot = "12")]
	protected override void OnCanceled()
	{
	}

	[Token(Token = "0x6002A4A")]
	[Address(RVA = "0x195CA64", Offset = "0x195CA64", VA = "0x195CA64", Slot = "13")]
	protected override void OnFinished()
	{
	}
}
