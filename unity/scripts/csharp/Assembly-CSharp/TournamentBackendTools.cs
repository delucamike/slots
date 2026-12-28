using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000550")]
public class TournamentBackendTools : MonoBehaviour
{
	[Token(Token = "0x2000551")]
	private enum BuildEnvironment
	{
		[Token(Token = "0x4001F2A")]
		Dev,
		[Token(Token = "0x4001F2B")]
		QA,
		[Token(Token = "0x4001F2C")]
		Stage,
		[Token(Token = "0x4001F2D")]
		Live,
		[Token(Token = "0x4001F2E")]
		Custom
	}

	[Serializable]
	[Token(Token = "0x2000552")]
	private class TournamentCreationRequestObject
	{
		[Token(Token = "0x4001F2F")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x4001F30")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4001F31")]
		[FieldOffset(Offset = "0x20")]
		public string order;

		[Token(Token = "0x4001F32")]
		[FieldOffset(Offset = "0x28")]
		public int startDate;

		[Token(Token = "0x4001F33")]
		[FieldOffset(Offset = "0x2C")]
		public int endDate;

		[Token(Token = "0x4001F34")]
		[FieldOffset(Offset = "0x30")]
		public int expireAt;

		[Token(Token = "0x4001F35")]
		[FieldOffset(Offset = "0x38")]
		public string recordingMode;

		[Token(Token = "0x4001F36")]
		[FieldOffset(Offset = "0x40")]
		public string rewardsMode;

		[Token(Token = "0x4001F37")]
		[FieldOffset(Offset = "0x48")]
		public object gameSpecificData;

		[Token(Token = "0x4001F38")]
		[FieldOffset(Offset = "0x50")]
		public object segment;

		[Token(Token = "0x4001F39")]
		[FieldOffset(Offset = "0x58")]
		public object refreshSetting;

		[Token(Token = "0x600202C")]
		[Address(RVA = "0xAF0DF4", Offset = "0xAF0DF4", VA = "0xAF0DF4")]
		public TournamentCreationRequestObject()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000553")]
	private class RefreshSettings
	{
		[Token(Token = "0x4001F3A")]
		[FieldOffset(Offset = "0x10")]
		public int duration;

		[Token(Token = "0x4001F3B")]
		[FieldOffset(Offset = "0x14")]
		public int cooldown;

		[Token(Token = "0x600202D")]
		[Address(RVA = "0xAF0D8C", Offset = "0xAF0D8C", VA = "0xAF0D8C")]
		public RefreshSettings(int providedDuration, int providedCooldown)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000554")]
	private class LeaderboardSegment
	{
		[Token(Token = "0x4001F3C")]
		[FieldOffset(Offset = "0x10")]
		public int maxUsers;

		[Token(Token = "0x600202E")]
		[Address(RVA = "0xAF0E04", Offset = "0xAF0E04", VA = "0xAF0E04")]
		public LeaderboardSegment(int providedMaxUsers)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000555")]
	private class TournamentDataTemplate
	{
		[Token(Token = "0x4001F3D")]
		[FieldOffset(Offset = "0x10")]
		public int NbOfCycles;

		[Token(Token = "0x4001F3E")]
		[FieldOffset(Offset = "0x14")]
		public int SlotsQualifyingBet;

		[Token(Token = "0x4001F3F")]
		[FieldOffset(Offset = "0x18")]
		public object LeaderboardsPerCycle;

		[Token(Token = "0x4001F40")]
		[FieldOffset(Offset = "0x20")]
		public long MinPrizePool;

		[Token(Token = "0x4001F41")]
		[FieldOffset(Offset = "0x28")]
		public long MaxPrizePool;

		[Token(Token = "0x4001F42")]
		[FieldOffset(Offset = "0x30")]
		public int ExpirationDelay;

		[Token(Token = "0x4001F43")]
		[FieldOffset(Offset = "0x38")]
		public object PositionsData;

		[Token(Token = "0x600202F")]
		[Address(RVA = "0xAF0D7C", Offset = "0xAF0D7C", VA = "0xAF0D7C")]
		public TournamentDataTemplate()
		{
		}
	}

