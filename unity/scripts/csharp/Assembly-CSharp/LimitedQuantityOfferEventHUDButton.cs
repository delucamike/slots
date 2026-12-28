using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003FB")]
public class LimitedQuantityOfferEventHUDButton : EventHUDButton
{
	[Token(Token = "0x2000CE5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x838B7C", Offset = "0x838B7C")]
	private sealed class _003CShowQuantityAnim_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400406A")]
		[FieldOffset(Offset = "0x10")]
		internal int quantity;

		[Token(Token = "0x400406B")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CdeltaQuantity_003E__0;

		[Token(Token = "0x400406C")]
		[FieldOffset(Offset = "0x18")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x400406D")]
		[FieldOffset(Offset = "0x1C")]
		internal float _003CcounterAnimTime_003E__0;

		[Token(Token = "0x400406E")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CquantityToShow_003E__1;

		[Token(Token = "0x400406F")]
		[FieldOffset(Offset = "0x28")]
		internal LimitedQuantityOfferEventHUDButton _0024this;

		[Token(Token = "0x4004070")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004071")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004072")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000C1F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600549A")]
			[Address(RVA = "0x911A90", Offset = "0x911A90", VA = "0x911A90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C20")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600549B")]
			[Address(RVA = "0x911A98", Offset = "0x911A98", VA = "0x911A98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005498")]
		[Address(RVA = "0x911740", Offset = "0x911740", VA = "0x911740")]
		[DebuggerHidden]
		public _003CShowQuantityAnim_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005499")]
		[Address(RVA = "0x911748", Offset = "0x911748", VA = "0x911748", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600549C")]
		[Address(RVA = "0x911AA0", Offset = "0x911AA0", VA = "0x911AA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600549D")]
		[Address(RVA = "0x911AB4", Offset = "0x911AB4", VA = "0x911AB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600549E")]
		[Address(RVA = "0x911B18", Offset = "0x911B18", VA = "0x911B18")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x40017A8")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private Text _quantityLeftText;

	[Token(Token = "0x40017A9")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private Text _counterText;

	[Token(Token = "0x40017AA")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private GameObject _soldOutTag;

	[Token(Token = "0x40017AB")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private float _maxCounterAnimTime;

	[Token(Token = "0x40017AC")]
	[FieldOffset(Offset = "0xBC")]
	[SerializeField]
	private int _quantityStringLength;

	[Token(Token = "0x40017AD")]
	[FieldOffset(Offset = "0xC0")]
	private float _singleCountAnimTime;

	[Token(Token = "0x40017AE")]
	private const char _kQtyStringAlignSymbol = '0';

	[Token(Token = "0x40017AF")]
	private const int _kInactiveQuantity = 0;

	[Token(Token = "0x40017B0")]
	[FieldOffset(Offset = "0xC4")]
	private int _currentQuantity;

	[Token(Token = "0x40017B1")]
	[FieldOffset(Offset = "0xC8")]
	private bool _isSoldOut;

	[Token(Token = "0x40017B2")]
	[FieldOffset(Offset = "0xC9")]
	private bool _isRoutineRunning;

	[Token(Token = "0x60018AC")]
	[Address(RVA = "0x910D78", Offset = "0x910D78", VA = "0x910D78")]
	public LimitedQuantityOfferEventHUDButton()
	{
	}

	[Token(Token = "0x60018AD")]
	[Address(RVA = "0x910D94", Offset = "0x910D94", VA = "0x910D94", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60018AE")]
	[Address(RVA = "0x910E88", Offset = "0x910E88", VA = "0x910E88")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60018AF")]
	[Address(RVA = "0x910FB4", Offset = "0x910FB4", VA = "0x910FB4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60018B0")]
	[Address(RVA = "0x9112A4", Offset = "0x9112A4", VA = "0x9112A4", Slot = "8")]
	protected override void Update()
	{
	}

	[Token(Token = "0x60018B1")]
	[Address(RVA = "0x911364", Offset = "0x911364", VA = "0x911364", Slot = "7")]
	public override void OnClick()
	{
	}

	[Token(Token = "0x60018B2")]
	[Address(RVA = "0x911060", Offset = "0x911060", VA = "0x911060")]
	private void OnQuantityReceived(bool success)
	{
	}

	[Token(Token = "0x60018B3")]
	[Address(RVA = "0x911420", Offset = "0x911420", VA = "0x911420")]
	private void Fallback()
	{
	}

	[Token(Token = "0x60018B4")]
	[Address(RVA = "0x9114D4", Offset = "0x9114D4", VA = "0x9114D4")]
	private void ShowItem(int quantity)
	{
	}

	[Token(Token = "0x60018B5")]
	[Address(RVA = "0x9116B4", Offset = "0x9116B4", VA = "0x9116B4")]
	[DebuggerHidden]
	private IEnumerator ShowQuantityAnim(int quantity)
	{
		return null;
	}

	[Token(Token = "0x60018B6")]
	[Address(RVA = "0x9115C0", Offset = "0x9115C0", VA = "0x9115C0")]
	private string FormatQuantity(int quantity)
	{
		return null;
	}
}
