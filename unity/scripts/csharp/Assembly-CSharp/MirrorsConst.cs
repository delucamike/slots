using Il2CppDummyDll;

[Token(Token = "0x20001C7")]
public class MirrorsConst
{
	[Token(Token = "0x2000642")]
	public enum GamePlatforms
	{
		[Token(Token = "0x4002407")]
		IOS,
		[Token(Token = "0x4002408")]
		ANDROID,
		[Token(Token = "0x4002409")]
		AMAZON,
		[Token(Token = "0x400240A")]
		PC
	}

	[Token(Token = "0x2000643")]
	public enum GuildRoles
	{
		[Token(Token = "0x400240C")]
		Captain,
		[Token(Token = "0x400240D")]
		Lieutenant,
		[Token(Token = "0x400240E")]
		Supporter,
		[Token(Token = "0x400240F")]
		Apprentice,
		[Token(Token = "0x4002410")]
		Banished
	}

	[Token(Token = "0x400088A")]
	public const string kRequestPostScoreToExtensions = "/extensions/leaderboards/addScore";

	[Token(Token = "0x400088B")]
	public const string kRequestClaimRewardsToExtensions = "/extensions/leaderboards/claim";

	[Token(Token = "0x400088C")]
	public const string kKeyPrizePool = "prizePool";

	[Token(Token = "0x400088D")]
	public const string kKeyRoomId = "roomId";

	[Token(Token = "0x400088E")]
	public const string kKeyTop = "top";

	[Token(Token = "0x400088F")]
	public const string kKeyAround = "around";

	[Token(Token = "0x4000890")]
	public const string kKeyFacebookId = "facebookId";

	[Token(Token = "0x4000891")]
	public const string kKeyProviderId = "providerId";

	[Token(Token = "0x4000892")]
	public const string kKeyProvider = "providerName";

	[Token(Token = "0x4000893")]
	public const string kKeyScores = "scores";

	[Token(Token = "0x4000894")]
	public const string kKeyPlayerPosition = "position";

	[Token(Token = "0x4000895")]
	public const string kKeyNumberOfPlayers = "players";

	[Token(Token = "0x4000896")]
	public const string kKeyStartDate = "startDate";

	[Token(Token = "0x4000897")]
	public const string kKeyEndDate = "endDate";

	[Token(Token = "0x4000898")]
	public const string kKeyExpirationDate = "expireAt";

	[Token(Token = "0x4000899")]
	public const string kKeyGameSpecificData = "gameSpecificData";

	[Token(Token = "0x400089A")]
	public const string kKeyRefreshSettings = "refreshSetting";

	[Token(Token = "0x400089B")]
	public const string kKeyNbOfCycles = "nbOfCycles";

	[Token(Token = "0x400089C")]
	public const string kKeySlotsQualifyingBet = "slotsQualifyingBet";

	[Token(Token = "0x400089D")]
	public const string kKeyLeaderboardsPerCycle = "leaderboardsPerCycle";

	[Token(Token = "0x400089E")]
	public const string kKeyExpirationDelay = "expirationDelay";

	[Token(Token = "0x400089F")]
	public const string kKeyCycleDuration = "duration";

	[Token(Token = "0x40008A0")]
	public const string kKeyCooldownDuration = "cooldown";

	[Token(Token = "0x40008A1")]
	public const string kKeyMinPrizePool = "minPrizePool";

	[Token(Token = "0x40008A2")]
	public const string kKeyPositionsData = "positionsData";

	[Token(Token = "0x40008A3")]
	public const string kKeyTournamentList = "_list";

	[Token(Token = "0x40008A4")]
	public const string kKeyTournamentDefinitionKey = "_key";

	[Token(Token = "0x40008A5")]
	public const string kKeyTournamentDefinitionValue = "Value";

	[Token(Token = "0x40008A6")]
	public const string kKeyNumberOfCycles = "NbOfCycles";

	[Token(Token = "0x40008A7")]
	public const string kKeySlotsQualifyingBetCamelCase = "SlotsQualifyingBet";

	[Token(Token = "0x40008A8")]
	public const string kKeyLeaderboardsPerCycleCamelCase = "LeaderboardsPerCycle";

