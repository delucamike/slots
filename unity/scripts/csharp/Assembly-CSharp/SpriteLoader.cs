using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004B3")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8405E4", Offset = "0x8405E4")]
public class SpriteLoader : MonoBehaviour
{
	[Token(Token = "0x2000D8C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840740", Offset = "0x840740")]
	private sealed class _003CLoadIconAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043E3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SoftReference iconRef;

		[Token(Token = "0x40043E4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x40043E5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal SpriteLoader _0024this;

		[Token(Token = "0x40043E6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40043E7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40043E8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D15")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057F4")]
			[Address(RVA = "0xA992CC", Offset = "0xA992CC", VA = "0xA992CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D16")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057F5")]
			[Address(RVA = "0xA992D4", Offset = "0xA992D4", VA = "0xA992D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057F2")]
		[Address(RVA = "0xA98FBC", Offset = "0xA98FBC", VA = "0xA98FBC")]
		[DebuggerHidden]
		public _003CLoadIconAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057F3")]
		[Address(RVA = "0xA98FC4", Offset = "0xA98FC4", VA = "0xA98FC4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057F6")]
		[Address(RVA = "0xA992DC", Offset = "0xA992DC", VA = "0xA992DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057F7")]
		[Address(RVA = "0xA992F0", Offset = "0xA992F0", VA = "0xA992F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001CDE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x840648", Offset = "0x840648")]
	private SoftReference _spriteRef;

	[Token(Token = "0x4001CDF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[SerializeField]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x8406BC", Offset = "0x8406BC")]
	private SoftReference _fallbackSpriteRef;

	[Token(Token = "0x4001CE0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private Image _img;

	[Token(Token = "0x170002A6")]
	private Image image
	{
		[Token(Token = "0x6001D7A")]
		[Address(RVA = "0xA98E28", Offset = "0xA98E28", VA = "0xA98E28")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001D79")]
	[Address(RVA = "0xA98E20", Offset = "0xA98E20", VA = "0xA98E20")]
	public SpriteLoader()
	{
	}

	[Token(Token = "0x6001D7B")]
	[Address(RVA = "0xA98EC8", Offset = "0xA98EC8", VA = "0xA98EC8")]
	private void Start()
	{
	}

	[Token(Token = "0x6001D7C")]
	[Address(RVA = "0xA7F808", Offset = "0xA7F808", VA = "0xA7F808")]
	public void LoadSprite([Optional] SoftReference spriteRef)
	{
	}

	[Token(Token = "0x6001D7D")]
	[Address(RVA = "0xA98F30", Offset = "0xA98F30", VA = "0xA98F30")]
	[DebuggerHidden]
	public IEnumerator LoadIconAsync(SoftReference iconRef)
	{
		return null;
	}

	[Token(Token = "0x6001D7E")]
	[Address(RVA = "0xA7F6E8", Offset = "0xA7F6E8", VA = "0xA7F6E8")]
	public List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}
}
