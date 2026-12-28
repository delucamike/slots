using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x2000329")]
public class TournamentsManager : ManagerSingleton<TournamentsManager>, IDeltaDNAListener
{
	[Token(Token = "0x200032A")]
	private enum TournamentLeaderboardState
	{
		[Token(Token = "0x40012E1")]
		NoActiveTournaments,
		[Token(Token = "0x40012E2")]
		InCooldown,
		[Token(Token = "0x40012E3")]
		ActiveAndValid,
		[Token(Token = "0x40012E4")]
		ActiveButUserDoesNotQualify
	}

	[Token(Token = "0x2000C69")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8327DC", Offset = "0x8327DC")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E0C")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentsManager _0024this;

		[Token(Token = "0x4003E0D")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003E0E")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E0F")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x4003E10")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000B81")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005251")]
			[Address(RVA = "0x8CE420", Offset = "0x8CE420", VA = "0x8CE420", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B82")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005252")]
			[Address(RVA = "0x8CE428", Offset = "0x8CE428", VA = "0x8CE428", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600524F")]
		[Address(RVA = "0x8CDDE8", Offset = "0x8CDDE8", VA = "0x8CDDE8")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005250")]
		[Address(RVA = "0x8CDDF0", Offset = "0x8CDDF0", VA = "0x8CDDF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005253")]
		[Address(RVA = "0x8CE430", Offset = "0x8CE430", VA = "0x8CE430", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005254")]
		[Address(RVA = "0x8CE444", Offset = "0x8CE444", VA = "0x8CE444", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005255")]
		[Address(RVA = "0x8CE4A8", Offset = "0x8CE4A8", VA = "0x8CE4A8")]
		private static bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6005256")]
		[Address(RVA = "0x8CE5E0", Offset = "0x8CE5E0", VA = "0x8CE5E0")]
		internal bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C6A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83283C", Offset = "0x83283C")]
	private sealed class _003CResetTournaments_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E11")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentsManager _0024this;

		[Token(Token = "0x4003E12")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003E13")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E14")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B83")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005259")]
			[Address(RVA = "0x8CE968", Offset = "0x8CE968", VA = "0x8CE968", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B84")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600525A")]
			[Address(RVA = "0x8CE970", Offset = "0x8CE970", VA = "0x8CE970", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005257")]
		[Address(RVA = "0x8CE610", Offset = "0x8CE610", VA = "0x8CE610")]
		[DebuggerHidden]
		public _003CResetTournaments_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005258")]
		[Address(RVA = "0x8CE618", Offset = "0x8CE618", VA = "0x8CE618", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600525B")]
		[Address(RVA = "0x8CE978", Offset = "0x8CE978", VA = "0x8CE978", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600525C")]
		[Address(RVA = "0x8CE98C", Offset = "0x8CE98C", VA = "0x8CE98C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600525D")]
		[Address(RVA = "0x8CE9F0", Offset = "0x8CE9F0", VA = "0x8CE9F0")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C6B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83289C", Offset = "0x83289C")]
	private sealed class _003CWaitForLeaderboardsThenInitializeTournament_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E15")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CtimeElapsedSinceLeaderboardsRequestSent_003E__0;

		[Token(Token = "0x4003E16")]
		[FieldOffset(Offset = "0x18")]
		internal string eventId;

		[Token(Token = "0x4003E17")]
		[FieldOffset(Offset = "0x20")]
		internal TournamentsManager _0024this;

		[Token(Token = "0x4003E18")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003E19")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E1A")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000B85")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005260")]
			[Address(RVA = "0x8CF5C8", Offset = "0x8CF5C8", VA = "0x8CF5C8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B86")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005261")]
			[Address(RVA = "0x8CF5D0", Offset = "0x8CF5D0", VA = "0x8CF5D0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600525E")]
		[Address(RVA = "0x8CF408", Offset = "0x8CF408", VA = "0x8CF408")]
		[DebuggerHidden]
		public _003CWaitForLeaderboardsThenInitializeTournament_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600525F")]
		[Address(RVA = "0x8CF410", Offset = "0x8CF410", VA = "0x8CF410", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005262")]
		[Address(RVA = "0x8CF5D8", Offset = "0x8CF5D8", VA = "0x8CF5D8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005263")]
		[Address(RVA = "0x8CF5EC", Offset = "0x8CF5EC", VA = "0x8CF5EC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C6F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83292C", Offset = "0x83292C")]
	private sealed class _003CWaitThenShowTournamentHUDIfActive_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E1E")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentsManager _0024this;

		[Token(Token = "0x4003E1F")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003E20")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E21")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B87")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600526C")]
			[Address(RVA = "0x8CFB44", Offset = "0x8CFB44", VA = "0x8CFB44", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B88")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600526D")]
			[Address(RVA = "0x8CFB4C", Offset = "0x8CFB4C", VA = "0x8CFB4C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600526A")]
		[Address(RVA = "0x8CF954", Offset = "0x8CF954", VA = "0x8CF954")]
		[DebuggerHidden]
		public _003CWaitThenShowTournamentHUDIfActive_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x600526B")]
		[Address(RVA = "0x8CF95C", Offset = "0x8CF95C", VA = "0x8CF95C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600526E")]
		[Address(RVA = "0x8CFB54", Offset = "0x8CFB54", VA = "0x8CFB54", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600526F")]
		[Address(RVA = "0x8CFB68", Offset = "0x8CFB68", VA = "0x8CFB68", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C71")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83299C", Offset = "0x83299C")]
	private sealed class _003CWaitForServiceAndRequestEngagment_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E23")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x4003E24")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E25")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x4003E26")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000B89")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005274")]
			[Address(RVA = "0x8CF808", Offset = "0x8CF808", VA = "0x8CF808", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B8A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005275")]
			[Address(RVA = "0x8CF810", Offset = "0x8CF810", VA = "0x8CF810", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005272")]
		[Address(RVA = "0x8CF650", Offset = "0x8CF650", VA = "0x8CF650")]
		[DebuggerHidden]
		public _003CWaitForServiceAndRequestEngagment_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005273")]
		[Address(RVA = "0x8CF658", Offset = "0x8CF658", VA = "0x8CF658", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005276")]
		[Address(RVA = "0x8CF818", Offset = "0x8CF818", VA = "0x8CF818", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005277")]
		[Address(RVA = "0x8CF82C", Offset = "0x8CF82C", VA = "0x8CF82C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005278")]
		[Address(RVA = "0x8CF890", Offset = "0x8CF890", VA = "0x8CF890")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C72")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8329FC", Offset = "0x8329FC")]
	private sealed class _003CWaitForDDNAToUpdateRank_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E27")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CtimeElapsedSinceDDNARequestSent_003E__0;

		[Token(Token = "0x4003E28")]
		[FieldOffset(Offset = "0x18")]
		internal string leaderboardId;

		[Token(Token = "0x4003E29")]
		[FieldOffset(Offset = "0x20")]
		internal int currentPosition;

		[Token(Token = "0x4003E2A")]
		[FieldOffset(Offset = "0x24")]
		internal int numberOfPlayers;

		[Token(Token = "0x4003E2B")]
		[FieldOffset(Offset = "0x28")]
		internal long prizePool;

		[Token(Token = "0x4003E2C")]
		[FieldOffset(Offset = "0x30")]
		internal long score;

		[Token(Token = "0x4003E2D")]
		[FieldOffset(Offset = "0x38")]
		internal bool hasCompleted;

		[Token(Token = "0x4003E2E")]
		[FieldOffset(Offset = "0x40")]
		internal TournamentsManager _0024this;

		[Token(Token = "0x4003E2F")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003E30")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E31")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000B8B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600527B")]
			[Address(RVA = "0x8CF380", Offset = "0x8CF380", VA = "0x8CF380", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B8C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600527C")]
			[Address(RVA = "0x8CF388", Offset = "0x8CF388", VA = "0x8CF388", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005279")]
		[Address(RVA = "0x8CF1C0", Offset = "0x8CF1C0", VA = "0x8CF1C0")]
		[DebuggerHidden]
		public _003CWaitForDDNAToUpdateRank_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x600527A")]
		[Address(RVA = "0x8CF1C8", Offset = "0x8CF1C8", VA = "0x8CF1C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600527D")]
		[Address(RVA = "0x8CF390", Offset = "0x8CF390", VA = "0x8CF390", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600527E")]
		[Address(RVA = "0x8CF3A4", Offset = "0x8CF3A4", VA = "0x8CF3A4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40012B1")]
	[FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle TournamentsLog;

	[Token(Token = "0x40012B2")]
	[FieldOffset(Offset = "0x18")]
	private string _krakenLeaderboardIdCurrentlyPlayingIn;

	[Token(Token = "0x40012B5")]
	[FieldOffset(Offset = "0x28")]
	public Action<long, long> OnScoreAndAmountSpentSent;

	[Token(Token = "0x40012B6")]
	[FieldOffset(Offset = "0x30")]
	public Action<string> OnTournamentKrakenLeaderboardIdChanged;

	[Token(Token = "0x40012B7")]
	[FieldOffset(Offset = "0x38")]
	private TournamentEventsData.TournamentEventDefinition _tournamentEventDefinition;

	[Token(Token = "0x40012B8")]
	[FieldOffset(Offset = "0x78")]
	private TournamentLeaderboardsData.TournamentLeaderboardDefinition _tournamentLeaderboardDefinition;

	[Token(Token = "0x40012B9")]
	[FieldOffset(Offset = "0xB0")]
	private TournamentPositionsData.TournamentPositionDefinition _tournamentPositionDefinition;

	[Token(Token = "0x40012BA")]
	private const string _kDDNAParameters = "parameters";

	[Token(Token = "0x40012BB")]
	private const float _kDDNATimeOutInSeconds = 1.5f;

	[Token(Token = "0x40012BC")]
	private const float _kLeaderboardsRequestTimeOutInSeconds = 5f;

	[Token(Token = "0x40012BD")]
	private const string _kTournamentRankingParam = "tournamentsRank";

	[Token(Token = "0x40012BE")]
	private const string _kRewardPopupDescriptionKey = "Tournament_EndFinished_desc";

	[Token(Token = "0x40012BF")]
	private const string _kRewardPopupDescriptionSecondKey = "Tournament_EndPrize_desc";

	[Token(Token = "0x40012C0")]
	private const string _kRewardPopupOkButton = "btn_collect";

	[Token(Token = "0x40012C1")]
	private const string _kRewardID = "Reward_Tournament_Reward";

	[Token(Token = "0x40012C2")]
	private const int _kNumberOfSubstringsInKrakenLeaderboardId = 3;

	[Token(Token = "0x40012C3")]
	private const int _kOldNumberOfSubstringsInKrakenLeaderboardId = 4;

	[Token(Token = "0x40012C4")]
	private const int _kTournamentIdSubstringIndex = 0;

	[Token(Token = "0x40012C5")]
	private const int _kTournamentLeaderboardIdSubstringIndex = 1;

	[Token(Token = "0x40012C6")]
	private const int _kOldTournamentLeaderboardIdSubstringIndex = 3;

	[Token(Token = "0x40012C7")]
	private const int _kNumberOfCyclesSubstringIndex = 2;

	[Token(Token = "0x40012C8")]
	private const int _kMinimumRankAllowed = 1;

	[Token(Token = "0x40012C9")]
	private const int _kMaximumGetLeaderboardsRequestAttempts = 5;

	[Token(Token = "0x40012CA")]
	private const string _kSlotHUDAnimatorHiddenState = "SlotHud_Hidden";

	[Token(Token = "0x40012CB")]
	private const string _kTournamentEventEffectTarget = "TournamentEvent";

	[Token(Token = "0x40012CE")]
	[FieldOffset(Offset = "0xDC")]
	private TournamentLeaderboardState _currentTournamentState;

	[Token(Token = "0x40012CF")]
	[FieldOffset(Offset = "0xE0")]
	private SimpleRoutine _waitToShowHUDRoutine;

	[Token(Token = "0x40012D0")]
	[FieldOffset(Offset = "0xE8")]
	private SimpleRoutine _waitToSendEngageRequest;

	[Token(Token = "0x40012D1")]
	[FieldOffset(Offset = "0xF0")]
	private DateTime _cycleEnd;

	[Token(Token = "0x40012D2")]
	[FieldOffset(Offset = "0x100")]
	private bool _hasCalculatedCycleEnd;

	[Token(Token = "0x40012D3")]
	[FieldOffset(Offset = "0x101")]
	private bool _isInitializing;

	[Token(Token = "0x40012D4")]
	[FieldOffset(Offset = "0x102")]
	private bool _isResetting;

	[Token(Token = "0x40012D5")]
	[FieldOffset(Offset = "0x103")]
	private bool _shouldRunUpdateMethod;

	[Token(Token = "0x40012D6")]
	[FieldOffset(Offset = "0x104")]
	private bool _hasReceivedRankFromDDNA;

	[Token(Token = "0x40012D7")]
	[FieldOffset(Offset = "0x108")]
	private int _numberOfAttemptsToGetLeaderboards;

	[Token(Token = "0x40012D8")]
	[FieldOffset(Offset = "0x110")]
	private TournamentHUDPanel _tournamentHUDPanel;

	[Token(Token = "0x40012D9")]
	[FieldOffset(Offset = "0x118")]
	private TournamentScoreHandler _scoreHandler;

	[Token(Token = "0x40012DA")]
	[FieldOffset(Offset = "0x120")]
	private SerializedTournaments _serializedTournaments;

	[Token(Token = "0x40012DB")]
	[FieldOffset(Offset = "0x128")]
	private TournamentsDisplayController _tournamentsDisplay;

	[Token(Token = "0x40012DC")]
	[FieldOffset(Offset = "0x130")]
	private TournamentsBackendService _tournamentBackendService;

	[Token(Token = "0x40012DD")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8326AC", Offset = "0x8326AC")]
	private static Func<string, bool> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x40012DE")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8326BC", Offset = "0x8326BC")]
	private static Func<float, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x40012DF")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8326CC", Offset = "0x8326CC")]
	private static Predicate<TournamentsBackendService.PlayerScoreObject> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x17000221")]
	public string KrakenLeaderboardIdCurrentlyPlayingIn
	{
		[Token(Token = "0x60013AB")]
		[Address(RVA = "0xAF30D8", Offset = "0xAF30D8", VA = "0xAF30D8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60013AC")]
		[Address(RVA = "0xB09590", Offset = "0xB09590", VA = "0xB09590")]
		private set
		{
		}
	}

	[Token(Token = "0x17000222")]
	[field: Token(Token = "0x40012B3")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8325BC", Offset = "0x8325BC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8325BC", Offset = "0x8325BC")]
	public bool HasParticipatedInPreviousLeaderboard
	{
		[Token(Token = "0x60013AD")]
		[Address(RVA = "0xAF60B8", Offset = "0xAF60B8", VA = "0xAF60B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8326DC", Offset = "0x8326DC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60013AE")]
		[Address(RVA = "0xB09668", Offset = "0xB09668", VA = "0xB09668")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8326EC", Offset = "0x8326EC")]
		private set
		{
		}
	}

	[Token(Token = "0x17000223")]
	[field: Token(Token = "0x40012B4")]
	[field: FieldOffset(Offset = "0x24")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8325F8", Offset = "0x8325F8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8325F8", Offset = "0x8325F8")]
	public float CurrentPrizePoolContributionRatio
	{
		[Token(Token = "0x60013AF")]
		[Address(RVA = "0xB07E50", Offset = "0xB07E50", VA = "0xB07E50")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8326FC", Offset = "0x8326FC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60013B0")]
		[Address(RVA = "0xB09674", Offset = "0xB09674", VA = "0xB09674")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83270C", Offset = "0x83270C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000224")]
	[field: Token(Token = "0x40012CC")]
	[field: FieldOffset(Offset = "0xD0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832634", Offset = "0x832634")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832634", Offset = "0x832634")]
	public string LastEventReceived
	{
		[Token(Token = "0x60013B1")]
		[Address(RVA = "0xB022C8", Offset = "0xB022C8", VA = "0xB022C8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83271C", Offset = "0x83271C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60013B2")]
		[Address(RVA = "0xB0967C", Offset = "0xB0967C", VA = "0xB0967C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83272C", Offset = "0x83272C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000225")]
	[field: Token(Token = "0x40012CD")]
	[field: FieldOffset(Offset = "0xD8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832670", Offset = "0x832670")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832670", Offset = "0x832670")]
	public bool HasReceivedTournamentEvent
	{
		[Token(Token = "0x60013B3")]
		[Address(RVA = "0xB06654", Offset = "0xB06654", VA = "0xB06654")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83273C", Offset = "0x83273C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60013B4")]
		[Address(RVA = "0xB09684", Offset = "0xB09684", VA = "0xB09684")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83274C", Offset = "0x83274C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000226")]
	private TournamentHUDPanel tournamentHUDPanel
	{
		[Token(Token = "0x60013B5")]
		[Address(RVA = "0xB09690", Offset = "0xB09690", VA = "0xB09690")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000227")]
	private TournamentScoreHandler scoreHandler
	{
		[Token(Token = "0x60013B6")]
		[Address(RVA = "0xB09730", Offset = "0xB09730", VA = "0xB09730")]
		get
		{
			return null;
		}
		[Token(Token = "0x60013B7")]
		[Address(RVA = "0xB09900", Offset = "0xB09900", VA = "0xB09900")]
		set
		{
		}
	}

	[Token(Token = "0x17000228")]
	private SerializedTournaments serializedTournaments
	{
		[Token(Token = "0x60013B8")]
		[Address(RVA = "0xB09908", Offset = "0xB09908", VA = "0xB09908")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000229")]
	private TournamentsDisplayController tournamentsDisplay
	{
		[Token(Token = "0x60013B9")]
		[Address(RVA = "0xB09968", Offset = "0xB09968", VA = "0xB09968")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700022A")]
	private TournamentsBackendService tournamentBackendService
	{
		[Token(Token = "0x60013BA")]
		[Address(RVA = "0xB09A28", Offset = "0xB09A28", VA = "0xB09A28")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60013AA")]
	[Address(RVA = "0xB094EC", Offset = "0xB094EC", VA = "0xB094EC")]
	public TournamentsManager()
	{
	}

	[Token(Token = "0x60013BB")]
	[Address(RVA = "0xB09AE8", Offset = "0xB09AE8", VA = "0xB09AE8", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60013BC")]
	[Address(RVA = "0xB09AF0", Offset = "0xB09AF0", VA = "0xB09AF0")]
	[DebuggerHidden]
	public IEnumerator Initialize()
	{
		return null;
	}

	[Token(Token = "0x60013BD")]
	[Address(RVA = "0xB09B5C", Offset = "0xB09B5C", VA = "0xB09B5C")]
	private void OnLoadedStateChange()
	{
	}

	[Token(Token = "0x60013BE")]
	[Address(RVA = "0xB09CA4", Offset = "0xB09CA4", VA = "0xB09CA4")]
	private void OnUserLoaded()
	{
	}

	[Token(Token = "0x60013BF")]
	[Address(RVA = "0xAFB254", Offset = "0xAFB254", VA = "0xAFB254")]
	[DebuggerHidden]
	public IEnumerator ResetTournaments()
	{
		return null;
	}

	[Token(Token = "0x60013C0")]
	[Address(RVA = "0xB09D24", Offset = "0xB09D24", VA = "0xB09D24")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x60013C1")]
	[Address(RVA = "0xB09E6C", Offset = "0xB09E6C", VA = "0xB09E6C")]
	private void OnLeavingSceneTransitionStarted()
	{
	}

	[Token(Token = "0x60013C2")]
	[Address(RVA = "0xB0A164", Offset = "0xB0A164", VA = "0xB0A164")]
	private void OnGoingIntoLobby(string sceneId)
	{
	}

	[Token(Token = "0x60013C3")]
	[Address(RVA = "0xB0A1F0", Offset = "0xB0A1F0", VA = "0xB0A1F0", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60013C4")]
	[Address(RVA = "0xB022D0", Offset = "0xB022D0", VA = "0xB022D0")]
	public void InitializeTournament(string tournamentEventId = "")
	{
	}

	[Token(Token = "0x60013C5")]
	[Address(RVA = "0xB0A69C", Offset = "0xB0A69C", VA = "0xB0A69C")]
	[DebuggerHidden]
	private IEnumerator WaitForLeaderboardsThenInitializeTournament(string eventId)
	{
		return null;
	}

	[Token(Token = "0x60013C6")]
	[Address(RVA = "0xB0A8B0", Offset = "0xB0A8B0", VA = "0xB0A8B0")]
	public void DisableTournamentWithId(string tournamentEventId)
	{
	}

	[Token(Token = "0x60013C7")]
	[Address(RVA = "0xB05C68", Offset = "0xB05C68", VA = "0xB05C68")]
	public string GetPreviousKrakenLeaderboardId()
	{
		return null;
	}

	[Token(Token = "0x60013C8")]
	[Address(RVA = "0xAF6694", Offset = "0xAF6694", VA = "0xAF6694")]
	public void ComputeCurrentTournamentState()
	{
	}

	[Token(Token = "0x60013C9")]
	[Address(RVA = "0xB0AE1C", Offset = "0xB0AE1C", VA = "0xB0AE1C")]
	private bool IsUserAlreadyPlayingInActiveTournament()
	{
		return default;
	}

	[Token(Token = "0x60013CA")]
	[Address(RVA = "0xB0B2BC", Offset = "0xB0B2BC", VA = "0xB0B2BC")]
	private bool CanUserPlayInCurrentlyActiveTournament(out bool hasFoundCurrentCycle)
	{
		return default;
	}

	[Token(Token = "0x60013CB")]
	[Address(RVA = "0xB081D4", Offset = "0xB081D4", VA = "0xB081D4")]
	public bool CheckActiveTournamentsWhileOffline()
	{
		return default;
	}

	[Token(Token = "0x60013CC")]
	[Address(RVA = "0xB0AA7C", Offset = "0xB0AA7C", VA = "0xB0AA7C")]
	private bool TryGetCycleNumber(string tournamentId, out int cycleNumber, int cycleOffSet = 0)
	{
		return default;
	}

	[Token(Token = "0x60013CD")]
	[Address(RVA = "0xB0B6B4", Offset = "0xB0B6B4", VA = "0xB0B6B4")]
	public bool TryCalculateCycleEnd(string krakenLeaderboardId, ref DateTime cycleEndDate)
	{
		return default;
	}

	[Token(Token = "0x60013CE")]
	[Address(RVA = "0xAF7810", Offset = "0xAF7810", VA = "0xAF7810")]
	public bool TryGetCurrentCycleEnd(ref DateTime currentCycleEndDate)
	{
		return default;
	}

	[Token(Token = "0x60013CF")]
	[Address(RVA = "0xB0BCE8", Offset = "0xB0BCE8", VA = "0xB0BCE8")]
	private bool TryGetCurrentCoolDownTimeLeft(out int timeLeft)
	{
		return default;
	}

	[Token(Token = "0x60013D0")]
	[Address(RVA = "0xB0665C", Offset = "0xB0665C", VA = "0xB0665C")]
	public bool CheckIfCurrentSlotIsInActiveTournament(bool hasSlotHUDBecameVisible)
	{
		return default;
	}

	[Token(Token = "0x60013D1")]
	[Address(RVA = "0xB0BFAC", Offset = "0xB0BFAC", VA = "0xB0BFAC")]
	public void OnShopClosed()
	{
	}

	[Token(Token = "0x60013D2")]
	[Address(RVA = "0xB0C044", Offset = "0xB0C044", VA = "0xB0C044")]
	[DebuggerHidden]
	private IEnumerator WaitThenShowTournamentHUDIfActive()
	{
		return null;
	}

	[Token(Token = "0x60013D3")]
	[Address(RVA = "0xB071BC", Offset = "0xB071BC", VA = "0xB071BC")]
	public void StopTournamentsUpdate()
	{
	}

	[Token(Token = "0x60013D4")]
	[Address(RVA = "0xB0C0B0", Offset = "0xB0C0B0", VA = "0xB0C0B0")]
	private void Update()
	{
	}

	[Token(Token = "0x60013D5")]
	[Address(RVA = "0xB02B44", Offset = "0xB02B44", VA = "0xB02B44")]
	public void RequestTournamentRankFromService()
	{
	}

	[Token(Token = "0x60013D6")]
	[Address(RVA = "0xB0CA94", Offset = "0xB0CA94", VA = "0xB0CA94")]
	[DebuggerHidden]
	private IEnumerator WaitForServiceAndRequestEngagment()
	{
		return null;
	}

	[Token(Token = "0x60013D7")]
	[Address(RVA = "0xB0CAF0", Offset = "0xB0CAF0", VA = "0xB0CAF0", Slot = "8")]
	public void OnEngagementRequestSucceeded(Engagement response)
	{
	}

	[Token(Token = "0x60013D8")]
	[Address(RVA = "0xB0CCA0", Offset = "0xB0CCA0", VA = "0xB0CCA0", Slot = "9")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}

	[Token(Token = "0x60013D9")]
	[Address(RVA = "0xB0CD54", Offset = "0xB0CD54", VA = "0xB0CD54")]
	[DebuggerHidden]
	private IEnumerator WaitForDDNAToUpdateRank(string leaderboardId, int currentPosition, long prizePool, long score, int numberOfPlayers, bool hasCompleted)
	{
		return null;
	}

	[Token(Token = "0x60013DA")]
	[Address(RVA = "0xB0CE50", Offset = "0xB0CE50", VA = "0xB0CE50")]
	private void CalculateAndUpdateRank(string krakenLeaderboardId, int playerPosition, int numberOfPlayers)
	{
	}

	[Token(Token = "0x60013DB")]
	[Address(RVA = "0xB0BC4C", Offset = "0xB0BC4C", VA = "0xB0BC4C")]
	private bool CheckAndSetPlayerRanking(int minimumRankRequirement)
	{
		return default;
	}

	[Token(Token = "0x60013DC")]
	[Address(RVA = "0xB05FD8", Offset = "0xB05FD8", VA = "0xB05FD8")]
	public bool ShowRewardPopupAndGrantReward(string krakenLeaderboardId, int playerPosition, long prizePool, int totalNumberOfPlayers)
	{
		return default;
	}

	[Token(Token = "0x60013DD")]
	[Address(RVA = "0xB0D648", Offset = "0xB0D648", VA = "0xB0D648")]
	public bool TryGetRewardForLeaderboardId(string krakenLeaderboardId, long prizePool, int playerPosition, int numberOfPlayers, out long creditsReward, out long ellenPointsReward)
	{
		return default;
	}

	[Token(Token = "0x60013DE")]
	[Address(RVA = "0xAFF334", Offset = "0xAFF334", VA = "0xAFF334")]
	public bool TryGetRewardInfoForCurrentLeaderboard(out float[] positionsRatios, out long[] ellenPoints)
	{
		return default;
	}

	[Token(Token = "0x60013DF")]
	[Address(RVA = "0xB0BA18", Offset = "0xB0BA18", VA = "0xB0BA18")]
	public void CalculatePrizePoolContributionRatio(string krakenLeaderboardId)
	{
	}

	[Token(Token = "0x60013E0")]
	[Address(RVA = "0xAF5134", Offset = "0xAF5134", VA = "0xAF5134")]
	public bool TryGetMinPrizePoolForCurrentTournament(out long minPrizePool)
	{
		return default;
	}

	[Token(Token = "0x60013E1")]
	[Address(RVA = "0xAF7998", Offset = "0xAF7998", VA = "0xAF7998")]
	public bool CheckBetLevelIsHighEnoughForCurrentLeaderboard(int currentBetLevelIndex)
	{
		return default;
	}

	[Token(Token = "0x60013E2")]
	[Address(RVA = "0xB0664C", Offset = "0xB0664C", VA = "0xB0664C")]
	public void ResetCycleEndCalculation()
	{
	}

	[Token(Token = "0x60013E3")]
	[Address(RVA = "0xB0DE34", Offset = "0xB0DE34", VA = "0xB0DE34")]
	private bool? HasTournamentStarted(string tournamentId)
	{
		return null;
	}

	[Token(Token = "0x60013E4")]
	[Address(RVA = "0xB0DF9C", Offset = "0xB0DF9C", VA = "0xB0DF9C")]
	private bool? HasTournamentEnded(string tournamentId)
	{
		return null;
	}

	[Token(Token = "0x60013E5")]
	[Address(RVA = "0xB004A4", Offset = "0xB004A4", VA = "0xB004A4")]
	public bool TryGetCurrentTournamentEndDate(out DateTime endDate)
	{
		return default;
	}

	[Token(Token = "0x60013E6")]
	[Address(RVA = "0xB0E124", Offset = "0xB0E124", VA = "0xB0E124")]
	private bool? HasTournamentExpired(string tournamentId)
	{
		return null;
	}

	[Token(Token = "0x60013E7")]
	[Address(RVA = "0xB0E28C", Offset = "0xB0E28C", VA = "0xB0E28C")]
	private bool TryGetLeaderboardStartTime(string krakenLeaderboardId, ref DateTime startTime)
	{
		return default;
	}

	[Token(Token = "0x60013E8")]
	[Address(RVA = "0xB0E42C", Offset = "0xB0E42C", VA = "0xB0E42C")]
	private bool? HasLeaderboardExpired(string krakenLeaderboardId)
	{
		return null;
	}

	[Token(Token = "0x60013E9")]
	[Address(RVA = "0xAFFE88", Offset = "0xAFFE88", VA = "0xAFFE88")]
	public bool TryGetCurrentTournamentCycleDuration(ref int durationInMinutes)
	{
		return default;
	}

	[Token(Token = "0x60013EA")]
	[Address(RVA = "0xB0A728", Offset = "0xB0A728", VA = "0xB0A728")]
	public bool? IsTournamentActive(string tournamentId)
	{
		return null;
	}

	[Token(Token = "0x60013EB")]
	[Address(RVA = "0xB0C8B4", Offset = "0xB0C8B4", VA = "0xB0C8B4")]
	private bool? HasCurrentTournamentJustEnded()
	{
		return null;
	}

	[Token(Token = "0x60013EC")]
	[Address(RVA = "0xB0AC94", Offset = "0xB0AC94", VA = "0xB0AC94")]
	private void RemoveOldTournamentsFromList()
	{
	}

	[Token(Token = "0x60013ED")]
	[Address(RVA = "0xB028C4", Offset = "0xB028C4", VA = "0xB028C4")]
	public void RemoveExpiredLeaderboardsFromLists()
	{
	}

	[Token(Token = "0x60013EE")]
	[Address(RVA = "0xB0501C", Offset = "0xB0501C", VA = "0xB0501C")]
	public void SendTournamentStartedData(TournamentsBackendService.PostScoreToLeaderboardResponseObject response)
	{
	}

	[Token(Token = "0x60013EF")]
	[Address(RVA = "0xB09F18", Offset = "0xB09F18", VA = "0xB09F18")]
	public void SendTournamentEndedData(string leaderboardId, int currentPosition, long prizePool, long score, int numberOfPlayers, bool hasCompleted)
	{
	}

	[Token(Token = "0x60013F0")]
	[Address(RVA = "0xB0B854", Offset = "0xB0B854", VA = "0xB0B854")]
	private bool TrySetTournamentEventDefinition(string tournamentId)
	{
		return default;
	}

	[Token(Token = "0x60013F2")]
	[Address(RVA = "0xB0E730", Offset = "0xB0E730", VA = "0xB0E730")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8327BC", Offset = "0x8327BC")]
	private static bool _003CTryGetRewardInfoForCurrentLeaderboard_003Em__0(float item)
	{
		return default;
	}

	[Token(Token = "0x60013F3")]
	[Address(RVA = "0xB0E73C", Offset = "0xB0E73C", VA = "0xB0E73C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8327CC", Offset = "0x8327CC")]
	private static bool _003CSendTournamentStartedData_003Em__1(TournamentsBackendService.PlayerScoreObject x)
	{
		return default;
	}
}