	[Token(Token = "0x40008A9")]
	public const string kKeyMaxRoomSize = "RoomSizeMax";

	[Token(Token = "0x40008AA")]
	public const string kKeyStartDateTimestamp = "StartDateUnixTimestamp";

	[Token(Token = "0x40008AB")]
	public const string kKeyCyclesDuration = "CyclesDuration";

	[Token(Token = "0x40008AC")]
	public const string kKeyCoolDownBetweenCycles = "CooldownBetweenCycles";

	[Token(Token = "0x40008AD")]
	public const string kKeyMinPrizePoolCamelCase = "MinPrizePool";

	[Token(Token = "0x40008AE")]
	public const string kKeyShouldCreateLeaderboard = "ShouldCreateLeaderboard";

	[Token(Token = "0x40008AF")]
	public const string kKeyExpirationDelayCamelCase = "ExpirationDelay";

	[Token(Token = "0x40008B0")]
	public const string kKeyMinRankRequirement = "MinRankRequirement";

	[Token(Token = "0x40008B1")]
	public const string kKeyPromotionThreshold = "PromotionThreshold";

	[Token(Token = "0x40008B2")]
	public const string kKeyRelegationThreshold = "RelegationThreshold";

	[Token(Token = "0x40008B3")]
	public const string kKeyMinPlayersForRankChange = "MinPlayersForPromotionAndRelegation";

	[Token(Token = "0x40008B4")]
	public const string kKeyPrizePoolRewardRatio = "PrizePoolRewardRatio";

	[Token(Token = "0x40008B5")]
	public const string kKeyMaxPrizePool = "MaxPrizePool";

	[Token(Token = "0x40008B6")]
	public const string kKeyPlayerPositionCamelCase = "PlayerPosition";

	[Token(Token = "0x40008B7")]
	public const string kKeyRewardRatioId = "RewardRatioId";

	[Token(Token = "0x40008B8")]
	public const string kKeyRankPoints = "RankPoints";

	[Token(Token = "0x40008B9")]
	public const string kKeyPromotionPositions = "PromotionPositionsId";

	[Token(Token = "0x40008BA")]
	public const string kKeyRelegationPositions = "RelegationPositionsId";

	[Token(Token = "0x40008BB")]
	public const string kKeyPositionRewards = "positionRewards";

	[Token(Token = "0x40008BC")]
	public const string kRequestRegisterNewUser = "/auth/register";

	[Token(Token = "0x40008BD")]
	public const string kRequestUserLogin = "/auth/login";

	[Token(Token = "0x40008BE")]
	public const string kRequestOAuth = "/auth/provider/{0}/login";

	[Token(Token = "0x40008BF")]
	public const string kRequestOAuthCallback = "/auth/provider/{0}/oauth";

	[Token(Token = "0x40008C0")]
	public const string kRequestOAuthLink = "/auth/provider/{0}/link";

	[Token(Token = "0x40008C1")]
	public const string kRequestOAuthUnlink = "/auth/provider/{0}";

	[Token(Token = "0x40008C2")]
	public const string kRequestGuestLogin = "/auth/login/guest";

	[Token(Token = "0x40008C3")]
	public const string kRequestCognitoLogin = "/management/auth/provider/cognito/login";

	[Token(Token = "0x40008C4")]
	public const string kRequestFacebookProduct = "/utils/facebook/payment/object";

	[Token(Token = "0x40008C5")]
	public const string kRequestFacebookSubscription = "/utils/facebook/subscription/object";

	[Token(Token = "0x40008C6")]
	public const string kRequestIosPurchaseValidation = "/utils/ios/receipt/validate";

	[Token(Token = "0x40008C7")]
	public const string kRequestGooglePurchaseValidation = "/utils/android/receipt/validate";

	[Token(Token = "0x40008C8")]
	public const string kRequestAmazonPurchaseValidation = "/utils/amazon/receipt/validate";

	[Token(Token = "0x40008C9")]
	public const string kRequestFacebookPurchaseValidation = "/utils/facebook/receipt/validate";

	[Token(Token = "0x40008CA")]
	public const string kRequestFacebookSubscriptionValidation = "/utils/facebook/subscription/validate";

	[Token(Token = "0x40008CB")]
	public const string kRequestIosSubscriptionValidation = "/utils/ios/subscription/validate";

