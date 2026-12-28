using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004B7")]
public class SubCanvasToWorld : MonoBehaviour
{
	[Token(Token = "0x2000D8D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840884", Offset = "0x840884")]
	private sealed class _003CStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043E9")]
		[FieldOffset(Offset = "0x10")]
		internal Canvas _003Ccanvas_003E__0;

		[Token(Token = "0x40043EA")]
		[FieldOffset(Offset = "0x18")]
		internal SubCanvasToWorld _0024this;

		[Token(Token = "0x40043EB")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40043EC")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40043ED")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D17")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057FA")]
			[Address(RVA = "0xA3F37C", Offset = "0xA3F37C", VA = "0xA3F37C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D18")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057FB")]
			[Address(RVA = "0xA3F384", Offset = "0xA3F384", VA = "0xA3F384", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057F8")]
		[Address(RVA = "0xA3F208", Offset = "0xA3F208", VA = "0xA3F208")]
		[DebuggerHidden]
		public _003CStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057F9")]
		[Address(RVA = "0xA3F210", Offset = "0xA3F210", VA = "0xA3F210", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057FC")]
		[Address(RVA = "0xA3F38C", Offset = "0xA3F38C", VA = "0xA3F38C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057FD")]
		[Address(RVA = "0xA3F3A0", Offset = "0xA3F3A0", VA = "0xA3F3A0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001CEA")]
	[FieldOffset(Offset = "0x18")]
	[SortingLayer]
	public int SortingLayer;

	[Token(Token = "0x4001CEB")]
	[FieldOffset(Offset = "0x1C")]
	public int SortingOrder;

	[Token(Token = "0x6001D86")]
	[Address(RVA = "0xA3F194", Offset = "0xA3F194", VA = "0xA3F194")]
	public SubCanvasToWorld()
	{
	}

	[Token(Token = "0x6001D87")]
	[Address(RVA = "0xA3F19C", Offset = "0xA3F19C", VA = "0xA3F19C")]
	[DebuggerHidden]
	private IEnumerator Start()
	{
		return null;
	}
}
