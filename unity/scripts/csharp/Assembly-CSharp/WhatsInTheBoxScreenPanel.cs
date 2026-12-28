using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200047F")]
public class WhatsInTheBoxScreenPanel : BaseTemplatePanel
{
	[Token(Token = "0x2000D66")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E7E8", Offset = "0x83E7E8")]
	private sealed class _003CShowPopup_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042EF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal long result;

		[Token(Token = "0x40042F0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal long[] remainingPicks;

		[Token(Token = "0x40042F1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal WhatsInTheBoxScreenPanel _0024this;

		[Token(Token = "0x40042F2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40042F3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40042F4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000CE1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600573B")]
			[Address(RVA = "0x9DCC90", Offset = "0x9DCC90", VA = "0x9DCC90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CE2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600573C")]
			[Address(RVA = "0x9DCC98", Offset = "0x9DCC98", VA = "0x9DCC98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005739")]
		[Address(RVA = "0x9DCBE0", Offset = "0x9DCBE0", VA = "0x9DCBE0")]
		[DebuggerHidden]
		public _003CShowPopup_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600573A")]
		[Address(RVA = "0x9DCBE8", Offset = "0x9DCBE8", VA = "0x9DCBE8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600573D")]
		[Address(RVA = "0x9DCCA0", Offset = "0x9DCCA0", VA = "0x9DCCA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600573E")]
		[Address(RVA = "0x9DCCB4", Offset = "0x9DCCB4", VA = "0x9DCCB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001BA6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private WhatsInTheBoxPopup _popup;

	[Token(Token = "0x1700029A")]
	public WhatsInTheBoxPopup Popup
	{
		[Token(Token = "0x6001C5C")]
		[Address(RVA = "0x9DB1C8", Offset = "0x9DB1C8", VA = "0x9DB1C8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001C5B")]
	[Address(RVA = "0x9DCBD0", Offset = "0x9DCBD0", VA = "0x9DCBD0")]
	public WhatsInTheBoxScreenPanel()
	{
	}

	[Token(Token = "0x6001C5D")]
	[Address(RVA = "0x9DCBD8", Offset = "0x9DCBD8", VA = "0x9DCBD8", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001C5E")]
	[Address(RVA = "0x9DB234", Offset = "0x9DB234", VA = "0x9DB234")]
	[DebuggerHidden]
	public IEnumerator ShowPopup(long result, [Optional] long[] remainingPicks)
	{
		return null;
	}
}