	[Token(Token = "0x40008CC")]
	public const string kRequestGoogleSubscriptionValidation = "/utils/android/subscription/validate";

	[Token(Token = "0x40008CD")]
	public const string kRequestAmazonSubscriptionValidation = "/utils/amazon/subscription/validate";

	[Token(Token = "0x40008CE")]
	public const string kRequestFacebookSubscriptionInformation = "/utils/facebook/subscription";

	[Token(Token = "0x40008CF")]
	public const string kRequestPurchaseItem = "/purchases/{0}";

	[Token(Token = "0x40008D0")]
	public const string kRequestPremiumPurchaseItem = "/purchases/premium/{0}";

	[Token(Token = "0x40008D1")]
	public const string kRequestRedeemableCode = "/utils/redeemable/{0}";

	[Token(Token = "0x40008D2")]
	public const string kRequestRedeemableCodeWithClaimer = "/utils/redeemable/{0}?claimerId={1}";

	[Token(Token = "0x40008D3")]
	public const string kRequestLogout = "/me/logout";

	[Token(Token = "0x40008D4")]
	public const string kRequestFetchMyInfo = "/me";

	[Token(Token = "0x40008D5")]
	public const string kRequestLocation = "/me/location";

	[Token(Token = "0x40008D6")]
	public const string kRequestFetchUserInfo = "/users/{0}";

	[Token(Token = "0x40008D7")]
	public const string kRequestCreateNewPlayer = "/games/{0}/players";

	[Token(Token = "0x40008D8")]
	public const string kRequestFetchAllPlayers = "/users/{0}/players";

	[Token(Token = "0x40008D9")]
	public const string kRequestFetchPlayerInfo = "/players/{0}";

	[Token(Token = "0x40008DA")]
	public const string kRequestUpdatePlayerInfo = "/players/{0}";

	[Token(Token = "0x40008DB")]
	public const string kRequestPlayerAnalytic = "/players/analytic";

	[Token(Token = "0x40008DC")]
	public const string kRequestClientData = "/players/clientData";

	[Token(Token = "0x40008DD")]
	public const string kRequestPlayerStatesWithId = "/players/{0}/states";

	[Token(Token = "0x40008DE")]
	public const string kRequestPlayerStatesBatchWithId = "/players/{0}/statesbatch";

	[Token(Token = "0x40008DF")]
	public const string kRequestPlayerScore = "/players/{0}/states/PlayerScore";

	[Token(Token = "0x40008E0")]
	public const string kRequestPlayerState = "/players/{0}/states/{1}";

	[Token(Token = "0x40008E1")]
	public const string kRequestPlayerSplinteredStatesWithPlayerId = "/players/{0}/splinteredstates";

	[Token(Token = "0x40008E2")]
	public const string kRequestPlayerSplinteredStateWithStateName = "/players/{0}/splinteredstates/{1}";

	[Token(Token = "0x40008E3")]
	public const string kRequestPlayerSplinteredStateWithObjectId = "/players/{0}/splinteredstates/{1}/objects/{2}";

	[Token(Token = "0x40008E4")]
	public const string kRequestFetchAllPlayerAchievement = "/players/{0}/achievements";

	[Token(Token = "0x40008E5")]
	public const string kRequestIncrementAchievement = "/achievements/{0}/increment";

	[Token(Token = "0x40008E6")]
	public const string kRequestRevealAchievement = "/achievements/{0}/reveal";

	[Token(Token = "0x40008E7")]
	public const string kRequestUnlockAchievements = "/achievements/{0}/unlock";

	[Token(Token = "0x40008E8")]
	public const string kRequestSetAchievementSteps = "/achievements/{0}/setStepsAtLeast";

	[Token(Token = "0x40008E9")]
	public const string kRequestFetchPlayerAchievements = "/players/{0}/achievements";

	[Token(Token = "0x40008EA")]
	public const string kRequestPostScore = "/leaderboards/{0}/scores";

	[Token(Token = "0x40008EB")]
	public const string kRequestFetchSingleLeaderboard = "/leaderboards/{0}";

	[Token(Token = "0x40008EC")]
	public const string kRequestPostMassScore = "/{0}/leaderboards/{1}/scores?score={2}";

