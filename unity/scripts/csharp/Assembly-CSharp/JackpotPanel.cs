using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using _DDI.Animation;

[Token(Token = "0x2000435")]
public class JackpotPanel : BaseTemplatePanel, IPointerClickHandler, IEventSystemHandler
{
	[Token(Token = "0x2000D23")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B2C0", Offset = "0x83B2C0")]
	private sealed class _003CLaunchJackpot_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041AA")]
		[FieldOffset(Offset = "0x10")]
		internal long amount;

		[Token(Token = "0x40041AB")]
		[FieldOffset(Offset = "0x18")]
		internal JackpotPanel _0024this;

		[Token(Token = "0x40041AC")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40041AD")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40041AE")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C71")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055C5")]
			[Address(RVA = "0x906E2C", Offset = "0x906E2C", VA = "0x906E2C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C72")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055C6")]
			[Address(RVA = "0x906E34", Offset = "0x906E34", VA = "0x906E34", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055C3")]
		[Address(RVA = "0x906C4C", Offset = "0x906C4C", VA = "0x906C4C")]
		[DebuggerHidden]
		public _003CLaunchJackpot_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055C4")]
		[Address(RVA = "0x906CF4", Offset = "0x906CF4", VA = "0x906CF4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055C7")]
		[Address(RVA = "0x906E3C", Offset = "0x906E3C", VA = "0x906E3C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055C8")]
		[Address(RVA = "0x906E50", Offset = "0x906E50", VA = "0x906E50", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60055C9")]
		[Address(RVA = "0x906EB4", Offset = "0x906EB4", VA = "0x906EB4")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001946")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private UICounter _counter;

	[Token(Token = "0x4001947")]
	[FieldOffset(Offset = "0xD0")]
	private Animator _animator;

	[Token(Token = "0x4001948")]
	[FieldOffset(Offset = "0xD8")]
	private bool _continue;

	[Token(Token = "0x6001A27")]
	[Address(RVA = "0x906B50", Offset = "0x906B50", VA = "0x906B50")]
	public JackpotPanel()
	{
	}

	[Token(Token = "0x6001A28")]
	[Address(RVA = "0x906B58", Offset = "0x906B58", VA = "0x906B58", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001A29")]
	[Address(RVA = "0x906BB8", Offset = "0x906BB8", VA = "0x906BB8", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001A2A")]
	[Address(RVA = "0x906BC0", Offset = "0x906BC0", VA = "0x906BC0")]
	[DebuggerHidden]
	public IEnumerator LaunchJackpot(long amount)
	{
		return null;
	}

	[Token(Token = "0x6001A2B")]
	[Address(RVA = "0x906C54", Offset = "0x906C54", VA = "0x906C54")]
	public void OnPressContinue()
	{
	}

	[Token(Token = "0x6001A2C")]
	[Address(RVA = "0x906C60", Offset = "0x906C60", VA = "0x906C60", Slot = "20")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}
}
