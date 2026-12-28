using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x20004A8")]
public class SoftAutoScroll : MonoBehaviour
{
	[Token(Token = "0x2000D86")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840228", Offset = "0x840228")]
	private sealed class _003CPositionScrollView_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043D2")]
		[FieldOffset(Offset = "0x10")]
		internal SoftAutoScroll _0024this;

		[Token(Token = "0x40043D3")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40043D4")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40043D5")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D11")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057DF")]
			[Address(RVA = "0xA839C0", Offset = "0xA839C0", VA = "0xA839C0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D12")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057E0")]
			[Address(RVA = "0xA839C8", Offset = "0xA839C8", VA = "0xA839C8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057DD")]
		[Address(RVA = "0xA837CC", Offset = "0xA837CC", VA = "0xA837CC")]
		[DebuggerHidden]
		public _003CPositionScrollView_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057DE")]
		[Address(RVA = "0xA837D4", Offset = "0xA837D4", VA = "0xA837D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057E1")]
		[Address(RVA = "0xA839D0", Offset = "0xA839D0", VA = "0xA839D0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057E2")]
		[Address(RVA = "0xA839E4", Offset = "0xA839E4", VA = "0xA839E4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001CAA")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Image _whiteTexture;

	[Token(Token = "0x4001CAB")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private RectTransform _contentTransform;

	[Token(Token = "0x4001CAC")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private ScrollViewDragListener _scrollListener;

	[Token(Token = "0x4001CAD")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Vector2 _fromPosition;

	[Token(Token = "0x4001CAE")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Vector2 _toPosition;

	[Token(Token = "0x4001CAF")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private AnimationCurve _curve;

	[Token(Token = "0x4001CB0")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private bool _disabledOnFinish;

	[Token(Token = "0x4001CB1")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8401DC", Offset = "0x8401DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8401DC", Offset = "0x8401DC")]
	private Action m_OnScrollFinished;

	[Token(Token = "0x4001CB2")]
	private const float _kMinimumDistanceEndScroll = 0.5f;

	[Token(Token = "0x4001CB3")]
	[FieldOffset(Offset = "0x58")]
	private bool _scroll;

	[Token(Token = "0x4001CB4")]
	[FieldOffset(Offset = "0x5C")]
	private float _elapsedTime;

	[Token(Token = "0x140000C9")]
	public event Action OnScrollFinished
	{
		[Token(Token = "0x6001D38")]
		[Address(RVA = "0xA831AC", Offset = "0xA831AC", VA = "0xA831AC")]
		add
		{
		}
		[Token(Token = "0x6001D39")]
		[Address(RVA = "0xA83294", Offset = "0xA83294", VA = "0xA83294")]
		remove
		{
		}
	}

	[Token(Token = "0x6001D37")]
	[Address(RVA = "0xA8319C", Offset = "0xA8319C", VA = "0xA8319C")]
	public SoftAutoScroll()
	{
	}

	[Token(Token = "0x6001D3A")]
	[Address(RVA = "0xA8337C", Offset = "0xA8337C", VA = "0xA8337C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D3B")]
	[Address(RVA = "0xA83384", Offset = "0xA83384", VA = "0xA83384")]
	private void Update()
	{
	}

	[Token(Token = "0x6001D3C")]
	[Address(RVA = "0xA83670", Offset = "0xA83670", VA = "0xA83670")]
	public void StartAutoScroll()
	{
	}

	[Token(Token = "0x6001D3D")]
	[Address(RVA = "0xA8354C", Offset = "0xA8354C", VA = "0xA8354C")]
	private void EndAutoScroll(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001D3E")]
	[Address(RVA = "0xA83760", Offset = "0xA83760", VA = "0xA83760")]
	[DebuggerHidden]
	public IEnumerator PositionScrollView()
	{
		return null;
	}
}