	[Token(Token = "0x40008ED")]
	public const string kRequestFetchTopRangeScore = "/leaderboards/{0}/scores/{1}";

	[Token(Token = "0x40008EE")]
	public const string kRequestFetchLeaderboards = "/leaderboards";

	[Token(Token = "0x40008EF")]
	public const string kRequestFetchPlayerRangeScore = "/leaderboards/{0}/window/{1}";

	[Token(Token = "0x40008F0")]
	public const string kRequestRegisterSubscriber = "/push/subscribers";

	[Token(Token = "0x40008F1")]
	public const string kRequestUpdateSubscriber = "/push/subscribers/{0}";

	[Token(Token = "0x40008F2")]
	public const string kRequestSubscribeToEvent = "/push/subscribers/{0}/subscriptions/{1}";

	[Token(Token = "0x40008F3")]
	public const string kRequestPushEvent = "/push/event/{0}";

	[Token(Token = "0x40008F4")]
	public const string kRequestPushDirectNotification = "/push/event/direct/notification";

	[Token(Token = "0x40008F5")]
	public const string kRequestFetchPlayerFriends = "/players/{0}/friends";

	[Token(Token = "0x40008F6")]
	public const string kRequestTime = "/utils/time/utc/now";

	[Token(Token = "0x40008F7")]
	public const string kRequestTBMatchCreate = "/turnbasedmatches/create";

	[Token(Token = "0x40008F8")]
	public const string kRequestTBMatchGetMatches = "/turnbasedmatches";

	[Token(Token = "0x40008F9")]
	public const string kRequestTBMatchGetMatchData = "/turnbasedmatches/{0}";

	[Token(Token = "0x40008FA")]
	public const string kRequestTBMatchCancel = "/turnbasedmatches/{0}/cancel";

	[Token(Token = "0x40008FB")]
	public const string kRequestTBMatchDecline = "/turnbasedmatches/{0}/decline";

	[Token(Token = "0x40008FC")]
	public const string kRequestTBMatchFinish = "/turnbasedmatches/{0}/finish";

	[Token(Token = "0x40008FD")]
	public const string kRequestTBMatchJoin = "/turnbasedmatches/{0}/join";

	[Token(Token = "0x40008FE")]
	public const string kRequestTBMatchLeave = "/turnbasedmatches/{0}/leave";

	[Token(Token = "0x40008FF")]
	public const string kRequestTBMatchLeaveTurn = "/turnbasedmatches/{0}/leaveTurn";

	[Token(Token = "0x4000900")]
	public const string kRequestTBMatchRematch = "/turnbasedmatches/{0}/rematch";

	[Token(Token = "0x4000901")]
	public const string kRequestTBMatchSync = "/turnbasedmatches/sync";

	[Token(Token = "0x4000902")]
	public const string kRequestTBMatchTurn = "/turnbasedmatches/{0}/turn";

	[Token(Token = "0x4000903")]
	public const string kRequestGetContentVersion = "/utils/contentVersion/version";

	[Token(Token = "0x4000904")]
	public const string kRequestGetDailies = "/dailies";

	[Token(Token = "0x4000905")]
	public const string kRequestGetServerStatus = "/healthcheck";

	[Token(Token = "0x4000906")]
	public const string kRequestBatch = "/batch";

	[Token(Token = "0x4000907")]
	public const string kRequestMessages = "/messages";

	[Token(Token = "0x4000908")]
	public const string kRequestVersionConfig = "/config/VER_{0}";

	[Token(Token = "0x4000909")]
	public const string kRequestExtension = "/extensions/{0}/{1}";

	[Token(Token = "0x400090A")]
	public const string kRequestFetchWallet = "/wallet/currencies";

	[Token(Token = "0x400090B")]
	public const string kRequestWalletWithdraw = "/wallet/withdraw";

	[Token(Token = "0x400090C")]
	public const string kRequestWalletConvert = "/wallet/convert";

	[Token(Token = "0x400090D")]
	public const string kRequestWalletTransfer = "/wallet/transfer";

	[Token(Token = "0x400090E")]
	public const string kRequestFetchInventory = "/inventories";

	[Token(Token = "0x400090F")]
	public const string kRequestDropInventory = "/inventories/{0}";

