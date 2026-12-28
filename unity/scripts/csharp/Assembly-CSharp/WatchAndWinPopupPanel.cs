using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200047D")]
public class WatchAndWinPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000D64")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E708", Offset = "0x83E708")]
	private sealed class _003COnConfigurationClickedCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042E3")]
		[FieldOffset(Offset = "0x10")]
		internal WatchAndWinEventSlotsData.WatchAndWinEventSlotDefinition _003CwinningConfiguration_003E__0;

		[Token(Token = "0x40042E4")]
		[FieldOffset(Offset = "0x18")]
		internal IEnumerator[] _003Croutines_003E__0;

		[Token(Token = "0x40042E5")]
		[FieldOffset(Offset = "0x20")]
		internal SlotDatabase _003CslotDatabase_003E__0;

		[Token(Token = "0x40042E6")]
		[FieldOffset(Offset = "0x28")]
		internal WatchAndWinConfiguration chosenConfiguration;

		[Token(Token = "0x40042E7")]
		[FieldOffset(Offset = "0x30")]
		internal WatchAndWinPopupPanel _0024this;

		[Token(Token = "0x40042E8")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40042E9")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40042EA")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000CDD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600572F")]
			[Address(RVA = "0x9DA710", Offset = "0x9DA710", VA = "0x9DA710", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CDE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005730")]
			[Address(RVA = "0x9DA718", Offset = "0x9DA718", VA = "0x9DA718", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600572D")]
		[Address(RVA = "0x9D9544", Offset = "0x9D9544", VA = "0x9D9544")]
		[DebuggerHidden]
		public _003COnConfigurationClickedCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600572E")]
		[Address(RVA = "0x9DA0F8", Offset = "0x9DA0F8", VA = "0x9DA0F8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005731")]
		[Address(RVA = "0x9DA720", Offset = "0x9DA720", VA = "0x9DA720", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005732")]
		[Address(RVA = "0x9DA734", Offset = "0x9DA734", VA = "0x9DA734", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D65")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E768", Offset = "0x83E768")]
	private sealed class _003COnCloseCoroutine_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042EB")]
		[FieldOffset(Offset = "0x10")]
		internal WatchAndWinPopupPanel _0024this;

		[Token(Token = "0x40042EC")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40042ED")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40042EE")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CDF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005735")]
			[Address(RVA = "0x9DA070", Offset = "0x9DA070", VA = "0x9DA070", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CE0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005736")]
			[Address(RVA = "0x9DA078", Offset = "0x9DA078", VA = "0x9DA078", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005733")]
		[Address(RVA = "0x9D9CE8", Offset = "0x9D9CE8", VA = "0x9D9CE8")]
		[DebuggerHidden]
		public _003COnCloseCoroutine_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005734")]
		[Address(RVA = "0x9D9E50", Offset = "0x9D9E50", VA = "0x9D9E50", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005737")]
		[Address(RVA = "0x9DA080", Offset = "0x9DA080", VA = "0x9DA080", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005738")]
		[Address(RVA = "0x9DA094", Offset = "0x9DA094", VA = "0x9DA094", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001B92")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Text _description;

	[Token(Token = "0x4001B93")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Text _resultTitle;

	[Token(Token = "0x4001B94")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Text _resultDesc;

	[Token(Token = "0x4001B95")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private WatchAndWinConfiguration _answer;

	[Token(Token = "0x4001B96")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Button _finishGameButton;

	[Token(Token = "0x4001B97")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Text _finishGameButtonText;

	[Token(Token = "0x4001B98")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private WatchAndWinConfiguration[] _configurations;

	[Token(Token = "0x4001B99")]
	[FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83E65C", Offset = "0x83E65C")]
	[SerializeField]
	private string _resultTrigger;

	[Token(Token = "0x4001B9A")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private string _finishedEventTrigger;

	[Token(Token = "0x4001B9B")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private string _outTrigger;

	[Token(Token = "0x4001B9C")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private string _endState;

	[Token(Token = "0x4001B9D")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private float _delayAfterResults;

	[Token(Token = "0x4001B9E")]
	private const string _kCongratulationsTitle = "Popup_WatchWin_Congratulations_title";

	[Token(Token = "0x4001B9F")]
	private const string _kCongratulationsDesc = "Popup_WatchWin_Congratulations_desc";

	[Token(Token = "0x4001BA0")]
	private const string _kSorryTitle = "Popup_WatchWin_Sorry_title";

	[Token(Token = "0x4001BA1")]
	private const string _kSorryDesc = "Popup_WatchWin_Sorry_desc";

	[Token(Token = "0x4001BA2")]
	private const string _kEnterNowButton = "btn_enter_now";

	[Token(Token = "0x4001BA3")]
	private const string _kOkButton = "btn_ok";

	[Token(Token = "0x4001BA4")]
	[FieldOffset(Offset = "0x128")]
	private string _participationURL;

	[Token(Token = "0x4001BA5")]
	[FieldOffset(Offset = "0x130")]
	private Animator _animator;

	[Token(Token = "0x6001C4B")]
	[Address(RVA = "0x9D8BEC", Offset = "0x9D8BEC", VA = "0x9D8BEC")]
	public WatchAndWinPopupPanel()
	{
	}

	[Token(Token = "0x6001C4C")]
	[Address(RVA = "0x9D8C7C", Offset = "0x9D8C7C", VA = "0x9D8C7C", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001C4D")]
	[Address(RVA = "0x9D8CE0", Offset = "0x9D8CE0", VA = "0x9D8CE0", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001C4E")]
	[Address(RVA = "0x9D8DA0", Offset = "0x9D8DA0", VA = "0x9D8DA0", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001C4F")]
	[Address(RVA = "0x9D8DC4", Offset = "0x9D8DC4", VA = "0x9D8DC4", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x6001C50")]
	[Address(RVA = "0x9D8FF8", Offset = "0x9D8FF8", VA = "0x9D8FF8")]
	private void ShowGame()
	{
	}

	[Token(Token = "0x6001C51")]
	[Address(RVA = "0x9D9368", Offset = "0x9D9368", VA = "0x9D9368")]
	private void ShowThanksForPlaying()
	{
	}

	[Token(Token = "0x6001C52")]
	[Address(RVA = "0x9D9428", Offset = "0x9D9428", VA = "0x9D9428")]
	public void OnConfigurationClicked(WatchAndWinConfiguration configuration)
	{
	}

	[Token(Token = "0x6001C53")]
	[Address(RVA = "0x9D94B8", Offset = "0x9D94B8", VA = "0x9D94B8")]
	[DebuggerHidden]
	private IEnumerator OnConfigurationClickedCoroutine(WatchAndWinConfiguration chosenConfiguration)
	{
		return null;
	}

	[Token(Token = "0x6001C54")]
	[Address(RVA = "0x9D954C", Offset = "0x9D954C", VA = "0x9D954C")]
	private void ShowResultWon()
	{
	}

	[Token(Token = "0x6001C55")]
	[Address(RVA = "0x9D98A0", Offset = "0x9D98A0", VA = "0x9D98A0")]
	private void ShowResultLost()
	{
	}

	[Token(Token = "0x6001C56")]
	[Address(RVA = "0x9D9BF0", Offset = "0x9D9BF0", VA = "0x9D9BF0", Slot = "15")]
	public override void OnCloseClicked()
	{
	}

	[Token(Token = "0x6001C57")]
	[Address(RVA = "0x9D9C7C", Offset = "0x9D9C7C", VA = "0x9D9C7C")]
	[DebuggerHidden]
	private IEnumerator OnCloseCoroutine()
	{
		return null;
	}

	[Token(Token = "0x6001C58")]
	[Address(RVA = "0x9D9CF0", Offset = "0x9D9CF0", VA = "0x9D9CF0")]
	private void OnParticipateClicked()
	{
	}
}
