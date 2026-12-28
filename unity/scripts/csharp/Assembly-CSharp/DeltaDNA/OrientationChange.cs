using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x2000814")]
public class OrientationChange : MonoBehaviour
{
	[Token(Token = "0x2000E4E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E1D0", Offset = "0x84E1D0")]
	private sealed class _003CCheckForChange_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004786")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003Cchanged_003E__1;

		[Token(Token = "0x4004787")]
		[FieldOffset(Offset = "0x18")]
		internal OrientationChange _0024this;

		[Token(Token = "0x4004788")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004789")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400478A")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000DEF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005B4E")]
			[Address(RVA = "0xC962E4", Offset = "0xC962E4", VA = "0xC962E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DF0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B4F")]
			[Address(RVA = "0xC962EC", Offset = "0xC962EC", VA = "0xC962EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B4C")]
		[Address(RVA = "0xC95FE0", Offset = "0xC95FE0", VA = "0xC95FE0")]
		[DebuggerHidden]
		public _003CCheckForChange_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005B4D")]
		[Address(RVA = "0xC95FF0", Offset = "0xC95FF0", VA = "0xC95FF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B50")]
		[Address(RVA = "0xC962F4", Offset = "0xC962F4", VA = "0xC962F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B51")]
		[Address(RVA = "0xC96308", Offset = "0xC96308", VA = "0xC96308", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400295C")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E184", Offset = "0x84E184")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E184", Offset = "0x84E184")]
	private Action m_onChange;

	[Token(Token = "0x400295D")]
	[FieldOffset(Offset = "0x20")]
	private Vector2 resolution;

	[Token(Token = "0x400295E")]
	[FieldOffset(Offset = "0x28")]
	private DeviceOrientation orientation;

	[Token(Token = "0x400295F")]
	[FieldOffset(Offset = "0x2C")]
	private bool running;

	[Token(Token = "0x1400010F")]
	private event Action onChange
	{
		[Token(Token = "0x6002F73")]
		[Address(RVA = "0xC95D78", Offset = "0xC95D78", VA = "0xC95D78")]
		add
		{
		}
		[Token(Token = "0x6002F74")]
		[Address(RVA = "0xC95E60", Offset = "0xC95E60", VA = "0xC95E60")]
		remove
		{
		}
	}

	[Token(Token = "0x6002F72")]
	[Address(RVA = "0xC95D68", Offset = "0xC95D68", VA = "0xC95D68")]
	private OrientationChange()
	{
	}

	[Token(Token = "0x6002F75")]
	[Address(RVA = "0xC89994", Offset = "0xC89994", VA = "0xC89994")]
	public void Init(Action onChange)
	{
	}

	[Token(Token = "0x6002F76")]
	[Address(RVA = "0xC95F48", Offset = "0xC95F48", VA = "0xC95F48")]
	private void Start()
	{
	}

	[Token(Token = "0x6002F77")]
	[Address(RVA = "0xC95F74", Offset = "0xC95F74", VA = "0xC95F74")]
	[DebuggerHidden]
	private IEnumerator CheckForChange()
	{
		return null;
	}

	[Token(Token = "0x6002F78")]
	[Address(RVA = "0xC95FE8", Offset = "0xC95FE8", VA = "0xC95FE8")]
	private void OnDestroy()
	{
	}
}