	[Token(Token = "0x4000910")]
	public const string kRequestConsumeInventory = "/inventories/consume";

	[Token(Token = "0x4000911")]
	public const string kRequestGiftInventory = "/inventories/gift";

	[Token(Token = "0x4000912")]
	public const string kRequestRedeemCoupon = "/coupon/redeem/{0}";

	[Token(Token = "0x4000913")]
	public const string kRequestFetchCreateDisbandGuild = "/guild";

	[Token(Token = "0x4000914")]
	public const string kRequestFetchGuildList = "/guild/list";

	[Token(Token = "0x4000915")]
	public const string kRequestFetchGuildMembers = "/guild/members";

	[Token(Token = "0x4000916")]
	public const string kRequestFetchGuildAprenticeMembers = "/guild/members/apprentice";

	[Token(Token = "0x4000917")]
	public const string kRequestFetchGuildBanishedMembers = "/guild/members/banished";

	[Token(Token = "0x4000918")]
	public const string kRequestRequestQuitGuildMembership = "/guild/member";

	[Token(Token = "0x4000919")]
	public const string kRequestPromoteGuildMember = "/guild/member/role";

	[Token(Token = "0x400091A")]
	public const string kRequestBanishGuildMember = "/guild/member/banish";

	[Token(Token = "0x400091B")]
	public const string kRequestQuantityLeft = "/counter/";

	[Token(Token = "0x400091C")]
	public const string kRequestIncreaseCounter = "/counter/";

	[Token(Token = "0x400091D")]
	public const string kPlayerStatePlayerScore = "PlayerScore";

	[Token(Token = "0x400091E")]
	public const string kPlayerStateProgression = "Progression";

	[Token(Token = "0x400091F")]
	public const string kPlayerStateSocialMap = "SocialMap";

	[Token(Token = "0x4000920")]
	public const string kKeyErrorCode = "ErrorCode";

	[Token(Token = "0x4000921")]
	public const string kKeyErrorMessage = "ErrorMessage";

	[Token(Token = "0x4000922")]
	public const string kKeyUser = "user";

	[Token(Token = "0x4000923")]
	public const string kKeyId = "id";

	[Token(Token = "0x4000924")]
	public const string kKeyFacebook = "facebook";

	[Token(Token = "0x4000925")]
	public const string kKeyWeibo = "weibo";

	[Token(Token = "0x4000926")]
	public const string kKeyTwitter = "twitter";

	[Token(Token = "0x4000927")]
	public const string kKeyGameCenter = "gamecenter";

	[Token(Token = "0x4000928")]
	public const string kKeyTimeSpan = "timeSpan";

	[Token(Token = "0x4000929")]
	public const string kKeyScore = "score";

	[Token(Token = "0x400092A")]
	public const string kKeySpent = "spent";

	[Token(Token = "0x400092B")]
	public const string kKeyPoints = "scoreTag";

	[Token(Token = "0x400092C")]
	public const string kKeyResult = "result";

	[Token(Token = "0x400092D")]
	public const string kKeyValue = "value";

	[Token(Token = "0x400092E")]
	public const string kKeyList = "list";

	[Token(Token = "0x400092F")]
	public const string kSegment = "segment";

	[Token(Token = "0x4000930")]
	public const string kKeyUserId = "userId";

	[Token(Token = "0x4000931")]
	public const string kKeyWalletCurrency = "currency";

	[Token(Token = "0x4000932")]
	public const string kKeyWalletAmount = "amount";

	[Token(Token = "0x4000933")]
	public const string kKeyWalletOriginCurrency = "originCurrency";

	[Token(Token = "0x4000934")]
	public const string kKeyWalletTargetCurrency = "targetCurrency";

	[Token(Token = "0x4000935")]
	public const string kKeyWalletOriginAmount = "originAmount";

	[Token(Token = "0x4000936")]
	public const string kKeyWalletTargetUserId = "targetUserId";

	[Token(Token = "0x4000937")]
	public const string kKeyWalletReason = "reason";

	[Token(Token = "0x4000938")]
	public const string kKeyStepsToIncrement = "stepsToIncrement";

	[Token(Token = "0x4000939")]
	public const string kKeyMatchId = "matchId";