	[Token(Token = "0x4001F02")]
	[FieldOffset(Offset = "0x18")]
	private List<TournamentLeaderboardsData.TournamentLeaderboardDefinition> _tournamentLeaderboards;

	[Token(Token = "0x4001F03")]
	[FieldOffset(Offset = "0x20")]
	private List<TournamentPositionsData.TournamentPositionDefinition> _tournamentPositions;

	[Token(Token = "0x4001F04")]
	[FieldOffset(Offset = "0x28")]
	private List<TournamentCreationRequestObject> _tournamentsToCreate;

	[Token(Token = "0x4001F05")]
	[FieldOffset(Offset = "0x30")]
	private List<string> _tournamentsToDelete;

	[Token(Token = "0x4001F06")]
	[FieldOffset(Offset = "0x38")]
	private int _maxNumberOfAttempts;

	[Token(Token = "0x4001F07")]
	[FieldOffset(Offset = "0x40")]
	private string _tournamentEventsFilePath;

	[Token(Token = "0x4001F08")]
	[FieldOffset(Offset = "0x48")]
	private string _tournamentLeaderboardsFilePath;

	[Token(Token = "0x4001F09")]
	[FieldOffset(Offset = "0x50")]
	private string _tournamentPositionsFilePath;

	[Token(Token = "0x4001F0A")]
	[FieldOffset(Offset = "0x58")]
	private string _tournamentStartDateUnixTimestamp;

	[Token(Token = "0x4001F0B")]
	[FieldOffset(Offset = "0x60")]
	private string _tournamentEndDateUnixTimestamp;

	[Token(Token = "0x4001F0C")]
	[FieldOffset(Offset = "0x68")]
	private string _tournamentEventId;

	[Token(Token = "0x4001F0D")]
	[FieldOffset(Offset = "0x70")]
	private string _tournamentToDelete;

	[Token(Token = "0x4001F0E")]
	[FieldOffset(Offset = "0x78")]
	private string _leaderboardScoresOrderRequest;

	[Token(Token = "0x4001F0F")]
	[FieldOffset(Offset = "0x80")]
	private string _leaderboardScoreRecordModeRequest;

	[Token(Token = "0x4001F10")]
	[FieldOffset(Offset = "0x88")]
	private string _leaderboardRewardNotificationModeRequest;

	[Token(Token = "0x4001F11")]
	private const string _kTournamentEventDefinitionsKey = "_tournamentEventDefinitions";

	[Token(Token = "0x4001F12")]
	private const string _kTournamentLeaderboardDefinitionsKey = "_tournamentLeaderboardDefinitions";

	[Token(Token = "0x4001F13")]
	private const string _kTournamentPositionDefinitionsKey = "_tournamentPositionDefinitions";

	[Token(Token = "0x4001F14")]
	[FieldOffset(Offset = "0x90")]
	private Rect _deleteDialogWindowRect;

	[Token(Token = "0x4001F15")]
	[FieldOffset(Offset = "0xA0")]
	private bool _showDialogBox;

	[Token(Token = "0x4001F16")]
	[FieldOffset(Offset = "0xA8")]
	private string _deletionDialogBoxMessage;

	[Token(Token = "0x4001F17")]
	[FieldOffset(Offset = "0xB0")]
	private string _deletionDialogBoxQuestion;

	[Token(Token = "0x4001F18")]
	[FieldOffset(Offset = "0xB8")]
	private string _deletionDialogBoxConfirm;

	[Token(Token = "0x4001F19")]
	[FieldOffset(Offset = "0xC0")]
	private string _deletionDialogBoxCancel;

	[Token(Token = "0x4001F1A")]
	[FieldOffset(Offset = "0x0")]
	private static GUIStyle _sTitleStyle;

	[Token(Token = "0x4001F1B")]
	[FieldOffset(Offset = "0x8")]
	private static GUIStyle _sSubTitleStyle;

	[Token(Token = "0x4001F1C")]
	private const string _kCustomUrlKey = "BackendTools_CustomUrl";

	[Token(Token = "0x4001F1D")]
	[FieldOffset(Offset = "0xC8")]
	private string _output;

