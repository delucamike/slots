using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000477")]
public class TournamentRulesPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000D61")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83E330", Offset = "0x83E330")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40042D6")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentRulesPopupPanel _0024this;

		[Token(Token = "0x40042D7")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40042D8")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40042D9")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CD9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005721")]
			[Address(RVA = "0xB00834", Offset = "0xB00834", VA = "0xB00834", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CDA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005722")]
			[Address(RVA = "0xB0083C", Offset = "0xB0083C", VA = "0xB0083C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600571F")]
		[Address(RVA = "0xB0049C", Offset = "0xB0049C", VA = "0xB0049C")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005720")]
		[Address(RVA = "0xB0069C", Offset = "0xB0069C", VA = "0xB0069C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005723")]
		[Address(RVA = "0xB00844", Offset = "0xB00844", VA = "0xB00844", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005724")]
		[Address(RVA = "0xB00858", Offset = "0xB00858", VA = "0xB00858", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001B58")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Text _descriptionText;

	[Token(Token = "0x4001B59")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Text _tournamentTimer;

	[Token(Token = "0x4001B5A")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[ReadOnly]
	private string _outroTriggerName;

	[Token(Token = "0x4001B5B")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[ReadOnly]
	private string _endStateName;

	[Token(Token = "0x4001B5C")]
	private const string _kDescriptionTextLocKey = "Tournament_Rules_desc";

	[Token(Token = "0x4001B5D")]
	private const string _kOfflineDescriptionKey = "Tournament_Rules_Offline_desc";

	[Token(Token = "0x4001B5E")]
	private const float _kDelayBetweenTimerUpdates = 1f;

	[Token(Token = "0x4001B5F")]
	[FieldOffset(Offset = "0xE8")]
	private Animator _animator;

	[Token(Token = "0x4001B60")]
	[FieldOffset(Offset = "0xF0")]
	private DateTime _currentCycleEnd;

	[Token(Token = "0x4001B61")]
	[FieldOffset(Offset = "0x100")]
	private float _elapsedTime;

	[Token(Token = "0x4001B62")]
	[FieldOffset(Offset = "0x108")]
	private TimeSpan _timeRemaining;

	[Token(Token = "0x4001B63")]
	[FieldOffset(Offset = "0x110")]
	private bool _isOffline;

	[Token(Token = "0x6001C2C")]
	[Address(RVA = "0xAFEB30", Offset = "0xAFEB30", VA = "0xAFEB30")]
	public TournamentRulesPopupPanel()
	{
	}

	[Token(Token = "0x6001C2D")]
	[Address(RVA = "0xAFEB98", Offset = "0xAFEB98", VA = "0xAFEB98", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001C2E")]
	[Address(RVA = "0xAFEBFC", Offset = "0xAFEBFC", VA = "0xAFEBFC", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001C2F")]
	[Address(RVA = "0xB001DC", Offset = "0xB001DC", VA = "0xB001DC", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDefObj)
	{
	}

	[Token(Token = "0x6001C30")]
	[Address(RVA = "0xB001E0", Offset = "0xB001E0", VA = "0xB001E0")]
	private void Update()
	{
	}

	[Token(Token = "0x6001C31")]
	[Address(RVA = "0xB00354", Offset = "0xB00354", VA = "0xB00354", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001C32")]
	[Address(RVA = "0xB0036C", Offset = "0xB0036C", VA = "0xB0036C")]
	public void Close()
	{
	}

	[Token(Token = "0x6001C33")]
	[Address(RVA = "0xB00430", Offset = "0xB00430", VA = "0xB00430")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x6001C34")]
	[Address(RVA = "0xB000B8", Offset = "0xB000B8", VA = "0xB000B8")]
	private TimeSpan GetTimeLeft()
	{
		return default;
	}
}