	[Token(Token = "0x400093A")]
	public const string kKeyIncludeMatchData = "includeMatchData";

	[Token(Token = "0x400093B")]
	public const string kKeyToken = "token";

	[Token(Token = "0x400093C")]
	public const string kKeyTokenId = "tokenId";

	[Token(Token = "0x400093D")]
	public const string kKeyStates = "states";

	[Token(Token = "0x400093E")]
	public const string kKeyKey = "key";

	[Token(Token = "0x400093F")]
	public const string kKeyForce = "force";

	[Token(Token = "0x4000940")]
	public const string kKeyType = "type";

	[Token(Token = "0x4000941")]
	public const string kKeyFilter = "filter";

	[Token(Token = "0x4000942")]
	public const string kKeyLimit = "limit";

	[Token(Token = "0x4000943")]
	public const string kKeyRecipients = "recipients";

	[Token(Token = "0x4000944")]
	public const string kKeyIdentifier = "identifier";

	[Token(Token = "0x4000945")]
	public const string kPublicKeyUrl = "publicKeyURL";

	[Token(Token = "0x4000946")]
	public const string kSalt = "salt";

	[Token(Token = "0x4000947")]
	public const string kTimestamp = "timestamp";

	[Token(Token = "0x4000948")]
	public const string kPlayerId = "playerId";

	[Token(Token = "0x4000949")]
	public const string kBundleId = "bundleId";

	[Token(Token = "0x400094A")]
	public const string kPlayerFriendId = "playerFriendsId";

	[Token(Token = "0x400094B")]
	public const string kPlayerImage = "playerImage";

	[Token(Token = "0x400094C")]
	public const string kPlayerName = "playerName";

	[Token(Token = "0x400094D")]
	public const string kReceipt = "receipt";

	[Token(Token = "0x400094E")]
	public const string kSubscriptionId = "subscriptionId";

	[Token(Token = "0x400094F")]
	public const string kTransactionId = "transactionId";

	[Token(Token = "0x4000950")]
	public const string kSignature = "signature";

	[Token(Token = "0x4000951")]
	public const string kData = "data";

	[Token(Token = "0x4000952")]
	public const string kPackageName = "packageName";

	[Token(Token = "0x4000953")]
	public const string kProductId = "productId";

	[Token(Token = "0x4000954")]
	public const string kAnalyticId = "analyticId";

	[Token(Token = "0x4000955")]
	public const string kAnalyticsUserId = "analyticsUserId";

	[Token(Token = "0x4000956")]
	public const string kAmazonCustomerId = "amazonCustomerId";

	[Token(Token = "0x4000957")]
	public const string kUserLocalPrice = "userLocalPrice";

	[Token(Token = "0x4000958")]
	public const string kUserLocalCurrency = "userLocalCurrency";

	[Token(Token = "0x4000959")]
	public const string kMessages = "messages";

	[Token(Token = "0x400095A")]
	public const string kSubscriber = "subscriber";

	[Token(Token = "0x400095B")]
	public const string kIgnoreMessage = "ignore_message";

	[Token(Token = "0x400095C")]
	public const string kReceiptId = "receipt_id";

	[Token(Token = "0x400095D")]
	public const string kUserId = "user_id";

	[Token(Token = "0x400095E")]
	public const string kCustomPerAnalyticsData = "customDataPerAnalytic";

	[Token(Token = "0x400095F")]
	public const string kKeySteps = "steps";

	[Token(Token = "0x4000960")]
	public const string kKeyData = "data";

	[Token(Token = "0x4000961")]
	public const string kKeyStatus = "status";

	[Token(Token = "0x4000962")]
	public const string kKeySocial = "SOCIAL";

	[Token(Token = "0x4000963")]
	public const string kKeyPage = "page";

	[Token(Token = "0x4000964")]
	public const string kKeyIncludeRead = "includeRead";

	[Token(Token = "0x4000965")]
	public const string kKeyNextPage = "nextPage";

	[Token(Token = "0x4000966")]
	public const string kKeyMessageSubject = "messageSubject";

	[Token(Token = "0x4000967")]
	public const string kKeyMessageDetails = "messageDetails";

	[Token(Token = "0x4000968")]
	public const string kKeyIncludePublicStates = "includePublicStates";

