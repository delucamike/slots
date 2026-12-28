using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003C8")]
public class CloseLevelPreviewOnClick : MonoBehaviour
{
	[Token(Token = "0x2000CD3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8374C0", Offset = "0x8374C0")]
	private sealed class _003CStartAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004017")]
		[FieldOffset(Offset = "0x10")]
		internal CloseLevelPreviewOnClick _0024this;

		[Token(Token = "0x4004018")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004019")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400401A")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C0B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600544E")]
			[Address(RVA = "0xA72928", Offset = "0xA72928", VA = "0xA72928", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C0C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600544F")]
			[Address(RVA = "0xA72930", Offset = "0xA72930", VA = "0xA72930", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600544C")]
		[Address(RVA = "0xA727D4", Offset = "0xA727D4", VA = "0xA727D4")]
		[DebuggerHidden]
		public _003CStartAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600544D")]
		[Address(RVA = "0xA727DC", Offset = "0xA727DC", VA = "0xA727DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005450")]
		[Address(RVA = "0xA72938", Offset = "0xA72938", VA = "0xA72938", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005451")]
		[Address(RVA = "0xA7294C", Offset = "0xA7294C", VA = "0xA7294C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001688")]
	[FieldOffset(Offset = "0x18")]
	public RectTransform PreviewBtn;

	[Token(Token = "0x4001689")]
	[FieldOffset(Offset = "0x20")]
	private Animator _elementAnim;

	[Token(Token = "0x400168A")]
	[FieldOffset(Offset = "0x28")]
	private bool _exiting;

	[Token(Token = "0x400168B")]
	[FieldOffset(Offset = "0x30")]
	private SimpleRoutine _routine;

	[Token(Token = "0x400168C")]
	private const string _kOpenTooltipTrigger = "open";

	[Token(Token = "0x60017E1")]
	[Address(RVA = "0xA724B0", Offset = "0xA724B0", VA = "0xA724B0")]
	public CloseLevelPreviewOnClick()
	{
	}

	[Token(Token = "0x60017E2")]
	[Address(RVA = "0xA724B8", Offset = "0xA724B8", VA = "0xA724B8")]
	private void Start()
	{
	}

	[Token(Token = "0x60017E3")]
	[Address(RVA = "0xA72510", Offset = "0xA72510", VA = "0xA72510")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60017E4")]
	[Address(RVA = "0xA72528", Offset = "0xA72528", VA = "0xA72528")]
	private void Update()
	{
	}

	[Token(Token = "0x60017E5")]
	[Address(RVA = "0xA72768", Offset = "0xA72768", VA = "0xA72768")]
	[DebuggerHidden]
	private IEnumerator StartAnimation()
	{
		return null;
	}
}
