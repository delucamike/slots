using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A0E")]
public class AkMemBankLoader : MonoBehaviour
{
	[Token(Token = "0x2000EA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85B01C", Offset = "0x85B01C")]
	private sealed class _003CLoadFile_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004846")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal uint _003CuInMemoryBankSize_003E__0;

		[Token(Token = "0x4004847")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		internal AKRESULT _003Cresult_003E__0;

		[Token(Token = "0x4004848")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal AkMemBankLoader _0024this;

		[Token(Token = "0x4004849")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400484A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400484B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000E0A")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005C50")]
			[Address(RVA = "0x1993F44", Offset = "0x1993F44", VA = "0x1993F44", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000E0B")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005C51")]
			[Address(RVA = "0x1993F4C", Offset = "0x1993F4C", VA = "0x1993F4C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005C4E")]
		[Address(RVA = "0x1993C3C", Offset = "0x1993C3C", VA = "0x1993C3C")]
		[DebuggerHidden]
		public _003CLoadFile_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005C4F")]
		[Address(RVA = "0x1993D00", Offset = "0x1993D00", VA = "0x1993D00", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005C52")]
		[Address(RVA = "0x1993F54", Offset = "0x1993F54", VA = "0x1993F54", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005C53")]
		[Address(RVA = "0x1993F68", Offset = "0x1993F68", VA = "0x1993F68", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40032EF")]
	private const int WaitMs = 50;

	[Token(Token = "0x40032F0")]
	private const long AK_BANK_PLATFORM_DATA_ALIGNMENT = 16L;

	[Token(Token = "0x40032F1")]
	private const long AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK = 15L;

	[Token(Token = "0x40032F2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public string bankName;

	[Token(Token = "0x40032F3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public bool isLocalizedBank;

	[Token(Token = "0x40032F4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private string m_bankPath;

	[Token(Token = "0x40032F5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public uint ms_bankID;

	[Token(Token = "0x40032F6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private IntPtr ms_pInMemoryBankPtr;

	[Token(Token = "0x40032F7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private GCHandle ms_pinnedArray;

	[Token(Token = "0x40032F8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private WWW ms_www;

	[Token(Token = "0x6004799")]
	[Address(RVA = "0x1993708", Offset = "0x1993708", VA = "0x1993708")]
	public AkMemBankLoader()
	{
	}

	[Token(Token = "0x600479A")]
	[Address(RVA = "0x1993784", Offset = "0x1993784", VA = "0x1993784")]
	private void Start()
	{
	}

	[Token(Token = "0x600479B")]
	[Address(RVA = "0x199389C", Offset = "0x199389C", VA = "0x199389C")]
	public void LoadNonLocalizedBank(string in_bankFilename)
	{
	}

	[Token(Token = "0x600479C")]
	[Address(RVA = "0x1993798", Offset = "0x1993798", VA = "0x1993798")]
	public void LoadLocalizedBank(string in_bankFilename)
	{
	}

	[Token(Token = "0x600479D")]
	[Address(RVA = "0x19939B4", Offset = "0x19939B4", VA = "0x19939B4")]
	private uint AllocateAlignedBuffer(byte[] data)
	{
		return default;
	}

	[Token(Token = "0x600479E")]
	[Address(RVA = "0x1993BD0", Offset = "0x1993BD0", VA = "0x1993BD0")]
	[DebuggerHidden]
	private IEnumerator LoadFile()
	{
		return null;
	}

	[Token(Token = "0x600479F")]
	[Address(RVA = "0x1993984", Offset = "0x1993984", VA = "0x1993984")]
	private void DoLoadBank(string in_bankPath)
	{
	}

	[Token(Token = "0x60047A0")]
	[Address(RVA = "0x1993C44", Offset = "0x1993C44", VA = "0x1993C44")]
	private void OnDestroy()
	{
	}
}
