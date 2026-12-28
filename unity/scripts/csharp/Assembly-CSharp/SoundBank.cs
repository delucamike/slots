using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200004C")]
public class SoundBank : ScriptableObject
{
	[Token(Token = "0x2000A44")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8194AC", Offset = "0x8194AC")]
	private sealed class _003CDownLoad_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40033A1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal DownloadResourcesRequest _003Crequest_003E__0;

		[Token(Token = "0x40033A2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal SoundBank _0024this;

		[Token(Token = "0x40033A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40033A4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40033A5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170008E1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600487E")]
			[Address(RVA = "0xA8531C", Offset = "0xA8531C", VA = "0xA8531C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008E2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600487F")]
			[Address(RVA = "0xA85324", Offset = "0xA85324", VA = "0xA85324", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600487C")]
		[Address(RVA = "0xA84D54", Offset = "0xA84D54", VA = "0xA84D54")]
		[DebuggerHidden]
		public _003CDownLoad_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600487D")]
		[Address(RVA = "0xA85280", Offset = "0xA85280", VA = "0xA85280", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004880")]
		[Address(RVA = "0xA8532C", Offset = "0xA8532C", VA = "0xA8532C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004881")]
		[Address(RVA = "0xA85340", Offset = "0xA85340", VA = "0xA85340", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000A45")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81950C", Offset = "0x81950C")]
	private sealed class _003CLoad_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40033A6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x40033A7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal SoundBank _0024this;

		[Token(Token = "0x40033A8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40033A9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40033AA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170008E3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004884")]
			[Address(RVA = "0xA855FC", Offset = "0xA855FC", VA = "0xA855FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008E4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004885")]
			[Address(RVA = "0xA85604", Offset = "0xA85604", VA = "0xA85604", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004882")]
		[Address(RVA = "0xA85198", Offset = "0xA85198", VA = "0xA85198")]
		[DebuggerHidden]
		public _003CLoad_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004883")]
		[Address(RVA = "0xA853A4", Offset = "0xA853A4", VA = "0xA853A4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004886")]
		[Address(RVA = "0xA8560C", Offset = "0xA8560C", VA = "0xA8560C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004887")]
		[Address(RVA = "0xA85620", Offset = "0xA85620", VA = "0xA85620", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000141")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public string Name;

	[Token(Token = "0x4000142")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x819360", Offset = "0x819360")]
	public SoftReference Android;

	[Token(Token = "0x4000143")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x8193C4", Offset = "0x8193C4")]
	public SoftReference iOS;

	[Token(Token = "0x4000144")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x819428", Offset = "0x819428")]
	public SoftReference Windows;

	[Token(Token = "0x4000145")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public bool IsInitBank;

	[Token(Token = "0x4000146")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private TextAsset _importedSoundBank;

	[Token(Token = "0x4000147")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private GCHandle _pinnedArray;

	[Token(Token = "0x4000148")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private IntPtr _memoryBankPtr;

	[Token(Token = "0x4000149")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private int _soundBankDataLength;

	[Token(Token = "0x400014A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
	private uint _bankID;

	[Token(Token = "0x400014B")]
	private const long AK_BANK_PLATFORM_DATA_ALIGNMENT = 16L;

	[Token(Token = "0x400014C")]
	private const long AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK = 15L;

	[Token(Token = "0x17000020")]
	public SoftReference CurrentPlatformSoundBank
	{
		[Token(Token = "0x6000157")]
		[Address(RVA = "0xA84CE0", Offset = "0xA84CE0", VA = "0xA84CE0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000156")]
	[Address(RVA = "0xA84C94", Offset = "0xA84C94", VA = "0xA84C94")]
	public SoundBank()
	{
	}

	[Token(Token = "0x6000158")]
	[Address(RVA = "0xA84CE8", Offset = "0xA84CE8", VA = "0xA84CE8")]
	[DebuggerHidden]
	public IEnumerator DownLoad()
	{
		return null;
	}

	[Token(Token = "0x6000159")]
	[Address(RVA = "0xA84D5C", Offset = "0xA84D5C", VA = "0xA84D5C")]
	private bool PrepareMemory()
	{
		return default;
	}

	[Token(Token = "0x600015A")]
	[Address(RVA = "0xA8512C", Offset = "0xA8512C", VA = "0xA8512C")]
	[DebuggerHidden]
	public IEnumerator Load()
	{
		return null;
	}

	[Token(Token = "0x600015B")]
	[Address(RVA = "0xA851A0", Offset = "0xA851A0", VA = "0xA851A0")]
	public void Unload()
	{
	}

	[Token(Token = "0x600015C")]
	[Address(RVA = "0xA84FC0", Offset = "0xA84FC0", VA = "0xA84FC0")]
	private void ReleaseSoundBankAsset()
	{
	}

	[Token(Token = "0x600015D")]
	[Address(RVA = "0xA8527C", Offset = "0xA8527C", VA = "0xA8527C")]
	private void DisplayLoadResult(AKRESULT result)
	{
	}

	[Token(Token = "0x600015E")]
	[Address(RVA = "0xA85278", Offset = "0xA85278", VA = "0xA85278")]
	private void DisplayUnloadResult(AKRESULT result)
	{
	}
}
