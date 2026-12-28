using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x20003C7")]
public class ClickOutsideClose : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Token(Token = "0x2000CD2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837450", Offset = "0x837450")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004012")]
		[FieldOffset(Offset = "0x10")]
		internal string AnimStateName;

		[Token(Token = "0x4004013")]
		[FieldOffset(Offset = "0x18")]
		internal ClickOutsideClose _0024this;

		[Token(Token = "0x4004014")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004015")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004016")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C09")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005448")]
			[Address(RVA = "0xA72180", Offset = "0xA72180", VA = "0xA72180", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C0A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005449")]
			[Address(RVA = "0xA72188", Offset = "0xA72188", VA = "0xA72188", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005446")]
		[Address(RVA = "0xA7204C", Offset = "0xA7204C", VA = "0xA7204C")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005447")]
		[Address(RVA = "0xA72068", Offset = "0xA72068", VA = "0xA72068", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600544A")]
		[Address(RVA = "0xA72190", Offset = "0xA72190", VA = "0xA72190", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600544B")]
		[Address(RVA = "0xA721A4", Offset = "0xA721A4", VA = "0xA721A4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001682")]
	[FieldOffset(Offset = "0x18")]
	private SimpleRoutine _routine;

	[Token(Token = "0x4001683")]
	[FieldOffset(Offset = "0x20")]
	public string AnimStateName;

	[Token(Token = "0x4001684")]
	[FieldOffset(Offset = "0x28")]
	public string AnimationTrigger;

	[Token(Token = "0x4001685")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x8373B8", Offset = "0x8373B8")]
	[SerializeField]
	public Animator AnimatorObject;

	[Token(Token = "0x4001686")]
	[FieldOffset(Offset = "0x38")]
	public BasePanel Panel;

	[Token(Token = "0x4001687")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837404", Offset = "0x837404")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x837404", Offset = "0x837404")]
	private Action m_OnClose;

	[Token(Token = "0x140000A9")]
	public event Action OnClose
	{
		[Token(Token = "0x60017DA")]
		[Address(RVA = "0xA71AE4", Offset = "0xA71AE4", VA = "0xA71AE4")]
		add
		{
		}
		[Token(Token = "0x60017DB")]
		[Address(RVA = "0xA71BCC", Offset = "0xA71BCC", VA = "0xA71BCC")]
		remove
		{
		}
	}

	[Token(Token = "0x60017D9")]
	[Address(RVA = "0xA71ADC", Offset = "0xA71ADC", VA = "0xA71ADC")]
	public ClickOutsideClose()
	{
	}

	[Token(Token = "0x60017DC")]
	[Address(RVA = "0xA71CB4", Offset = "0xA71CB4", VA = "0xA71CB4", Slot = "4")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[Token(Token = "0x60017DD")]
	[Address(RVA = "0xA71CB8", Offset = "0xA71CB8", VA = "0xA71CB8")]
	public void Close()
	{
	}

	[Token(Token = "0x60017DE")]
	[Address(RVA = "0xA71FC0", Offset = "0xA71FC0", VA = "0xA71FC0")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel(string AnimStateName)
	{
		return null;
	}

	[Token(Token = "0x60017DF")]
	[Address(RVA = "0xA72054", Offset = "0xA72054", VA = "0xA72054")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60017E0")]
	[Address(RVA = "0xA71E04", Offset = "0xA71E04", VA = "0xA71E04")]
	private void DeleteOrHide()
	{
	}
}
