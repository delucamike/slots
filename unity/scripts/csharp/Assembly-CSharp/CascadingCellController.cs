using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000211")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x826610", Offset = "0x826610")]
public class CascadingCellController : MonoBehaviour
{
	[Token(Token = "0x2000B2B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8266E0", Offset = "0x8266E0")]
	private sealed class _003CHide_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003744")]
		[FieldOffset(Offset = "0x10")]
		internal Animator _003CrefAnimator_003E__0;

		[Token(Token = "0x4003745")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CstartingStateHash_003E__0;

		[Token(Token = "0x4003746")]
		[FieldOffset(Offset = "0x20")]
		internal Animator[] _0024locvar0;

		[Token(Token = "0x4003747")]
		[FieldOffset(Offset = "0x28")]
		internal int _0024locvar1;

		[Token(Token = "0x4003748")]
		[FieldOffset(Offset = "0x30")]
		internal CascadingCellController _0024this;

		[Token(Token = "0x4003749")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400374A")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400374B")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x170009C5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C40")]
			[Address(RVA = "0xA6042C", Offset = "0xA6042C", VA = "0xA6042C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009C6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C41")]
			[Address(RVA = "0xA60434", Offset = "0xA60434", VA = "0xA60434", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C3E")]
		[Address(RVA = "0xA5FF2C", Offset = "0xA5FF2C", VA = "0xA5FF2C")]
		[DebuggerHidden]
		public _003CHide_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C3F")]
		[Address(RVA = "0xA60050", Offset = "0xA60050", VA = "0xA60050", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C42")]
		[Address(RVA = "0xA6043C", Offset = "0xA6043C", VA = "0xA6043C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C43")]
		[Address(RVA = "0xA60450", Offset = "0xA60450", VA = "0xA60450", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000B8F")]
	private const string kHideTriggerName = "Hide";

	[Token(Token = "0x4000B90")]
	private const string kNormalTriggerName = "Normal";

	[Token(Token = "0x4000B91")]
	[FieldOffset(Offset = "0x18")]
	public bool Removed;

	[Token(Token = "0x4000B92")]
	[FieldOffset(Offset = "0x19")]
	public bool ShouldBeRemoved;

	[Token(Token = "0x4000B94")]
	[FieldOffset(Offset = "0x1C")]
	public float PreviousPosition;

	[Token(Token = "0x4000B95")]
	[FieldOffset(Offset = "0x20")]
	private CellController _cellController;

	[Token(Token = "0x17000192")]
	[field: Token(Token = "0x4000B93")]
	[field: FieldOffset(Offset = "0x1A")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826674", Offset = "0x826674")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x826674", Offset = "0x826674")]
	public bool IsBeingRemoved
	{
		[Token(Token = "0x6000D37")]
		[Address(RVA = "0xA5FDCC", Offset = "0xA5FDCC", VA = "0xA5FDCC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8266B0", Offset = "0x8266B0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0xA5FDD4", Offset = "0xA5FDD4", VA = "0xA5FDD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8266C0", Offset = "0x8266C0")]
		private set
		{
		}
	}

	[Token(Token = "0x6000D36")]
	[Address(RVA = "0xA5FDC4", Offset = "0xA5FDC4", VA = "0xA5FDC4")]
	public CascadingCellController()
	{
	}

	[Token(Token = "0x6000D39")]
	[Address(RVA = "0xA5FDE0", Offset = "0xA5FDE0", VA = "0xA5FDE0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D3A")]
	[Address(RVA = "0xA5FE38", Offset = "0xA5FE38", VA = "0xA5FE38")]
	public void Remove()
	{
	}

	[Token(Token = "0x6000D3B")]
	[Address(RVA = "0xA5FEC0", Offset = "0xA5FEC0", VA = "0xA5FEC0")]
	[DebuggerHidden]
	private IEnumerator Hide()
	{
		return null;
	}

	[Token(Token = "0x6000D3C")]
	[Address(RVA = "0xA5FF34", Offset = "0xA5FF34", VA = "0xA5FF34")]
	public void Reset()
	{
	}
}
