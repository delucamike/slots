using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000261")]
public class MajorsRaceHandler : MonoBehaviour, IExitSectionHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000262")]
	public class MajorsRaceOutcome : BaseOutcome
	{
		[Token(Token = "0x6000EFB")]
		[Address(RVA = "0x19443A0", Offset = "0x19443A0", VA = "0x19443A0")]
		public MajorsRaceOutcome()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000263")]
	public struct ProgressData
	{
		[Token(Token = "0x4000D9A")]
		[FieldOffset(Offset = "0x0")]
		public int MajorsCountOnWinLine;

		[Token(Token = "0x4000D9B")]
		[FieldOffset(Offset = "0x8")]
		public string ProgressPickPaytableName;
	}

	[Token(Token = "0x2000B82")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829A24", Offset = "0x829A24")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003921")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x4003922")]
		[FieldOffset(Offset = "0x18")]
		internal List<WinOutcomeItem> _003CvalidLinesItems_003E__0;

		[Token(Token = "0x4003923")]
		[FieldOffset(Offset = "0x20")]
		internal List<WinOutcomeItem>.Enumerator _0024locvar0;

		[Token(Token = "0x4003924")]
		[FieldOffset(Offset = "0x38")]
		internal MajorsRaceHandler _0024this;

		[Token(Token = "0x4003925")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003926")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003927")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x4003928")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<WinOutcomeItem> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000A55")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E14")]
			[Address(RVA = "0x1943934", Offset = "0x1943934", VA = "0x1943934", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A56")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E15")]
			[Address(RVA = "0x194393C", Offset = "0x194393C", VA = "0x194393C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E12")]
		[Address(RVA = "0x1942338", Offset = "0x1942338", VA = "0x1942338")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E13")]
		[Address(RVA = "0x1943370", Offset = "0x1943370", VA = "0x1943370", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E16")]
		[Address(RVA = "0x1943944", Offset = "0x1943944", VA = "0x1943944", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E17")]
		[Address(RVA = "0x1943958", Offset = "0x1943958", VA = "0x1943958", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004E18")]
		[Address(RVA = "0x19439BC", Offset = "0x19439BC", VA = "0x19439BC")]
		private static bool _003C_003Em__0(WinOutcomeItem i)
		{
			return default;
		}

		[Token(Token = "0x6004E19")]
		[Address(RVA = "0x1943A0C", Offset = "0x1943A0C", VA = "0x1943A0C")]
		internal bool _003C_003Em__1(string s)
		{
			return default;
		}
	}

	[Token(Token = "0x2000B83")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829A84", Offset = "0x829A84")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003929")]
		[FieldOffset(Offset = "0x10")]
		internal List<string>.Enumerator _0024locvar0;

		[Token(Token = "0x400392A")]
		[FieldOffset(Offset = "0x28")]
		internal string _003Cmajor_003E__1;

		[Token(Token = "0x400392B")]
		[FieldOffset(Offset = "0x30")]
		internal bool _003CendRace_003E__0;

		[Token(Token = "0x400392C")]
		[FieldOffset(Offset = "0x38")]
		internal Dictionary<string, int>.Enumerator _0024locvar1;

		[Token(Token = "0x400392D")]
		[FieldOffset(Offset = "0x58")]
		internal KeyValuePair<string, int> _003Cresult_003E__2;

		[Token(Token = "0x400392E")]
		[FieldOffset(Offset = "0x68")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x400392F")]
		[FieldOffset(Offset = "0x70")]
		internal MajorsRaceHandler _0024this;

		[Token(Token = "0x4003930")]
		[FieldOffset(Offset = "0x78")]
		internal object _0024current;

		[Token(Token = "0x4003931")]
		[FieldOffset(Offset = "0x80")]
		internal bool _0024disposing;

		[Token(Token = "0x4003932")]
		[FieldOffset(Offset = "0x84")]
		internal int _0024PC;

		[Token(Token = "0x17000A57")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E1C")]
			[Address(RVA = "0x194401C", Offset = "0x194401C", VA = "0x194401C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A58")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E1D")]
			[Address(RVA = "0x1944024", Offset = "0x1944024", VA = "0x1944024", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E1A")]
		[Address(RVA = "0x19423CC", Offset = "0x19423CC", VA = "0x19423CC")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004E1B")]
		[Address(RVA = "0x1943B18", Offset = "0x1943B18", VA = "0x1943B18", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E1E")]
		[Address(RVA = "0x194402C", Offset = "0x194402C", VA = "0x194402C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E1F")]
		[Address(RVA = "0x19440DC", Offset = "0x19440DC", VA = "0x19440DC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B84")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829AE4", Offset = "0x829AE4")]
	private sealed class _003CLaunchStartSequence_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003933")]
		[FieldOffset(Offset = "0x10")]
		internal MajorsRaceHandler _0024this;

		[Token(Token = "0x4003934")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003935")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003936")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A59")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E22")]
			[Address(RVA = "0x1944318", Offset = "0x1944318", VA = "0x1944318", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A5A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E23")]
			[Address(RVA = "0x1944320", Offset = "0x1944320", VA = "0x1944320", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E20")]
		[Address(RVA = "0x19424B8", Offset = "0x19424B8", VA = "0x19424B8")]
		[DebuggerHidden]
		public _003CLaunchStartSequence_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004E21")]
		[Address(RVA = "0x1944140", Offset = "0x1944140", VA = "0x1944140", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E24")]
		[Address(RVA = "0x1944328", Offset = "0x1944328", VA = "0x1944328", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E25")]
		[Address(RVA = "0x194433C", Offset = "0x194433C", VA = "0x194433C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B85")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829B44", Offset = "0x829B44")]
	private sealed class _003CGiveReward_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003937")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CplayerFinalPos_003E__0;

		[Token(Token = "0x4003938")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CsectionName_003E__0;

		[Token(Token = "0x4003939")]
		[FieldOffset(Offset = "0x20")]
		internal PickPaytableSection _003Csection_003E__0;

		[Token(Token = "0x400393A")]
		[FieldOffset(Offset = "0x28")]
		internal Pick _003CprizePick_003E__0;

		[Token(Token = "0x400393B")]
		[FieldOffset(Offset = "0x30")]
		internal long _003Creward_003E__0;

		[Token(Token = "0x400393C")]
		[FieldOffset(Offset = "0x38")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x400393D")]
		[FieldOffset(Offset = "0x40")]
		internal MajorsRaceOutcome _003Coutcome_003E__0;

		[Token(Token = "0x400393E")]
		[FieldOffset(Offset = "0x48")]
		internal MajorsRaceHandler _0024this;

		[Token(Token = "0x400393F")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003940")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003941")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000A5B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E28")]
			[Address(RVA = "0x19432E8", Offset = "0x19432E8", VA = "0x19432E8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A5C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E29")]
			[Address(RVA = "0x19432F0", Offset = "0x19432F0", VA = "0x19432F0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E26")]
		[Address(RVA = "0x1942824", Offset = "0x1942824", VA = "0x1942824")]
		[DebuggerHidden]
		public _003CGiveReward_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004E27")]
		[Address(RVA = "0x1942F74", Offset = "0x1942F74", VA = "0x1942F74", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E2A")]
		[Address(RVA = "0x19432F8", Offset = "0x19432F8", VA = "0x19432F8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E2B")]
		[Address(RVA = "0x194330C", Offset = "0x194330C", VA = "0x194330C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D86")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<string> _majorSymbols;

	[Token(Token = "0x4000D87")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _wildSymbol;

	[Token(Token = "0x4000D88")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _trackLengthPaytableSectionName;

	[Token(Token = "0x4000D89")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _symbolsProgressPaytableSectionName;

	[Token(Token = "0x4000D8A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _goldPrizePaytableSectionName;

	[Token(Token = "0x4000D8B")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _silverPrizePaytableSectionName;

	[Token(Token = "0x4000D8C")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _bronzePrizePaytableSectionName;

	[Token(Token = "0x4000D8D")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private ProgressData[] _progressData;

	[Token(Token = "0x4000D8E")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private MajorsRaceController _majorsRaceController;

	[Token(Token = "0x4000D8F")]
	[FieldOffset(Offset = "0x60")]
	private int _trackLength;

	[Token(Token = "0x4000D90")]
	[FieldOffset(Offset = "0x68")]
	private string _chosenContestant;

	[Token(Token = "0x4000D91")]
	[FieldOffset(Offset = "0x70")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000D92")]
	[FieldOffset(Offset = "0x78")]
	private Dictionary<string, int> _raceResults;

	[Token(Token = "0x4000D93")]
	[FieldOffset(Offset = "0x80")]
	private Dictionary<int, int> _symbolsProgress;

	[Token(Token = "0x4000D94")]
	[FieldOffset(Offset = "0x88")]
	private bool _isFirstChoice;

	[Token(Token = "0x4000D95")]
	[FieldOffset(Offset = "0x89")]
	private bool _isStarted;

	[Token(Token = "0x4000D96")]
	[FieldOffset(Offset = "0x90")]
	private string _currentSlotId;

	[Token(Token = "0x4000D97")]
	[FieldOffset(Offset = "0x98")]
	private string _currentRaceSaveId;

	[Token(Token = "0x4000D98")]
	[FieldOffset(Offset = "0xA0")]
	private SerializedMajorsRaceInfos _raceSave;

	[Token(Token = "0x4000D99")]
	[FieldOffset(Offset = "0xA8")]
	private SpinController _spinController;

	[Token(Token = "0x170001A0")]
	public string ChosenMajorSymbol
	{
		[Token(Token = "0x6000EE6")]
		[Address(RVA = "0x19408D4", Offset = "0x19408D4", VA = "0x19408D4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000EE5")]
	[Address(RVA = "0x19414D4", Offset = "0x19414D4", VA = "0x19414D4")]
	public MajorsRaceHandler()
	{
	}

	[Token(Token = "0x6000EE7")]
	[Address(RVA = "0x194157C", Offset = "0x194157C", VA = "0x194157C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000EE8")]
	[Address(RVA = "0x19415F0", Offset = "0x19415F0", VA = "0x19415F0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EE9")]
	[Address(RVA = "0x1941F6C", Offset = "0x1941F6C", VA = "0x1941F6C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000EEA")]
	[Address(RVA = "0x19421A4", Offset = "0x19421A4", VA = "0x19421A4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000EEB")]
	[Address(RVA = "0x19421F8", Offset = "0x19421F8", VA = "0x19421F8", Slot = "4")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000EEC")]
	[Address(RVA = "0x1942254", Offset = "0x1942254", VA = "0x1942254")]
	public void DisableInteraction()
	{
	}

	[Token(Token = "0x6000EED")]
	[Address(RVA = "0x19422AC", Offset = "0x19422AC", VA = "0x19422AC", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000EEE")]
	[Address(RVA = "0x1942340", Offset = "0x1942340", VA = "0x1942340", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000EEF")]
	[Address(RVA = "0x19423D4", Offset = "0x19423D4", VA = "0x19423D4")]
	private void EnableInteraction()
	{
	}

	[Token(Token = "0x6000EF0")]
	[Address(RVA = "0x194244C", Offset = "0x194244C", VA = "0x194244C")]
	[DebuggerHidden]
	public IEnumerator LaunchStartSequence()
	{
		return null;
	}

	[Token(Token = "0x6000EF1")]
	[Address(RVA = "0x19424C0", Offset = "0x19424C0", VA = "0x19424C0")]
	public void OnBetChanged(long totalBet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6000EF2")]
	[Address(RVA = "0x1941C40", Offset = "0x1941C40", VA = "0x1941C40")]
	private void InitializeRace()
	{
	}

	[Token(Token = "0x6000EF3")]
	[Address(RVA = "0x19424D0", Offset = "0x19424D0", VA = "0x19424D0")]
	private void SetupRace(long currentBet)
	{
	}

	[Token(Token = "0x6000EF4")]
	[Address(RVA = "0x1942798", Offset = "0x1942798", VA = "0x1942798")]
	[DebuggerHidden]
	private IEnumerator GiveReward(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000EF5")]
	[Address(RVA = "0x194282C", Offset = "0x194282C", VA = "0x194282C")]
	private int CompareResult(KeyValuePair<string, int> x, KeyValuePair<string, int> y)
	{
		return default;
	}

	[Token(Token = "0x6000EF6")]
	[Address(RVA = "0x19429E4", Offset = "0x19429E4", VA = "0x19429E4")]
	private int GetFinalPosition(string symbol)
	{
		return default;
	}

	[Token(Token = "0x6000EF7")]
	[Address(RVA = "0x1942BB4", Offset = "0x1942BB4", VA = "0x1942BB4")]
	private void RestartRace()
	{
	}

	[Token(Token = "0x6000EF8")]
	[Address(RVA = "0x1942D5C", Offset = "0x1942D5C", VA = "0x1942D5C")]
	private void OnContestantChosen(string majorSymbol)
	{
	}

	[Token(Token = "0x6000EF9")]
	[Address(RVA = "0x1942E70", Offset = "0x1942E70", VA = "0x1942E70")]
	private void OnChangeChoiceAsked()
	{
	}

	[Token(Token = "0x6000EFA")]
	[Address(RVA = "0x1942F6C", Offset = "0x1942F6C", VA = "0x1942F6C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
