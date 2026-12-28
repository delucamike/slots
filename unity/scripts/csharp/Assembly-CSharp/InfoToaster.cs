using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000430")]
public class InfoToaster : ToasterPopupPanel
{
	[Token(Token = "0x2000D1C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83ACAC", Offset = "0x83ACAC")]
	private sealed class _003COnIdle_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004196")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x4004197")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x4004198")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000C69")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055A7")]
			[Address(RVA = "0x8FAF50", Offset = "0x8FAF50", VA = "0x8FAF50", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C6A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055A8")]
			[Address(RVA = "0x8FAF58", Offset = "0x8FAF58", VA = "0x8FAF58", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055A5")]
		[Address(RVA = "0x8FAE40", Offset = "0x8FAE40", VA = "0x8FAE40")]
		[DebuggerHidden]
		public _003COnIdle_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055A6")]
		[Address(RVA = "0x8FAE48", Offset = "0x8FAE48", VA = "0x8FAE48", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055A9")]
		[Address(RVA = "0x8FAF60", Offset = "0x8FAF60", VA = "0x8FAF60", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055AA")]
		[Address(RVA = "0x8FAF74", Offset = "0x8FAF74", VA = "0x8FAF74", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001917")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Text _toasterDescription;

	[Token(Token = "0x4001918")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private string _descriptionId;

	[Token(Token = "0x6001A02")]
	[Address(RVA = "0x8FACBC", Offset = "0x8FACBC", VA = "0x8FACBC")]
	public InfoToaster()
	{
	}

	[Token(Token = "0x6001A03")]
	[Address(RVA = "0x8FAD14", Offset = "0x8FAD14", VA = "0x8FAD14", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001A04")]
	[Address(RVA = "0x8FADE4", Offset = "0x8FADE4", VA = "0x8FADE4", Slot = "22")]
	[DebuggerHidden]
	protected override IEnumerator OnIdle()
	{
		return null;
	}
}
