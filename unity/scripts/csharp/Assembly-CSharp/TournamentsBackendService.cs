using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000323")]
public class TournamentsBackendService : ManagerSingleton<TournamentsBackendService>
{
	[Token(Token = "0x2000324")]
	public class PostScoreToLeaderboardResponseObject
	{
		[Token(Token = "0x4001299")]
		[FieldOffset(Offset = "0x10")]
		public List<PlayerScoreObject> TopPlayers;

		[Token(Token = "0x400129A")]
		[FieldOffset(Offset = "0x18")]
		public List<PlayerScoreObject> PlayersAroundUser;

		[Token(Token = "0x400129B")]
		[FieldOffset(Offset = "0x20")]
		public long PrizePool;

		[Token(Token = "0x400129C")]
		[FieldOffset(Offset = "0x28")]
		public int NumberOfPlayersInRoom;

		[Token(Token = "0x400129D")]
		[FieldOffset(Offset = "0x30")]
		public string RoomId;

		[Token(Token = "0x6001390")]
		[Address(RVA = "0xB009C4", Offset = "0xB009C4", VA = "0xB009C4")]
		public PostScoreToLeaderboardResponseObject()
		{
		}
	}

	[Token(Token = "0x2000325")]
	public class PlayerScoreObject
	{
		[Token(Token = "0x400129E")]
		[FieldOffset(Offset = "0x10")]
		public string PlayerId;

		[Token(Token = "0x400129F")]
		[FieldOffset(Offset = "0x18")]
		public string PlayerFacebookId;

		[Token(Token = "0x40012A0")]
		[FieldOffset(Offset = "0x20")]
		public long Score;

		[Token(Token = "0x40012A1")]
		[FieldOffset(Offset = "0x28")]
		public int Position;

		[Token(Token = "0x6001391")]
		[Address(RVA = "0xB00F64", Offset = "0xB00F64", VA = "0xB00F64")]
		public PlayerScoreObject()
		{
		}
	}

	[Token(Token = "0x2000326")]
	public class LeaderboardObject
	{
		[Token(Token = "0x40012A2")]
		[FieldOffset(Offset = "0x10")]
		public string LeaderboardId;

		[Token(Token = "0x40012A3")]
		[FieldOffset(Offset = "0x18")]
		public int PlayerPosition;

		[Token(Token = "0x40012A4")]
		[FieldOffset(Offset = "0x20")]
		public long PrizePool;

		[Token(Token = "0x40012A5")]
		[FieldOffset(Offset = "0x28")]
		public int NumberOfPlayers;

		[Token(Token = "0x6001392")]
		[Address(RVA = "0xB07734", Offset = "0xB07734", VA = "0xB07734")]
		public LeaderboardObject()
		{
		}
	}

