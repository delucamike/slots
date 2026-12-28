using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x200029C")]
public class MultiChoicePickerAnimController : MonoBehaviour
{
	[Token(Token = "0x2000BD1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CB6C", Offset = "0x82CB6C")]
	private sealed class _003CActivateButtonDelayed_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B1D")]
		[FieldOffset(Offset = "0x10")]
		internal float delay;

		[Token(Token = "0x4003B1E")]
		[FieldOffset(Offset = "0x18")]
		internal GameObject buttonGO;

		[Token(Token = "0x4003B1F")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003B20")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B21")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000AC3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F93")]
			[Address(RVA = "0xAD7438", Offset = "0xAD7438", VA = "0xAD7438", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AC4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F94")]
			[Address(RVA = "0xAD7440", Offset = "0xAD7440", VA = "0xAD7440", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F91")]
		[Address(RVA = "0xAD7298", Offset = "0xAD7298", VA = "0xAD7298")]
		[DebuggerHidden]
		public _003CActivateButtonDelayed_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F92")]
		[Address(RVA = "0xAD7354", Offset = "0xAD7354", VA = "0xAD7354", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F95")]
		[Address(RVA = "0xAD7448", Offset = "0xAD7448", VA = "0xAD7448", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F96")]
		[Address(RVA = "0xAD745C", Offset = "0xAD745C", VA = "0xAD745C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BD2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CBCC", Offset = "0x82CBCC")]
	private sealed class _003CIdleBreaker_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B22")]
		[FieldOffset(Offset = "0x10")]
		internal float _003Cdelay_003E__1;

		[Token(Token = "0x4003B23")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CrandomButtonIndex_003E__1;

		[Token(Token = "0x4003B24")]
		[FieldOffset(Offset = "0x18")]
		internal Button _003CrandomButton_003E__1;

		[Token(Token = "0x4003B25")]
		[FieldOffset(Offset = "0x20")]
		internal MultiChoicePickerAnimController _0024this;

		[Token(Token = "0x4003B26")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003B27")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B28")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000AC5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F99")]
			[Address(RVA = "0xAD7758", Offset = "0xAD7758", VA = "0xAD7758", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AC6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004F9A")]
			[Address(RVA = "0xAD7760", Offset = "0xAD7760", VA = "0xAD7760", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F97")]
		[Address(RVA = "0xAD7340", Offset = "0xAD7340", VA = "0xAD7340")]
		[DebuggerHidden]
		public _003CIdleBreaker_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004F98")]
		[Address(RVA = "0xAD74C0", Offset = "0xAD74C0", VA = "0xAD74C0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004F9B")]
		[Address(RVA = "0xAD7768", Offset = "0xAD7768", VA = "0xAD7768", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004F9C")]
		[Address(RVA = "0xAD777C", Offset = "0xAD777C", VA = "0xAD777C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000F5B")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnPick;

	[Token(Token = "0x4000F5C")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnIdleAnim;

	[Token(Token = "0x4000F5D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private MultiChoicePicker _multiChoicePicker;

	[Token(Token = "0x4000F5E")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82CAB0", Offset = "0x82CAB0")]
	[SerializeField]
	private float _minDelayForShow;

	[Token(Token = "0x4000F5F")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float _maxDelayForShow;

	[Token(Token = "0x4000F60")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _minDelayForIdleBreak;

	[Token(Token = "0x4000F61")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float _maxDelayForIdleBreak;

	[Token(Token = "0x4000F62")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _idleBreakTrigger;

	[Token(Token = "0x4000F63")]
	[FieldOffset(Offset = "0x48")]
	private bool _isBonusGameInProgress;

	[Token(Token = "0x4000F64")]
	[FieldOffset(Offset = "0x50")]
	private List<Button> _activeButtons;

	[Token(Token = "0x6001053")]
	[Address(RVA = "0xAD6DA8", Offset = "0xAD6DA8", VA = "0xAD6DA8")]
	public MultiChoicePickerAnimController()
	{
	}

	[Token(Token = "0x6001054")]
	[Address(RVA = "0xAD6E14", Offset = "0xAD6E14", VA = "0xAD6E14")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001055")]
	[Address(RVA = "0xAD7200", Offset = "0xAD7200", VA = "0xAD7200")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001056")]
	[Address(RVA = "0xAD7108", Offset = "0xAD7108", VA = "0xAD7108")]
	[DebuggerHidden]
	private IEnumerator ActivateButtonDelayed(GameObject buttonGO, float delay)
	{
		return null;
	}

	[Token(Token = "0x6001057")]
	[Address(RVA = "0xAD72A0", Offset = "0xAD72A0", VA = "0xAD72A0")]
	private void OnButtonClicked(Button clickedButton)
	{
	}

	[Token(Token = "0x6001058")]
	[Address(RVA = "0xAD7194", Offset = "0xAD7194", VA = "0xAD7194")]
	[DebuggerHidden]
	private IEnumerator IdleBreaker()
	{
		return null;
	}

	[Token(Token = "0x6001059")]
	[Address(RVA = "0xAD7348", Offset = "0xAD7348", VA = "0xAD7348")]
	private void OnEndPickHandler(BonusGame bonus)
	{
	}
}