	[Token(Token = "0x4000969")]
	public const string kKeyFriends = "friends";

	[Token(Token = "0x400096A")]
	public const string kKeyLeaderboards = "leaderboards";

	[Token(Token = "0x400096B")]
	public const string kKeyProcessedStates = "processedStates";

	[Token(Token = "0x400096C")]
	public const string kKeyGuildCustomData = "customData";

	[Token(Token = "0x400096D")]
	public const string kKeyGuildMemberId = "memberId";

	[Token(Token = "0x400096E")]
	public const string kKeyGuildRole = "role";

	[Token(Token = "0x400096F")]
	public const string kKeyInventoryData = "inventory";

	[Token(Token = "0x4000970")]
	public const string kKeyInventoryQuantity = "quantity";

	[Token(Token = "0x4000971")]
	public const string kKeyInventoryOldQuantity = "oldQuantity";

	[Token(Token = "0x4000972")]
	public const string kKeyInventoryWantedQuantity = "wantedQuantity";

	[Token(Token = "0x4000973")]
	public const string kKeyInventoryCurrencyType = "currencyType";

	[Token(Token = "0x4000974")]
	public const string kKeyInventoryObjectId = "objectId";

	[Token(Token = "0x4000975")]
	public const string kKeyInventoryDestination = "destination";

	[Token(Token = "0x4000976")]
	public const string kKeyInventoryTradingObjects = "tradingObjects";

	[Token(Token = "0x4000977")]
	public const string kKeyOptions = "options";

	[Token(Token = "0x4000978")]
	public const string kKeyStoreProvider = "storeProvider";

	[Token(Token = "0x4000979")]
	public const string kPlatform = "platform";

	[Token(Token = "0x400097A")]
	public const string kKeyIncludeProviders = "providers";

	[Token(Token = "0x400097B")]
	public const string kKeyAvailableVersions = "availableVersions";

	[Token(Token = "0x400097C")]
	public const string kKeyCountry = "country";

	[Token(Token = "0x400097D")]
	public const string kHeaderKeyContentType = "Content-Type";

	[Token(Token = "0x400097E")]
	public const string kHeaderValueContentTypeForm = "application/x-www-form-urlencoded; charset=UTF-8";

	[Token(Token = "0x400097F")]
	public const string kHeaderValueContentTypeJson = "application/json; charset=UTF-8";

	[Token(Token = "0x4000980")]
	public const string kHeaderKeyCookie = "Cookie";

	[Token(Token = "0x4000981")]
	public const string kHeaderApiKey = "api-key";

	[Token(Token = "0x4000982")]
	public const string kServerKey = "Server";

	[Token(Token = "0x4000983")]
	public const string kServerValue = "Kraken";

	[Token(Token = "0x4000984")]
	public const string kHeaderKeyXmlHttp = "X-Requested-With";

	[Token(Token = "0x4000985")]
	public const string kHeaderValueXmlHttp = "XMLHttpRequest";

	[Token(Token = "0x4000986")]
	public const string kHeaderKeyEncoding = "X-BHVR-HMAC-SHA256";

	[Token(Token = "0x4000987")]
	public const string kHeaderEncodingSecret = "ASUuH4e9bcXULSKt2qik";

	[Token(Token = "0x4000988")]
	public const string kHeaderKeySafeJsonArray = "X-SAFE-JSON-ARRAY";

	[Token(Token = "0x4000989")]
	public const string kHeaderValueSafeJsonArray = "true";

	[Token(Token = "0x400098A")]
	public const string kHeaderKeyMethodOverride = "x-http-method-override";

	[Token(Token = "0x400098B")]
	public const string kResponseHeaderKeyStatus = "STATUS";

	[Token(Token = "0x400098C")]
	public const string kResponseHeaderKeyCookie = "SET-COOKIE";

	[Token(Token = "0x400098D")]
	public const string kPlayerPrefCookie = "Mirror.GuestLogin.Cookie";

	[Token(Token = "0x400098E")]
	public const string kPlayerPrefUserId = "Mirrors.GuestLogin.UserId";

	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0x18B935C", Offset = "0x18B935C", VA = "0x18B935C")]
	public MirrorsConst()
	{
	}
}