	[Token(Token = "0x2000C64")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8322A8", Offset = "0x8322A8")]
	private sealed class _003CWaitAndClaimRewards_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DF5")]
		[FieldOffset(Offset = "0x10")]
		internal int timeRemaining;

		[Token(Token = "0x4003DF6")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentsBackendService _0024this;

		[Token(Token = "0x4003DF7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003DF8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DF9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B7B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005239")]
			[Address(RVA = "0xB076AC", Offset = "0xB076AC", VA = "0xB076AC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B7C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600523A")]
			[Address(RVA = "0xB076B4", Offset = "0xB076B4", VA = "0xB076B4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005237")]
		[Address(RVA = "0xB053D0", Offset = "0xB053D0", VA = "0xB053D0")]
		[DebuggerHidden]
		public _003CWaitAndClaimRewards_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005238")]
		[Address(RVA = "0xB075A4", Offset = "0xB075A4", VA = "0xB075A4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600523B")]
		[Address(RVA = "0xB076BC", Offset = "0xB076BC", VA = "0xB076BC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600523C")]
		[Address(RVA = "0xB076D0", Offset = "0xB076D0", VA = "0xB076D0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001281")]
	[FieldOffset(Offset = "0x20")]
	public Action<PostScoreToLeaderboardResponseObject> OnPlayersUpdated;

	[Token(Token = "0x4001282")]
	[FieldOffset(Offset = "0x0")]
	public static char sKrakenTournamentIdSeparator;

	[Token(Token = "0x4001283")]
	[FieldOffset(Offset = "0x2")]
	public static char sKrakenCycleNumberSeparator;

	[Token(Token = "0x4001284")]
	[FieldOffset(Offset = "0x4")]
	public static char sKrakenStartDateSeparator;

	[Token(Token = "0x4001285")]
	[FieldOffset(Offset = "0x28")]
	private PostScoreToLeaderboardResponseObject _postScoreResponseObject;

	[Token(Token = "0x4001286")]
	[FieldOffset(Offset = "0x30")]
	private List<PlayerScoreObject> _topPlayers;

	[Token(Token = "0x4001287")]
	[FieldOffset(Offset = "0x38")]
	private List<PlayerScoreObject> _topPlayerScoreObjectsPool;

	[Token(Token = "0x4001288")]
	[FieldOffset(Offset = "0x40")]
	private List<PlayerScoreObject> _playerScoreObjectsPool;

	[Token(Token = "0x4001289")]
	[FieldOffset(Offset = "0x48")]
	private List<PlayerScoreObject> _playersAround;

	[Token(Token = "0x400128D")]
	[FieldOffset(Offset = "0x68")]
	private TournamentHUDPanel _tournamentHUDPanel;

	[Token(Token = "0x400128E")]
	[FieldOffset(Offset = "0x70")]
	private TournamentsDisplayController _tournamentsDisplay;

	[Token(Token = "0x400128F")]
	[FieldOffset(Offset = "0x78")]
	private TournamentsManager _tournamentsManager;

	[Token(Token = "0x4001290")]
	[FieldOffset(Offset = "0x80")]
	private SerializedTournaments _serializedTournaments;

	[Token(Token = "0x4001291")]
	private const int _kNumberOfPlayersReturnedByKraken = 3;

	[Token(Token = "0x4001292")]
	private const float _kMirrorsTimeOutInSeconds = 5f;

	[Token(Token = "0x4001293")]
	private const int _kTournamentIdSubstringIndex = 0;

	[Token(Token = "0x4001294")]
	private const int _kNumberOfSubstringsInKrakenLeaderboardId = 3;

	[Token(Token = "0x4001295")]
	private const int _kOldNumberOfSubstringsInKrakenLeaderboardId = 4;

	[Token(Token = "0x4001296")]
	[FieldOffset(Offset = "0x88")]
	private bool _isClaimingRewards;

	[Token(Token = "0x4001297")]
	[FieldOffset(Offset = "0x8C")]
	private float _timeWhenLastClaimed;

	[Token(Token = "0x4001298")]
	[FieldOffset(Offset = "0x90")]
	private SimpleRoutine _leaderboardEndCoroutine;

	[Token(Token = "0x17000213")]
	[field: Token(Token = "0x400127F")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83205C", Offset = "0x83205C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83205C", Offset = "0x83205C")]
	public bool HasReceivedLeaderboards
	{
		[Token(Token = "0x6001373")]
		[Address(RVA = "0xB009CC", Offset = "0xB009CC", VA = "0xB009CC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832188", Offset = "0x832188")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001374")]
		[Address(RVA = "0xB009D4", Offset = "0xB009D4", VA = "0xB009D4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832198", Offset = "0x832198")]
		private set
		{
		}
	}

	[Token(Token = "0x17000214")]
	[field: Token(Token = "0x4001280")]
	[field: FieldOffset(Offset = "0x19")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832098", Offset = "0x832098")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832098", Offset = "0x832098")]
	public bool HasReceivedLeaderboardsResponse
	{
		[Token(Token = "0x6001375")]
		[Address(RVA = "0xB009E0", Offset = "0xB009E0", VA = "0xB009E0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8321A8", Offset = "0x8321A8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001376")]
		[Address(RVA = "0xB009E8", Offset = "0xB009E8", VA = "0xB009E8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8321B8", Offset = "0x8321B8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000215")]
	[field: Token(Token = "0x400128A")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8320D4", Offset = "0x8320D4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8320D4", Offset = "0x8320D4")]
	public List<TournamentEventsData.TournamentEventDefinition> TournamentDefinitions
	{
		[Token(Token = "0x6001377")]
		[Address(RVA = "0xB009F4", Offset = "0xB009F4", VA = "0xB009F4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8321C8", Offset = "0x8321C8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001378")]
		[Address(RVA = "0xB009FC", Offset = "0xB009FC", VA = "0xB009FC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8321D8", Offset = "0x8321D8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000216")]
	[field: Token(Token = "0x400128B")]
	[field: FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832110", Offset = "0x832110")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832110", Offset = "0x832110")]
	public List<TournamentLeaderboardsData.TournamentLeaderboardDefinition> TournamentLeaderboardsDefinitions
	{
		[Token(Token = "0x6001379")]
		[Address(RVA = "0xB00A04", Offset = "0xB00A04", VA = "0xB00A04")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8321E8", Offset = "0x8321E8")]
		get
		{
			return null;
		}
		[Token(Token = "0x600137A")]
		[Address(RVA = "0xB00A0C", Offset = "0xB00A0C", VA = "0xB00A0C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8321F8", Offset = "0x8321F8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000217")]
	[field: Token(Token = "0x400128C")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83214C", Offset = "0x83214C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83214C", Offset = "0x83214C")]
	public List<TournamentPositionsData.TournamentPositionDefinition> TournamentPositionsDefinitions
	{
		[Token(Token = "0x600137B")]
		[Address(RVA = "0xB00A14", Offset = "0xB00A14", VA = "0xB00A14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832208", Offset = "0x832208")]
		get
		{
			return null;
		}
		[Token(Token = "0x600137C")]
		[Address(RVA = "0xB00A1C", Offset = "0xB00A1C", VA = "0xB00A1C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832218", Offset = "0x832218")]
		private set
		{
		}
	}

	[Token(Token = "0x17000218")]
	private TournamentHUDPanel tournamentHUDPanel
	{
		[Token(Token = "0x600137D")]
		[Address(RVA = "0xB00A24", Offset = "0xB00A24", VA = "0xB00A24")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000219")]
	private TournamentsDisplayController tournamentsDisplay
	{
		[Token(Token = "0x600137E")]
		[Address(RVA = "0xB00AC4", Offset = "0xB00AC4", VA = "0xB00AC4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700021A")]
	private TournamentsManager tournamentsManager
	{
		[Token(Token = "0x600137F")]
		[Address(RVA = "0xB00B84", Offset = "0xB00B84", VA = "0xB00B84")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700021B")]
	private SerializedTournaments serializedTournaments
	{
		[Token(Token = "0x6001380")]
		[Address(RVA = "0xB00C44", Offset = "0xB00C44", VA = "0xB00C44")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001372")]
	[Address(RVA = "0xB008BC", Offset = "0xB008BC", VA = "0xB008BC")]
	public TournamentsBackendService()
	{
	}

	[Token(Token = "0x6001381")]
	[Address(RVA = "0xB00CA4", Offset = "0xB00CA4", VA = "0xB00CA4")]
	public void Initialize()
	{
	}

	[Token(Token = "0x6001382")]
	[Address(RVA = "0xB00F6C", Offset = "0xB00F6C", VA = "0xB00F6C", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001383")]
	[Address(RVA = "0xB0118C", Offset = "0xB0118C", VA = "0xB0118C")]
	public void GetLeaderboard(string leaderboardId)
	{
	}

	[Token(Token = "0x6001384")]
	[Address(RVA = "0xB01210", Offset = "0xB01210", VA = "0xB01210")]
	public void OnReceiveSingleLeaderboard(bool success, Dictionary<string, object> responseObject, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6001385")]
	[Address(RVA = "0xB02CD0", Offset = "0xB02CD0", VA = "0xB02CD0")]
	public void GetLeaderboards()
	{
	}

	[Token(Token = "0x6001386")]
	[Address(RVA = "0xB02D54", Offset = "0xB02D54", VA = "0xB02D54")]
	public void OnReceivedAllLeaderboards(bool success, Dictionary<string, object> responseObject, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6001387")]
	[Address(RVA = "0xAF30E0", Offset = "0xAF30E0", VA = "0xAF30E0")]
	public void PostScoreAndAmountSpentToLeaderboard(string currentValidLeaderboardId, long creditsWon, long prizePoolContribution)
	{
	}

	[Token(Token = "0x6001388")]
	[Address(RVA = "0xB04268", Offset = "0xB04268", VA = "0xB04268")]
	public void OnScorePostedToExtensionsCallback(bool success, Dictionary<string, object> responseObject, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6001389")]
	[Address(RVA = "0xAF3D28", Offset = "0xAF3D28", VA = "0xAF3D28")]
	public void SetClaimRewardsDelay(int timeRemaining)
	{
	}

	[Token(Token = "0x600138A")]
	[Address(RVA = "0xB05344", Offset = "0xB05344", VA = "0xB05344")]
	[DebuggerHidden]
	private IEnumerator WaitAndClaimRewards(int timeRemaining)
	{
		return null;
	}

	[Token(Token = "0x600138B")]
	[Address(RVA = "0xB02BD8", Offset = "0xB02BD8", VA = "0xB02BD8")]
	public void ClaimRewardsForCompletedLeaderboards()
	{
	}

	[Token(Token = "0x600138C")]
	[Address(RVA = "0xB053D8", Offset = "0xB053D8", VA = "0xB053D8")]
	private void OnRewardsClaimedCallback(bool success, Dictionary<string, object> responseObject, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x600138D")]
	[Address(RVA = "0xAF7E20", Offset = "0xAF7E20", VA = "0xAF7E20")]
	public void OnConnectionReEstablished()
	{
	}

	[Token(Token = "0x600138F")]
	[Address(RVA = "0xB06414", Offset = "0xB06414", VA = "0xB06414")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832238", Offset = "0x832238")]
	private void _003COnConnectionReEstablished_003Em__0(bool loginSuccess, RequestErrorCode loginErrorCode)
	{
	}
}
