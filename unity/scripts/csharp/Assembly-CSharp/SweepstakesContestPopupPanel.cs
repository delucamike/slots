using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000470")]
public class SweepstakesContestPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000471")]
	private enum Status
	{
		[Token(Token = "0x4001ADD")]
		ShowingFacebookLogin,
		[Token(Token = "0x4001ADE")]
		ShowingEnterNow,
		[Token(Token = "0x4001ADF")]
		ShowingThankYou
	}

	[Token(Token = "0x2000D52")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D618", Offset = "0x83D618")]
	private sealed class _003CWaitForAnimAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004291")]
		[FieldOffset(Offset = "0x10")]
		internal SweepstakesContestPopupPanel _0024this;

		[Token(Token = "0x4004292")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004293")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004294")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CBD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056C3")]
			[Address(RVA = "0xA460D0", Offset = "0xA460D0", VA = "0xA460D0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CBE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056C4")]
			[Address(RVA = "0xA460D8", Offset = "0xA460D8", VA = "0xA460D8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056C1")]
		[Address(RVA = "0xA45EE8", Offset = "0xA45EE8", VA = "0xA45EE8")]
		[DebuggerHidden]
		public _003CWaitForAnimAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60056C2")]
		[Address(RVA = "0xA45EF4", Offset = "0xA45EF4", VA = "0xA45EF4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056C5")]
		[Address(RVA = "0xA460E0", Offset = "0xA460E0", VA = "0xA460E0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056C6")]
		[Address(RVA = "0xA460F4", Offset = "0xA460F4", VA = "0xA460F4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001AD0")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private string _facebookGroupTrigger;

	[Token(Token = "0x4001AD1")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private string _enterNowGroupTrigger;

	[Token(Token = "0x4001AD2")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private string _thankYouGroupTrigger;

	[Token(Token = "0x4001AD3")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private string _outTrigger;

	[Token(Token = "0x4001AD4")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private string _endState;

	[Token(Token = "0x4001AD5")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private GameObject _facebookGroup;

	[Token(Token = "0x4001AD6")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private GameObject _enterNowGroup;

	[Token(Token = "0x4001AD7")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private GameObject _thankYouGroup;

	[Token(Token = "0x4001AD8")]
	[FieldOffset(Offset = "0x108")]
	private bool _isLoggingIn;

	[Token(Token = "0x4001AD9")]
	[FieldOffset(Offset = "0x10C")]
	private Status _status;

	[Token(Token = "0x4001ADA")]
	[FieldOffset(Offset = "0x110")]
	private Animator _animator;

	[Token(Token = "0x4001ADB")]
	[FieldOffset(Offset = "0x118")]
	private SimpleRoutine _closeRoutine;

	[Token(Token = "0x6001BBD")]
	[Address(RVA = "0xA45640", Offset = "0xA45640", VA = "0xA45640")]
	public SweepstakesContestPopupPanel()
	{
	}

	[Token(Token = "0x6001BBE")]
	[Address(RVA = "0xA456D8", Offset = "0xA456D8", VA = "0xA456D8", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001BBF")]
	[Address(RVA = "0xA4573C", Offset = "0xA4573C", VA = "0xA4573C", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001BC0")]
	[Address(RVA = "0xA45B48", Offset = "0xA45B48", VA = "0xA45B48", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001BC1")]
	[Address(RVA = "0xA45B78", Offset = "0xA45B78", VA = "0xA45B78", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001BC2")]
	[Address(RVA = "0xA45B9C", Offset = "0xA45B9C", VA = "0xA45B9C", Slot = "15")]
	public override void OnCloseClicked()
	{
	}

	[Token(Token = "0x6001BC3")]
	[Address(RVA = "0xA45C98", Offset = "0xA45C98", VA = "0xA45C98", Slot = "7")]
	protected override KeyboardManager.Action GetSpaceKeyboardAction()
	{
		return null;
	}

	[Token(Token = "0x6001BC4")]
	[Address(RVA = "0xA45D40", Offset = "0xA45D40", VA = "0xA45D40")]
	private void OnSpaceKeyPressed()
	{
	}

	[Token(Token = "0x6001BC5")]
	[Address(RVA = "0xA45EB8", Offset = "0xA45EB8", VA = "0xA45EB8", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x6001BC6")]
	[Address(RVA = "0xA45E08", Offset = "0xA45E08", VA = "0xA45E08")]
	public void OnParticipateClicked()
	{
	}

	[Token(Token = "0x6001BC7")]
	[Address(RVA = "0xA45D5C", Offset = "0xA45D5C", VA = "0xA45D5C")]
	public void OnFacebookLoginClicked()
	{
	}

	[Token(Token = "0x6001BC8")]
	[Address(RVA = "0xA45EBC", Offset = "0xA45EBC", VA = "0xA45EBC")]
	private void OnLoginComplete(bool success)
	{
	}

	[Token(Token = "0x6001BC9")]
	[Address(RVA = "0xA4591C", Offset = "0xA4591C", VA = "0xA4591C")]
	private void ShowFacebookGroup()
	{
	}

	[Token(Token = "0x6001BCA")]
	[Address(RVA = "0xA45804", Offset = "0xA45804", VA = "0xA45804")]
	private void ShowEnterNowGroup()
	{
	}

	[Token(Token = "0x6001BCB")]
	[Address(RVA = "0xA45A30", Offset = "0xA45A30", VA = "0xA45A30")]
	private void ShowThankYouGroup()
	{
	}

	[Token(Token = "0x6001BCC")]
	[Address(RVA = "0xA45C2C", Offset = "0xA45C2C", VA = "0xA45C2C")]
	[DebuggerHidden]
	private IEnumerator WaitForAnimAndDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x6001BCD")]
	[Address(RVA = "0xA45EF0", Offset = "0xA45EF0", VA = "0xA45EF0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D608", Offset = "0x83D608")]
	private void _003CGetSpaceKeyboardAction_003Em__0()
	{
	}
}
