using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000310")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x830B4C", Offset = "0x830B4C")]
public class SubSymbolAnimationHandler : MonoBehaviour
{
	[Token(Token = "0x2000C39")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830C88", Offset = "0x830C88")]
	private sealed class _003CActivateSubSymbol_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D4C")]
		[FieldOffset(Offset = "0x10")]
		internal SubSymbolAnimationHandler _0024this;

		[Token(Token = "0x4003D4D")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003D4E")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D4F")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B43")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005169")]
			[Address(RVA = "0xA43024", Offset = "0xA43024", VA = "0xA43024", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B44")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600516A")]
			[Address(RVA = "0xA4302C", Offset = "0xA4302C", VA = "0xA4302C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005167")]
		[Address(RVA = "0xA42C50", Offset = "0xA42C50", VA = "0xA42C50")]
		[DebuggerHidden]
		public _003CActivateSubSymbol_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005168")]
		[Address(RVA = "0xA42D1C", Offset = "0xA42D1C", VA = "0xA42D1C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600516B")]
		[Address(RVA = "0xA43034", Offset = "0xA43034", VA = "0xA43034", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600516C")]
		[Address(RVA = "0xA43048", Offset = "0xA43048", VA = "0xA43048", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011E4")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _subSymbolPrefab;

	[Token(Token = "0x40011E5")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform _subSymbolParent;

	[Token(Token = "0x40011E6")]
	[FieldOffset(Offset = "0x28")]
	[ReadOnly]
	[SerializeField]
	private string _regularSymbolHitTriggerName;

	[Token(Token = "0x40011E7")]
	[FieldOffset(Offset = "0x30")]
	[ReadOnly]
	[SerializeField]
	private string _subSymbolTriggerAnimName;

	[Token(Token = "0x40011E8")]
	[FieldOffset(Offset = "0x38")]
	[ReadOnly]
	[SerializeField]
	private string _subSymbolIntroClipName;

	[Token(Token = "0x40011E9")]
	[FieldOffset(Offset = "0x40")]
	private Symbol _subSymbol;

	[Token(Token = "0x40011EA")]
	[FieldOffset(Offset = "0x48")]
	private Animator _regularSymbolAnimator;

	[Token(Token = "0x40011EB")]
	[FieldOffset(Offset = "0x50")]
	private Animator _subSymbolAnimator;

	[Token(Token = "0x40011EC")]
	[FieldOffset(Offset = "0x58")]
	private bool _hasInstantiatedSubSymbol;

	[Token(Token = "0x40011ED")]
	[FieldOffset(Offset = "0x60")]
	private GameObject _subSymbolGo;

	[Token(Token = "0x17000209")]
	private Symbol SubSymbol
	{
		[Token(Token = "0x60012E6")]
		[Address(RVA = "0xA42A90", Offset = "0xA42A90", VA = "0xA42A90")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60012E5")]
	[Address(RVA = "0xA42A18", Offset = "0xA42A18", VA = "0xA42A18")]
	public SubSymbolAnimationHandler()
	{
	}

	[Token(Token = "0x60012E7")]
	[Address(RVA = "0xA42B8C", Offset = "0xA42B8C", VA = "0xA42B8C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60012E8")]
	[Address(RVA = "0xA42BE4", Offset = "0xA42BE4", VA = "0xA42BE4")]
	[DebuggerHidden]
	public IEnumerator ActivateSubSymbol()
	{
		return null;
	}

	[Token(Token = "0x60012E9")]
	[Address(RVA = "0xA42C58", Offset = "0xA42C58", VA = "0xA42C58")]
	public void ResetSymbol()
	{
	}
}
