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

[Token(Token = "0x20002A8")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82CF94", Offset = "0x82CF94")]
public class PickerStage : BasePickerStage
{
	[Token(Token = "0x20002A9")]
	private enum PickType
	{
		[Token(Token = "0x4000FCA")]
		Advance,
		[Token(Token = "0x4000FCB")]
		Credits,
		[Token(Token = "0x4000FCC")]
		Multiplier,
		[Token(Token = "0x4000FCD")]
		SpecialPick
	}

	[Token(Token = "0x2000BD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D078", Offset = "0x82D078")]
	private sealed class _003CProcessStageFlow_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B43")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SlotMachine slotMachine;

		[Token(Token = "0x4003B44")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string mainSectionName;

		[Token(Token = "0x4003B45")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal string spSectionName;

		[Token(Token = "0x4003B46")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal PickerOutcome outcome;

		[Token(Token = "0x4003B47")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal MultiStageSettings settings;

		[Token(Token = "0x4003B48")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal GameObject[] _0024locvar0;

		[Token(Token = "0x4003B49")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal int _0024locvar1;

		[Token(Token = "0x4003B4A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal GameObject[] _0024locvar2;

		[Token(Token = "0x4003B4B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal int _0024locvar3;

		[Token(Token = "0x4003B4C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal PickerStage _0024this;

		[Token(Token = "0x4003B4D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003B4E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B4F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000ACB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FB3")]
			[Address(RVA = "0x18765AC", Offset = "0x18765AC", VA = "0x18765AC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ACC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FB4")]
			[Address(RVA = "0x18765B4", Offset = "0x18765B4", VA = "0x18765B4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FB1")]
		[Address(RVA = "0x187470C", Offset = "0x187470C", VA = "0x187470C")]
		[DebuggerHidden]
		public _003CProcessStageFlow_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004FB2")]
		[Address(RVA = "0x1875B2C", Offset = "0x1875B2C", VA = "0x1875B2C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FB5")]
		[Address(RVA = "0x18765BC", Offset = "0x18765BC", VA = "0x18765BC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FB6")]
		[Address(RVA = "0x18765D0", Offset = "0x18765D0", VA = "0x18765D0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000FA6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public UnityEvent OnBonusStageStart;

	[Token(Token = "0x4000FA7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	public UnityEvent OnAdvancePicked;

	[Token(Token = "0x4000FA8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	public SchedulerEvent OnStageStartAnim;

	[Token(Token = "0x4000FA9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	public UnityEvent OnFirstPick;

	[Token(Token = "0x4000FAA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	public UnityEvent OnGoodPick;

	[Token(Token = "0x4000FAB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	public UnityEvent OnIdle;

	[Token(Token = "0x4000FAC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private DateTime _idleTimeStamp;

	[Token(Token = "0x4000FAD")]
	private const int _kIdleTime = 5;

	[Token(Token = "0x4000FAE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _stageDescription;

	[Token(Token = "0x4000FAF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[SerializeField]
	private float _playVOChance;

	[Token(Token = "0x4000FB0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	[SerializeField]
	private string _pickedAnimBoolName;

	[Token(Token = "0x4000FB1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	public GameObject[] Buttons;

	[Token(Token = "0x4000FB2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private float _preRevealDelay;

	[Token(Token = "0x4000FB3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
	[SerializeField]
	private float _postRevealDelay;

	[Token(Token = "0x4000FB4")]
	private const string _kAdvanceToken = "Avd";

	[Token(Token = "0x4000FB5")]
	private const string _kSpecialPickToken = "SP";

	[Token(Token = "0x4000FB6")]
	private const string _kCreditsToken = "cred";

	[Token(Token = "0x4000FB7")]
	private const string _kDoubleMultiplierToken = "2x";

	[Token(Token = "0x4000FB8")]
	private const string _kTripleMultiplierToken = "3x";

	[Token(Token = "0x4000FB9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	private int _specialPicksRemaining;

	[Token(Token = "0x4000FBA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
	private int _remainingPicks;

	[Token(Token = "0x4000FBB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	private int _totalPicks;

	[Token(Token = "0x4000FBC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	private double _bet;

	[Token(Token = "0x4000FBD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	private bool _shouldPickAdvance;

	[Token(Token = "0x4000FBE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC1")]
	private bool _autoPlay;

	[Token(Token = "0x4000FBF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000FC0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	private PickPaytableSection _mainSection;

	[Token(Token = "0x4000FC1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	private PickPaytableSection _specialPickSection;

	[Token(Token = "0x4000FC2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	private PickerOutcome _outcome;

	[Token(Token = "0x4000FC3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	private HashSet<Button> _remainingButtons;

	[Token(Token = "0x4000FC4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
	private List<uint> _alreadyPicked;

	[Token(Token = "0x4000FC5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	private List<Pick> _specialPicks;

	[Token(Token = "0x4000FC6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
	private BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000FC7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	private bool _processingButton;

	[Token(Token = "0x4000FC8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D048", Offset = "0x82D048")]
	private static Comparison<Pick> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170001CD")]
	private int CurrentPickIndex
	{
		[Token(Token = "0x6001090")]
		[Address(RVA = "0x187437C", Offset = "0x187437C", VA = "0x187437C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600108F")]
	[Address(RVA = "0x1874298", Offset = "0x1874298", VA = "0x1874298")]
	public PickerStage()
	{
	}

	[Token(Token = "0x6001091")]
	[Address(RVA = "0x1874388", Offset = "0x1874388", VA = "0x1874388", Slot = "4")]
	public override void SetupButtons()
	{
	}

	[Token(Token = "0x6001092")]
	[Address(RVA = "0x1874628", Offset = "0x1874628", VA = "0x1874628", Slot = "5")]
	[DebuggerHidden]
	public override IEnumerator ProcessStageFlow(SlotMachine slotMachine, string mainSectionName, string spSectionName, MultiStageSettings settings, PickerOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001093")]
	[Address(RVA = "0x1874714", Offset = "0x1874714", VA = "0x1874714")]
	private void OnButtonPressed(Button button)
	{
	}

	[Token(Token = "0x6001094")]
	[Address(RVA = "0x1874FE0", Offset = "0x1874FE0", VA = "0x1874FE0")]
	private Pick DoPickInMainSection([Optional] string[] refusedTokens)
	{
		return null;
	}

	[Token(Token = "0x6001095")]
	[Address(RVA = "0x1875130", Offset = "0x1875130", VA = "0x1875130")]
	private void ProcessSpecialPicks()
	{
	}

	[Token(Token = "0x6001096")]
	[Address(RVA = "0x1874970", Offset = "0x1874970", VA = "0x1874970")]
	private void ProcessPickOnButton(Pick pick, Button button)
	{
	}

	[Token(Token = "0x6001097")]
	[Address(RVA = "0x18754CC", Offset = "0x18754CC", VA = "0x18754CC")]
	private PickType GetPickType(Pick pick)
	{
		return default;
	}

	[Token(Token = "0x6001098")]
	[Address(RVA = "0x1875600", Offset = "0x1875600", VA = "0x1875600")]
	private long GetPickValue(Pick pick)
	{
		return default;
	}

	[Token(Token = "0x6001099")]
	[Address(RVA = "0x1875718", Offset = "0x1875718", VA = "0x1875718")]
	private void RevealPickValue(Text label, PickType pickType, long winValue = 0L)
	{
	}

	[Token(Token = "0x600109A")]
	[Address(RVA = "0x18759B4", Offset = "0x18759B4", VA = "0x18759B4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82D068", Offset = "0x82D068")]
	private static int _003CProcessSpecialPicks_003Em__0(Pick a, Pick b)
	{
		return default;
	}
}
