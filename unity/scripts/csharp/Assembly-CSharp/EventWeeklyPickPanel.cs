using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;
using _DDI.Animation;

[Token(Token = "0x2000422")]
public class EventWeeklyPickPanel : BaseTemplatePanel
{
	[Token(Token = "0x2000D12")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A728", Offset = "0x83A728")]
	private sealed class _003CLaunchPicker_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004166")]
		[FieldOffset(Offset = "0x10")]
		internal long oldBalance;

		[Token(Token = "0x4004167")]
		[FieldOffset(Offset = "0x18")]
		internal int nbPicks;

		[Token(Token = "0x4004168")]
		[FieldOffset(Offset = "0x20")]
		internal List<long> rewards;

		[Token(Token = "0x4004169")]
		[FieldOffset(Offset = "0x28")]
		internal bool success;

		[Token(Token = "0x400416A")]
		[FieldOffset(Offset = "0x2C")]
		internal int totalCycles;

		[Token(Token = "0x400416B")]
		[FieldOffset(Offset = "0x30")]
		internal MilestoneEventPickUI[] _0024locvar0;

		[Token(Token = "0x400416C")]
		[FieldOffset(Offset = "0x38")]
		internal int _0024locvar1;

		[Token(Token = "0x400416D")]
		[FieldOffset(Offset = "0x3C")]
		internal bool hasNextGroup;

		[Token(Token = "0x400416E")]
		[FieldOffset(Offset = "0x40")]
		internal EventWeeklyPickPanel _0024this;

		[Token(Token = "0x400416F")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4004170")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4004171")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000C5B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005577")]
			[Address(RVA = "0x9F9E6C", Offset = "0x9F9E6C", VA = "0x9F9E6C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C5C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005578")]
			[Address(RVA = "0x9F9E74", Offset = "0x9F9E74", VA = "0x9F9E74", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005575")]
		[Address(RVA = "0x9F8E94", Offset = "0x9F8E94", VA = "0x9F8E94")]
		[DebuggerHidden]
		public _003CLaunchPicker_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005576")]
		[Address(RVA = "0x9F93C8", Offset = "0x9F93C8", VA = "0x9F93C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005579")]
		[Address(RVA = "0x9F9E7C", Offset = "0x9F9E7C", VA = "0x9F9E7C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600557A")]
		[Address(RVA = "0x9F9E90", Offset = "0x9F9E90", VA = "0x9F9E90", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40018B7")]
	[FieldOffset(Offset = "0xC8")]
	public Button CloseButton;

	[Token(Token = "0x40018B8")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Text _totalAmountText;

	[Token(Token = "0x40018B9")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Text _picksText;

	[Token(Token = "0x40018BA")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private MilestoneEventPickerInstructionsUI _pickerInstructions;

	[Token(Token = "0x40018BB")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private MilestoneEventPickUI[] _picks;

	[Token(Token = "0x40018BC")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private string _inTriggerName;

	[Token(Token = "0x40018BD")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private string _outTriggerName;

	[Token(Token = "0x40018BE")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private string _instOutTriggerName;

	[Token(Token = "0x40018BF")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private string _nextGroupTriggerName;

	[Token(Token = "0x40018C0")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private string _nextGroupOutTriggerName;

	[Token(Token = "0x40018C1")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private string _pickParameterName;

	[Token(Token = "0x40018C2")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private string _inStateName;

	[Token(Token = "0x40018C3")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private string _hiddenStateName;

	[Token(Token = "0x40018C4")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private string _hiddenSoundName;

	[Token(Token = "0x40018C5")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private string _picksLocalizationKey;

	[Token(Token = "0x40018C6")]
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	private UICounter _counter;

	[Token(Token = "0x40018C7")]
	[FieldOffset(Offset = "0x148")]
	[SerializeField]
	private Text _balance;

	[Token(Token = "0x40018C8")]
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	private UICounter _counterBalance;

	[Token(Token = "0x40018C9")]
	[FieldOffset(Offset = "0x158")]
	private int _picksLeft;

	[Token(Token = "0x40018CA")]
	[FieldOffset(Offset = "0x15C")]
	private int _totalPicks;

	[Token(Token = "0x40018CB")]
	[FieldOffset(Offset = "0x160")]
	private long _totalWon;

	[Token(Token = "0x40018CC")]
	[FieldOffset(Offset = "0x168")]
	private long _oldBalance;

	[Token(Token = "0x40018CD")]
	[FieldOffset(Offset = "0x170")]
	private bool _waitForContinue;

	[Token(Token = "0x40018CE")]
	[FieldOffset(Offset = "0x178")]
	private Animator _animator;

	[Token(Token = "0x40018CF")]
	[FieldOffset(Offset = "0x180")]
	private List<long> _rewards;

	[Token(Token = "0x40018D0")]
	[FieldOffset(Offset = "0x188")]
	private bool _isMilestoneExpired;

	[Token(Token = "0x60019A4")]
	[Address(RVA = "0x9F8A5C", Offset = "0x9F8A5C", VA = "0x9F8A5C")]
	public EventWeeklyPickPanel()
	{
	}

	[Token(Token = "0x60019A5")]
	[Address(RVA = "0x9F8B44", Offset = "0x9F8B44", VA = "0x9F8B44", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60019A6")]
	[Address(RVA = "0x9F8C30", Offset = "0x9F8C30", VA = "0x9F8C30", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60019A7")]
	[Address(RVA = "0x9F8D78", Offset = "0x9F8D78", VA = "0x9F8D78")]
	private void OnMilestoneExpired()
	{
	}

	[Token(Token = "0x60019A8")]
	[Address(RVA = "0x9F8D84", Offset = "0x9F8D84", VA = "0x9F8D84", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x60019A9")]
	[Address(RVA = "0x9F8D8C", Offset = "0x9F8D8C", VA = "0x9F8D8C")]
	[DebuggerHidden]
	public IEnumerator LaunchPicker(int totalCycles, int nbPicks, bool success, bool hasNextGroup, List<long> rewards, long oldBalance)
	{
		return null;
	}

	[Token(Token = "0x60019AA")]
	[Address(RVA = "0x9F8E9C", Offset = "0x9F8E9C", VA = "0x9F8E9C")]
	public void OnContinueClicked()
	{
	}

	[Token(Token = "0x60019AB")]
	[Address(RVA = "0x9F8EA4", Offset = "0x9F8EA4", VA = "0x9F8EA4")]
	private void UpdateBalance(long oldBalance, long newBalance, bool animation)
	{
	}

	[Token(Token = "0x60019AC")]
	[Address(RVA = "0x9F8FF4", Offset = "0x9F8FF4", VA = "0x9F8FF4")]
	public void OnRewardPicked(MilestoneEventPickUI pickUI)
	{
	}
}
