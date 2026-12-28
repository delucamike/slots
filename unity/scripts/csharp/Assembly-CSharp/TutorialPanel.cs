using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x200047B")]
public class TutorialPanel : BasePanel<TutorialPanel>
{
	[Token(Token = "0x2000D63")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E58C", Offset = "0x83E58C")]
	private sealed class _003CLaunchTutorial_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042DC")]
		[FieldOffset(Offset = "0x10")]
		internal KeyboardManager.Action _003Caction_003E__0;

		[Token(Token = "0x40042DD")]
		[FieldOffset(Offset = "0x18")]
		internal EventSystem _003CcurrentEventSystem_003E__0;

		[Token(Token = "0x40042DE")]
		[FieldOffset(Offset = "0x20")]
		internal int _003ChashState_003E__0;

		[Token(Token = "0x40042DF")]
		[FieldOffset(Offset = "0x28")]
		internal TutorialPanel _0024this;

		[Token(Token = "0x40042E0")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40042E1")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40042E2")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000CDB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005729")]
			[Address(RVA = "0x8D8F68", Offset = "0x8D8F68", VA = "0x8D8F68", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CDC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600572A")]
			[Address(RVA = "0x8D8F70", Offset = "0x8D8F70", VA = "0x8D8F70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005727")]
		[Address(RVA = "0x8D8AC4", Offset = "0x8D8AC4", VA = "0x8D8AC4")]
		[DebuggerHidden]
		public _003CLaunchTutorial_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005728")]
		[Address(RVA = "0x8D8AD8", Offset = "0x8D8AD8", VA = "0x8D8AD8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600572B")]
		[Address(RVA = "0x8D8F78", Offset = "0x8D8F78", VA = "0x8D8F78", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600572C")]
		[Address(RVA = "0x8D8F8C", Offset = "0x8D8F8C", VA = "0x8D8F8C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001B8B")]
	[FieldOffset(Offset = "0xA8")]
	public GameObject StartingCredits;

	[Token(Token = "0x4001B8C")]
	[FieldOffset(Offset = "0xB0")]
	public Animator StartingCreditsBurst;

	[Token(Token = "0x4001B8D")]
	[FieldOffset(Offset = "0xB8")]
	public string StartingCreditsEndState;

	[Token(Token = "0x4001B8E")]
	[FieldOffset(Offset = "0xC0")]
	public Text StartingCreditsText;

	[Token(Token = "0x4001B8F")]
	[FieldOffset(Offset = "0xC8")]
	public Action OnIntroCompleted;

	[Token(Token = "0x4001B90")]
	private const string _kTutorialStartDescLocalizationKey = "Popup_Tutorial_Start_desc";

	[Token(Token = "0x4001B91")]
	[FieldOffset(Offset = "0xD0")]
	private bool _hasBeenTapped;

	[Token(Token = "0x6001C45")]
	[Address(RVA = "0x8D884C", Offset = "0x8D884C", VA = "0x8D884C")]
	public TutorialPanel()
	{
	}

	[Token(Token = "0x6001C46")]
	[Address(RVA = "0x8D88AC", Offset = "0x8D88AC", VA = "0x8D88AC", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001C47")]
	[Address(RVA = "0x8D7D28", Offset = "0x8D7D28", VA = "0x8D7D28")]
	[DebuggerHidden]
	public IEnumerator LaunchTutorial()
	{
		return null;
	}

	[Token(Token = "0x6001C48")]
	[Address(RVA = "0x8D8ACC", Offset = "0x8D8ACC", VA = "0x8D8ACC")]
	public void CloseStartingCoinsPopup()
	{
	}
}
