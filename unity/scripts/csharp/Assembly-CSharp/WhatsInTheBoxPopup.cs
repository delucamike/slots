using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x2000278")]
public class WhatsInTheBoxPopup : MonoBehaviour
{
	[Token(Token = "0x2000B97")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A594", Offset = "0x82A594")]
	private sealed class _003CShow_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039A9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator _003CbuttonAnimator_003E__0;

		[Token(Token = "0x40039AA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Canvas[] _003CpickedBtnCanvas_003E__0;

		[Token(Token = "0x40039AB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal Canvas[] _0024locvar0;

		[Token(Token = "0x40039AC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal int _0024locvar1;

		[Token(Token = "0x40039AD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal Text _003Cprice_003E__0;

		[Token(Token = "0x40039AE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal long result;

		[Token(Token = "0x40039AF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal int _003CpickIndex_003E__0;

		[Token(Token = "0x40039B0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal List<Button>.Enumerator _0024locvar2;

		[Token(Token = "0x40039B1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal long[] remainingPicks;

		[Token(Token = "0x40039B2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		internal Canvas[] _0024locvar3;

		[Token(Token = "0x40039B3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		internal int _0024locvar4;

		[Token(Token = "0x40039B4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		internal WhatsInTheBoxPopup _0024this;

		[Token(Token = "0x40039B5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x40039B6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x40039B7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x17000A75")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E82")]
			[Address(RVA = "0x9DCB08", Offset = "0x9DCB08", VA = "0x9DCB08", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A76")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E83")]
			[Address(RVA = "0x9DCB10", Offset = "0x9DCB10", VA = "0x9DCB10", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E80")]
		[Address(RVA = "0x9DBEC0", Offset = "0x9DBEC0", VA = "0x9DBEC0")]
		[DebuggerHidden]
		public _003CShow_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E81")]
		[Address(RVA = "0x9DBF74", Offset = "0x9DBF74", VA = "0x9DBF74", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E84")]
		[Address(RVA = "0x9DCB18", Offset = "0x9DCB18", VA = "0x9DCB18", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E85")]
		[Address(RVA = "0x9DCB2C", Offset = "0x9DCB2C", VA = "0x9DCB2C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E08")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82A3D8", Offset = "0x82A3D8")]
	private List<Button> _choiceButtons;

	[Token(Token = "0x4000E09")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82A424", Offset = "0x82A424")]
	private Animator _whatsInTheBoxAnimator;

	[Token(Token = "0x4000E0A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82A470", Offset = "0x82A470")]
	private string _pickedTrigger;

	[Token(Token = "0x4000E0B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82A4BC", Offset = "0x82A4BC")]
	private string _outTrigger;

	[Token(Token = "0x4000E0C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82A508", Offset = "0x82A508")]
	private string _outAnimation;

	[Token(Token = "0x4000E0D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _endState;

	[Token(Token = "0x4000E0E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _pickedButtonBool;

	[Token(Token = "0x4000E0F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float _delayBeforeOut;

	[Token(Token = "0x4000E10")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private Button _pickedButton;

	[Token(Token = "0x4000E11")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private DateTime _idleTimeStamp;

	[Token(Token = "0x4000E12")]
	private const int _kIdleTime = 6;

	[Token(Token = "0x4000E13")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	public UnityEvent OnIdle;

	[Token(Token = "0x170001AF")]
	public int TotalChoices
	{
		[Token(Token = "0x6000F6C")]
		[Address(RVA = "0x9DB1D0", Offset = "0x9DB1D0", VA = "0x9DB1D0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000F6B")]
	[Address(RVA = "0x9DBD88", Offset = "0x9DBD88", VA = "0x9DBD88")]
	public WhatsInTheBoxPopup()
	{
	}

	[Token(Token = "0x6000F6D")]
	[Address(RVA = "0x9DBE20", Offset = "0x9DBE20", VA = "0x9DBE20")]
	[DebuggerHidden]
	public IEnumerator Show(long result, [Optional] long[] remainingPicks)
	{
		return null;
	}

	[Token(Token = "0x6000F6E")]
	[Address(RVA = "0x9DBEC8", Offset = "0x9DBEC8", VA = "0x9DBEC8")]
	private void OnButtonClick(int buttonIndex)
	{
	}
}