	[Token(Token = "0x4001F1E")]
	[FieldOffset(Offset = "0xD0")]
	private string _customUrl;

	[Token(Token = "0x4001F1F")]
	[FieldOffset(Offset = "0xD8")]
	private BuildEnvironment _buildEnvironment;

	[Token(Token = "0x4001F20")]
	[FieldOffset(Offset = "0xDC")]
	private Vector2 _scrollPosition;

	[Token(Token = "0x4001F21")]
	[FieldOffset(Offset = "0xE4")]
	private Vector2 _scrollPositionPanel;

	[Token(Token = "0x4001F22")]
	[FieldOffset(Offset = "0xEC")]
	private bool _useCognito;

	[Token(Token = "0x4001F23")]
	[FieldOffset(Offset = "0xF0")]
	private string _cognitoUsername;

	[Token(Token = "0x4001F24")]
	[FieldOffset(Offset = "0xF8")]
	private string _cognitoPassword;

	[Token(Token = "0x4001F25")]
	[FieldOffset(Offset = "0x100")]
	private string _cognitoToken;

	[Token(Token = "0x4001F26")]
	private const string _kClientID = "3fvm7iqhssraljb37qv0m8q12n";

	[Token(Token = "0x4001F27")]
	private const string _kPoolID = "us-east-1_Bnra16RfS";

	[Token(Token = "0x4001F28")]
	private const string _kRegionName = "us-east-1";

