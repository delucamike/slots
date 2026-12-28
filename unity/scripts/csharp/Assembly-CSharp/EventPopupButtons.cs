using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004A9")]
public class EventPopupButtons : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004AA")]
	private class ButtonDef
	{
		[Token(Token = "0x4001CBD")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x4001CBE")]
		[FieldOffset(Offset = "0x18")]
		public GameObject Prefab;

		[Token(Token = "0x6001D49")]
		[Address(RVA = "0x9F40EC", Offset = "0x9F40EC", VA = "0x9F40EC")]
		public ButtonDef()
		{
		}
	}

	[Token(Token = "0x2000D8A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840344", Offset = "0x840344")]
	private sealed class _003CPerformActionAfterClose_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043DC")]
		[FieldOffset(Offset = "0x10")]
		internal DelegatesTable.DelegateDef delegateDefinition;

		[Token(Token = "0x40043DD")]
		[FieldOffset(Offset = "0x18")]
		internal string actionParam;

		[Token(Token = "0x40043DE")]
		[FieldOffset(Offset = "0x20")]
		internal EventPopupButtons _0024this;

		[Token(Token = "0x40043DF")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40043E0")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40043E1")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D13")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057EB")]
			[Address(RVA = "0x9F3F40", Offset = "0x9F3F40", VA = "0x9F3F40", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D14")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057EC")]
			[Address(RVA = "0x9F3F48", Offset = "0x9F3F48", VA = "0x9F3F48", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057E9")]
		[Address(RVA = "0x9F3C94", Offset = "0x9F3C94", VA = "0x9F3C94")]
		[DebuggerHidden]
		public _003CPerformActionAfterClose_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057EA")]
		[Address(RVA = "0x9F3E04", Offset = "0x9F3E04", VA = "0x9F3E04", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057ED")]
		[Address(RVA = "0x9F3F50", Offset = "0x9F3F50", VA = "0x9F3F50", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057EE")]
		[Address(RVA = "0x9F3F64", Offset = "0x9F3F64", VA = "0x9F3F64", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60057EF")]
		[Address(RVA = "0x9F3FC8", Offset = "0x9F3FC8", VA = "0x9F3FC8")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001CB6")]
	[FieldOffset(Offset = "0x20")]
	private readonly char[] _kSeparators;

	[Token(Token = "0x4001CB7")]
	[FieldOffset(Offset = "0x28")]
	private IPopupDefinitionProvider _popupDefProvider;

	[Token(Token = "0x4001CB8")]
	[FieldOffset(Offset = "0x30")]
	private IPopupCloser _popupCloser;

	[Token(Token = "0x4001CB9")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private List<ButtonDef> ButtonPrefabs;

	[Token(Token = "0x4001CBA")]
	[FieldOffset(Offset = "0x40")]
	private KeyboardMapping _keyboardMappingReference;

	[Token(Token = "0x4001CBB")]
	[FieldOffset(Offset = "0x48")]
	private KeyboardManager.Action _uniqueButtonAction;

	[Token(Token = "0x4001CBC")]
	[FieldOffset(Offset = "0x50")]
	private bool _processingButton;

	[Token(Token = "0x170002A5")]
	[field: Token(Token = "0x4001CB5")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840288", Offset = "0x840288")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x840288", Offset = "0x840288")]
	public string ButtonText
	{
		[Token(Token = "0x6001D40")]
		[Address(RVA = "0x9F2FD4", Offset = "0x9F2FD4", VA = "0x9F2FD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8402D4", Offset = "0x8402D4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001D41")]
		[Address(RVA = "0x9F2FDC", Offset = "0x9F2FDC", VA = "0x9F2FDC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8402E4", Offset = "0x8402E4")]
		private set
		{
		}
	}

	[Token(Token = "0x6001D3F")]
	[Address(RVA = "0x9F2F40", Offset = "0x9F2F40", VA = "0x9F2F40")]
	public EventPopupButtons()
	{
	}

	[Token(Token = "0x6001D42")]
	[Address(RVA = "0x9F2FE4", Offset = "0x9F2FE4", VA = "0x9F2FE4")]
	private void CallSingleButtonShortcut()
	{
	}

	[Token(Token = "0x6001D43")]
	[Address(RVA = "0x9F30F0", Offset = "0x9F30F0", VA = "0x9F30F0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D44")]
	[Address(RVA = "0x9F32BC", Offset = "0x9F32BC", VA = "0x9F32BC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D45")]
	[Address(RVA = "0x9F33DC", Offset = "0x9F33DC", VA = "0x9F33DC")]
	private void OnPopupDefProvided(PopupData.PopupDefinition def)
	{
	}

	[Token(Token = "0x6001D46")]
	[Address(RVA = "0x9F3938", Offset = "0x9F3938", VA = "0x9F3938")]
	private void OnButtonClicked(string actionId, string actionParam)
	{
	}

	[Token(Token = "0x6001D47")]
	[Address(RVA = "0x9F3BF8", Offset = "0x9F3BF8", VA = "0x9F3BF8")]
	[DebuggerHidden]
	private IEnumerator PerformActionAfterClose(DelegatesTable.DelegateDef delegateDefinition, string actionParam)
	{
		return null;
	}

	[Token(Token = "0x6001D48")]
	[Address(RVA = "0x9F3C9C", Offset = "0x9F3C9C", VA = "0x9F3C9C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840304", Offset = "0x840304")]
	private void _003CAwake_003Em__0()
	{
	}
}
