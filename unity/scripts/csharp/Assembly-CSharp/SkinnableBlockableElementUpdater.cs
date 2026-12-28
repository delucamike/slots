using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200049C")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x83F91C", Offset = "0x83F91C")]
public class SkinnableBlockableElementUpdater : MonoBehaviour
{
	[Token(Token = "0x2000D78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F9A0", Offset = "0x83F9A0")]
	private sealed class _003CUpdateBlockableElementsCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004385")]
		[FieldOffset(Offset = "0x10")]
		internal List<string>.Enumerator _0024locvar0;

		[Token(Token = "0x4004386")]
		[FieldOffset(Offset = "0x28")]
		internal string _003CpanelId_003E__1;

		[Token(Token = "0x4004387")]
		[FieldOffset(Offset = "0x30")]
		internal UIManager.RequestPanelAsync _003Crequest_003E__2;

		[Token(Token = "0x4004388")]
		[FieldOffset(Offset = "0x38")]
		internal SkinnableBlockableElementUpdater _0024this;

		[Token(Token = "0x4004389")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x400438A")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400438B")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000CFF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600579E")]
			[Address(RVA = "0x18813AC", Offset = "0x18813AC", VA = "0x18813AC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D00")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600579F")]
			[Address(RVA = "0x18813B4", Offset = "0x18813B4", VA = "0x18813B4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600579C")]
		[Address(RVA = "0x1881044", Offset = "0x1881044", VA = "0x1881044")]
		[DebuggerHidden]
		public _003CUpdateBlockableElementsCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600579D")]
		[Address(RVA = "0x188104C", Offset = "0x188104C", VA = "0x188104C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057A0")]
		[Address(RVA = "0x18813BC", Offset = "0x18813BC", VA = "0x18813BC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057A1")]
		[Address(RVA = "0x1881434", Offset = "0x1881434", VA = "0x1881434", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C6E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<string> _panelsIdsToUpdate;

	[Token(Token = "0x4001C6F")]
	[FieldOffset(Offset = "0x20")]
	private SkinnableElement _skinnableElement;

	[Token(Token = "0x6001CEF")]
	[Address(RVA = "0x1880BF4", Offset = "0x1880BF4", VA = "0x1880BF4")]
	public SkinnableBlockableElementUpdater()
	{
	}

	[Token(Token = "0x6001CF0")]
	[Address(RVA = "0x1880BFC", Offset = "0x1880BFC", VA = "0x1880BFC")]
	private void Start()
	{
	}

	[Token(Token = "0x6001CF1")]
	[Address(RVA = "0x1880D90", Offset = "0x1880D90", VA = "0x1880D90")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001CF2")]
	[Address(RVA = "0x1880F58", Offset = "0x1880F58", VA = "0x1880F58")]
	private void UpdateBlockableElements(GameObject gameObject)
	{
	}

	[Token(Token = "0x6001CF3")]
	[Address(RVA = "0x1880FD8", Offset = "0x1880FD8", VA = "0x1880FD8")]
	[DebuggerHidden]
	private IEnumerator UpdateBlockableElementsCoroutine()
	{
		return null;
	}
}