	[Token(Token = "0x170002E1")]
	private static GUIStyle TitleStyle
	{
		[Token(Token = "0x600200F")]
		[Address(RVA = "0xAEC890", Offset = "0xAEC890", VA = "0xAEC890")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002E2")]
	private static GUIStyle SubTitleStyle
	{
		[Token(Token = "0x6002010")]
		[Address(RVA = "0xAEC9C8", Offset = "0xAEC9C8", VA = "0xAEC9C8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002E3")]
	private bool CognitoLoggedIn
	{
		[Token(Token = "0x6002011")]
		[Address(RVA = "0xAECB00", Offset = "0xAECB00", VA = "0xAECB00")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600200E")]
	[Address(RVA = "0xAEC6A8", Offset = "0xAEC6A8", VA = "0xAEC6A8")]
	public TournamentBackendTools()
	{
	}

	[Token(Token = "0x6002012")]
	[Address(RVA = "0xAECB7C", Offset = "0xAECB7C", VA = "0xAECB7C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002013")]
	[Address(RVA = "0xAECD80", Offset = "0xAECD80", VA = "0xAECD80")]
	private void SetServerURL()
	{
	}

	[Token(Token = "0x6002014")]
	[Address(RVA = "0xAECEFC", Offset = "0xAECEFC", VA = "0xAECEFC")]
	private void AddOutput(string line)
	{
	}

	[Token(Token = "0x6002015")]
	[Address(RVA = "0xAECF98", Offset = "0xAECF98", VA = "0xAECF98")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6002016")]
	[Address(RVA = "0xAED67C", Offset = "0xAED67C", VA = "0xAED67C")]
	private void ShowCognitoLogin()
	{
	}

	[Token(Token = "0x6002017")]
	[Address(RVA = "0xAEDA60", Offset = "0xAEDA60", VA = "0xAEDA60")]
	private void LoginAsCognito()
	{
	}

	[Token(Token = "0x6002018")]
	[Address(RVA = "0xAEDC2C", Offset = "0xAEDC2C", VA = "0xAEDC2C")]
	private void LogResult(string functionName, bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6002019")]
	[Address(RVA = "0xAEDDA8", Offset = "0xAEDDA8", VA = "0xAEDDA8")]
	private void Instance_OnGuestLoginEvent(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x600201A")]
	[Address(RVA = "0xAED34C", Offset = "0xAED34C", VA = "0xAED34C")]
	private void DrawEnvironmentSetter()
	{
	}

	[Token(Token = "0x600201B")]
	[Address(RVA = "0xAED470", Offset = "0xAED470", VA = "0xAED470")]
	private void DrawCustomURLSetter()
	{
	}

	[Token(Token = "0x600201C")]
	[Address(RVA = "0xAED914", Offset = "0xAED914", VA = "0xAED914")]
	private void DrawLogBox()
	{
	}

	[Token(Token = "0x600201D")]
	[Address(RVA = "0xAED7C4", Offset = "0xAED7C4", VA = "0xAED7C4")]
	private void DrawTournamentSectionContainer()
	{
	}

	[Token(Token = "0x600201E")]
	[Address(RVA = "0xAEDE94", Offset = "0xAEDE94", VA = "0xAEDE94")]
	private void DrawGetTournamentsSection()
	{
	}

	[Token(Token = "0x600201F")]
	[Address(RVA = "0xAEE0F8", Offset = "0xAEE0F8", VA = "0xAEE0F8")]
	private void DrawTournamentCreationSection()
	{
	}

	[Token(Token = "0x6002020")]
	[Address(RVA = "0xAF015C", Offset = "0xAF015C", VA = "0xAF015C")]
	private void SetTournamentLeaderboardsList()
	{
	}

	[Token(Token = "0x6002021")]
	[Address(RVA = "0xAF084C", Offset = "0xAF084C", VA = "0xAF084C")]
	private void SetTournamentPositionsList()
	{
	}

	[Token(Token = "0x6002022")]
	[Address(RVA = "0xAF0E30", Offset = "0xAF0E30", VA = "0xAF0E30")]
	private void CreateLeaderboardsRecursively(int index, int numberOfAttempts = 0, bool hasErrors = false)
	{
	}

	[Token(Token = "0x6002023")]
	[Address(RVA = "0xAEFE98", Offset = "0xAEFE98", VA = "0xAEFE98")]
	private void DrawTournamentDeletionSection()
	{
	}

	[Token(Token = "0x6002024")]
	[Address(RVA = "0xAF10F4", Offset = "0xAF10F4", VA = "0xAF10F4")]
	private void DeleteLeaderboardsRecursively(int index, int numberOfAttempts = 0, bool hasErrors = false)
	{
	}

	[Token(Token = "0x6002025")]
	[Address(RVA = "0xAF0DC4", Offset = "0xAF0DC4", VA = "0xAF0DC4")]
	private float CalculateNumberOfCycles(int startDate, int endDate, int cycleDuration, int coolDown)
	{
		return default;
	}

	[Token(Token = "0x6002026")]
	[Address(RVA = "0xAF0DFC", Offset = "0xAF0DFC", VA = "0xAF0DFC")]
	private int CalculateTournamentDataExpirationDate(int endDate, int expirationDelay)
	{
		return default;
	}

	[Token(Token = "0x6002027")]
	[Address(RVA = "0xAF13D4", Offset = "0xAF13D4", VA = "0xAF13D4")]
	private void DeletionDialogWindow(int windowID)
	{
	}

	[Token(Token = "0x6002028")]
	[Address(RVA = "0xAF10E8", Offset = "0xAF10E8", VA = "0xAF10E8")]
	private void ShowDeleteDialogBox()
	{
	}

	[Token(Token = "0x6002029")]
	[Address(RVA = "0xAF16AC", Offset = "0xAF16AC", VA = "0xAF16AC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84357C", Offset = "0x84357C")]
	private void _003CLoginAsCognito_003Em__0(RequestResult result, CognitoLoginRequest request)
	{
	}

	[Token(Token = "0x600202A")]
	[Address(RVA = "0xAF1734", Offset = "0xAF1734", VA = "0xAF1734")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84358C", Offset = "0x84358C")]
	private void _003CDrawGetTournamentsSection_003Em__1(bool getLeaderboardsSuccess, Dictionary<string, object> getLeaderboardsBody, RequestErrorCode getLeaderboardsErrorCode)
	{
	}

	[Token(Token = "0x600202B")]
	[Address(RVA = "0xAF19EC", Offset = "0xAF19EC", VA = "0xAF19EC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84359C", Offset = "0x84359C")]
	private void _003CDeletionDialogWindow_003Em__2(bool getLeaderboardsSuccess, Dictionary<string, object> getLeaderboardsBody, RequestErrorCode getLeaderboardsErrorCode)
	{
	}
}
