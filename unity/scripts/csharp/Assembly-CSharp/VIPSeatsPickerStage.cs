using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20002B8")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82DF08", Offset = "0x82DF08")]
public class VIPSeatsPickerStage : BasePickerStage
{
	[Token(Token = "0x2000BF0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E084", Offset = "0x82E084")]
	private sealed class _003CProcessStageFlow_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BDF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SlotMachine slotMachine;

		[Token(Token = "0x4003BE0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string mainSectionName;

		[Token(Token = "0x4003BE1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal string spSectionName;

		[Token(Token = "0x4003BE2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal PickerOutcome outcome;

		[Token(Token = "0x4003BE3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal MultiStageSettings settings;

		[Token(Token = "0x4003BE4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal GameObject[] _0024locvar0;

		[Token(Token = "0x4003BE5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal int _0024locvar1;

		[Token(Token = "0x4003BE6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal VIPSeatsPickerStage _0024this;

		[Token(Token = "0x4003BE7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003BE8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BE9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000AED")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005027")]
			[Address(RVA = "0x9D7624", Offset = "0x9D7624", VA = "0x9D7624", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AEE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005028")]
			[Address(RVA = "0x9D762C", Offset = "0x9D762C", VA = "0x9D762C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005025")]
		[Address(RVA = "0x9D654C", Offset = "0x9D654C", VA = "0x9D654C")]
		[DebuggerHidden]
		public _003CProcessStageFlow_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005026")]
		[Address(RVA = "0x9D6F28", Offset = "0x9D6F28", VA = "0x9D6F28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005029")]
		[Address(RVA = "0x9D7634", Offset = "0x9D7634", VA = "0x9D7634", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600502A")]
		[Address(RVA = "0x9D7648", Offset = "0x9D7648", VA = "0x9D7648", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400104A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82DF6C", Offset = "0x82DF6C")]
	public UnityEvent OnBonusStageStart;

	[Token(Token = "0x400104B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	public SchedulerEvent OnStageStartAnim;

	[Token(Token = "0x400104C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	public UnityEvent OnFirstPick;

	[Token(Token = "0x400104D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	public UnityEvent OnGoodPick;

	[Token(Token = "0x400104E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	public UnityEvent OnFinalPick;

	[Token(Token = "0x400104F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	public UnityEvent OnPooperPick;

	[Token(Token = "0x4001050")]
	private const int _kIdleTime = 5;

	[Token(Token = "0x4001051")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private DateTime _idleTimeStamp;

	[Token(Token = "0x4001052")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	public UnityEvent OnIdle;

	[Token(Token = "0x4001053")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	public GameObject[] Buttons;

	[Token(Token = "0x4001054")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4001055")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	[SerializeField]
	private string _pooperBoolName;

	[Token(Token = "0x4001056")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private float _playVOChance;

	[Token(Token = "0x4001057")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
	[SerializeField]
	private float _preRevealDelay;

	[Token(Token = "0x4001058")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private float _postRevealDelay;

	[Token(Token = "0x4001059")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82DFCC", Offset = "0x82DFCC")]
	[ReadOnly]
	private string _collectLocalizationKey;

	[Token(Token = "0x400105A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	[ReadOnly]
	private string _collectAll;

	[Token(Token = "0x400105B")]
	private const string _kPickTypeAll = "ALL";

	[Token(Token = "0x400105C")]
	private const string _kPickTypePay = "Pay";

	[Token(Token = "0x400105D")]
	private const string _kPickTypeCollect = "COLLECT";

	[Token(Token = "0x400105E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E028", Offset = "0x82E028")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82E028", Offset = "0x82E028")]
	private Action m_OnPickDone;

	[Token(Token = "0x400105F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001060")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	private PickPaytableSection _mainSection;

	[Token(Token = "0x4001061")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	private PickPaytableSection _paySection;

	[Token(Token = "0x4001062")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	private PickerOutcome _outcome;

	[Token(Token = "0x4001063")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	private List<uint> _alreadyPicked;

	[Token(Token = "0x4001064")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
	private HashSet<Button> _remainingButtons;

	[Token(Token = "0x4001065")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	private bool _isPicking;

	[Token(Token = "0x4001066")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF9")]
	private bool _autoPlay;

	[Token(Token = "0x4001067")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xFA")]
	private bool _pickAll;

	[Token(Token = "0x4001068")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
	private double _bet;

	[Token(Token = "0x4001069")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x1400008C")]
	public event Action OnPickDone
	{
		[Token(Token = "0x60010DF")]
		[Address(RVA = "0x9D5CE8", Offset = "0x9D5CE8", VA = "0x9D5CE8")]
		add
		{
		}
		[Token(Token = "0x60010E0")]
		[Address(RVA = "0x9D5DD0", Offset = "0x9D5DD0", VA = "0x9D5DD0")]
		remove
		{
		}
	}

	[Token(Token = "0x60010DE")]
	[Address(RVA = "0x9D5F40", Offset = "0x9D5F40", VA = "0x9D5F40")]
	public VIPSeatsPickerStage()
	{
	}

	[Token(Token = "0x60010E1")]
	[Address(RVA = "0x9D6020", Offset = "0x9D6020", VA = "0x9D6020", Slot = "4")]
	public override void SetupButtons()
	{
	}

	[Token(Token = "0x60010E2")]
	[Address(RVA = "0x9D6468", Offset = "0x9D6468", VA = "0x9D6468", Slot = "5")]
	[DebuggerHidden]
	public override IEnumerator ProcessStageFlow(SlotMachine slotMachine, string mainSectionName, string spSectionName, MultiStageSettings settings, PickerOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60010E3")]
	[Address(RVA = "0x9D6554", Offset = "0x9D6554", VA = "0x9D6554")]
	private void OnButtonPressed(Button button)
	{
	}

	[Token(Token = "0x60010E4")]
	[Address(RVA = "0x9D65F8", Offset = "0x9D65F8", VA = "0x9D65F8")]
	private Pick DoPickInMainSection([Optional] string[] refusedTokens)
	{
		return null;
	}

	[Token(Token = "0x60010E5")]
	[Address(RVA = "0x9D6748", Offset = "0x9D6748", VA = "0x9D6748")]
	private void ProcessPickOnButton(Pick pick, Button button, bool pickedByPlayer)
	{
	}

	[Token(Token = "0x60010E6")]
	[Address(RVA = "0x9D6E54", Offset = "0x9D6E54", VA = "0x9D6E54")]
	private void ProcessRemainingPicks()
	{
	}
}
