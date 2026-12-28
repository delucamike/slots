using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200028B")]
public class FreeSpinsPicker : FreeSpinBonus
{
	[Token(Token = "0x2000BA9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B3B0", Offset = "0x82B3B0")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A39")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003A3A")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003A3B")]
		[FieldOffset(Offset = "0x20")]
		internal bool _003Cautoplay_003E__0;

		[Token(Token = "0x4003A3C")]
		[FieldOffset(Offset = "0x28")]
		internal PickPaytableSection _003CfreeSpinsPickerSection_003E__0;

		[Token(Token = "0x4003A3D")]
		[FieldOffset(Offset = "0x30")]
		internal Pick _003Cpick_003E__0;

		[Token(Token = "0x4003A3E")]
		[FieldOffset(Offset = "0x38")]
		internal FreeSpinsPicker _0024this;

		[Token(Token = "0x4003A3F")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003A40")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A41")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000A95")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004EE6")]
			[Address(RVA = "0x18E54EC", Offset = "0x18E54EC", VA = "0x18E54EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A96")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004EE7")]
			[Address(RVA = "0x18E54F4", Offset = "0x18E54F4", VA = "0x18E54F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004EE4")]
		[Address(RVA = "0x18E4FF4", Offset = "0x18E4FF4", VA = "0x18E4FF4")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004EE5")]
		[Address(RVA = "0x18E4FFC", Offset = "0x18E4FFC", VA = "0x18E4FFC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004EE8")]
		[Address(RVA = "0x18E54FC", Offset = "0x18E54FC", VA = "0x18E54FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004EE9")]
		[Address(RVA = "0x18E5510", Offset = "0x18E5510", VA = "0x18E5510", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E76")]
	[FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82B2EC", Offset = "0x82B2EC")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82B2EC", Offset = "0x82B2EC")]
	[SerializeField]
	private string _freeSpinsPickerSectionName;

	[Token(Token = "0x4000E77")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _freespinsAmountText;

	[Token(Token = "0x4000E78")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private GameObject _fakeFreeSpinsTextsGroup;

	[Token(Token = "0x6000FE6")]
	[Address(RVA = "0xA17228", Offset = "0xA17228", VA = "0xA17228")]
	public FreeSpinsPicker()
	{
	}

	[Token(Token = "0x6000FE7")]
	[Address(RVA = "0xA172AC", Offset = "0xA172AC", VA = "0xA172AC", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000FE8")]
	[Address(RVA = "0xA17348", Offset = "0xA17348", VA = "0xA17348")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82B378", Offset = "0x82B378")]
	[DebuggerHidden]
	private IEnumerator _003CInitialize_003E__BaseCallProxy0(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}
}
