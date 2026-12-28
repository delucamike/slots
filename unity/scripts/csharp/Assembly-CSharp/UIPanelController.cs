using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004CD")]
public class UIPanelController : MonoBehaviour
{
	[Token(Token = "0x2000D96")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841190", Offset = "0x841190")]
	private sealed class _003CShowPanelAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004416")]
		[FieldOffset(Offset = "0x10")]
		internal UIManager.RequestPanelAsync _003Crequest_003E__0;

		[Token(Token = "0x4004417")]
		[FieldOffset(Offset = "0x18")]
		internal UIPanelController _0024this;

		[Token(Token = "0x4004418")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004419")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400441A")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D25")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005829")]
			[Address(RVA = "0x8E2B64", Offset = "0x8E2B64", VA = "0x8E2B64", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D26")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600582A")]
			[Address(RVA = "0x8E2B6C", Offset = "0x8E2B6C", VA = "0x8E2B6C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005827")]
		[Address(RVA = "0x8E2694", Offset = "0x8E2694", VA = "0x8E2694")]
		[DebuggerHidden]
		public _003CShowPanelAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005828")]
		[Address(RVA = "0x8E2A24", Offset = "0x8E2A24", VA = "0x8E2A24", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600582B")]
		[Address(RVA = "0x8E2B74", Offset = "0x8E2B74", VA = "0x8E2B74", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600582C")]
		[Address(RVA = "0x8E2B88", Offset = "0x8E2B88", VA = "0x8E2B88", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D48")]
	[FieldOffset(Offset = "0x18")]
	public string PanelName;

	[Token(Token = "0x4001D49")]
	[FieldOffset(Offset = "0x20")]
	public int PanelPriority;

	[Token(Token = "0x4001D4A")]
	[FieldOffset(Offset = "0x24")]
	public MessageBoxPanel.TemplateLayoutType ButtonsLayout;

	[Token(Token = "0x4001D4B")]
	[FieldOffset(Offset = "0x28")]
	private BasePanel _currentPanel;

	[Token(Token = "0x6001E05")]
	[Address(RVA = "0x8E23AC", Offset = "0x8E23AC", VA = "0x8E23AC")]
	public UIPanelController()
	{
	}

	[Token(Token = "0x6001E06")]
	[Address(RVA = "0x8E23BC", Offset = "0x8E23BC", VA = "0x8E23BC")]
	public void ShowPanel()
	{
	}

	[Token(Token = "0x6001E07")]
	[Address(RVA = "0x8E2628", Offset = "0x8E2628", VA = "0x8E2628")]
	[DebuggerHidden]
	private IEnumerator ShowPanelAsync()
	{
		return null;
	}

	[Token(Token = "0x6001E08")]
	[Address(RVA = "0x8E269C", Offset = "0x8E269C", VA = "0x8E269C")]
	public void HidePanel()
	{
	}

	[Token(Token = "0x6001E09")]
	[Address(RVA = "0x8E28FC", Offset = "0x8E28FC", VA = "0x8E28FC")]
	private GameObject FindPanelRoot(Transform parent, string childName)
	{
		return null;
	}
}
