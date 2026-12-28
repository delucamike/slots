using Il2CppDummyDll;

[Token(Token = "0x20009A4")]
public enum AkMonitorErrorCode
{
	[Token(Token = "0x4003111")]
	ErrorCode_NoError,
	[Token(Token = "0x4003112")]
	ErrorCode_FileNotFound,
	[Token(Token = "0x4003113")]
	ErrorCode_CannotOpenFile,
	[Token(Token = "0x4003114")]
	ErrorCode_CannotStartStreamNoMemory,
	[Token(Token = "0x4003115")]
	ErrorCode_IODevice,
	[Token(Token = "0x4003116")]
	ErrorCode_IncompatibleIOSettings,
	[Token(Token = "0x4003117")]
	ErrorCode_PluginUnsupportedChannelConfiguration,
	[Token(Token = "0x4003118")]
	ErrorCode_PluginMediaUnavailable,
	[Token(Token = "0x4003119")]
	ErrorCode_PluginInitialisationFailed,
	[Token(Token = "0x400311A")]
	ErrorCode_PluginProcessingFailed,
	[Token(Token = "0x400311B")]
	ErrorCode_PluginExecutionInvalid,
	[Token(Token = "0x400311C")]
	ErrorCode_PluginAllocationFailed,
	[Token(Token = "0x400311D")]
	ErrorCode_VorbisRequireSeekTable,
	[Token(Token = "0x400311E")]
	ErrorCode_VorbisDecodeError,
	[Token(Token = "0x400311F")]
	ErrorCode_AACDecodeError,
	[Token(Token = "0x4003120")]
	ErrorCode_xWMACreateDecoderFailed,
	[Token(Token = "0x4003121")]
	ErrorCode_ATRAC9CreateDecoderFailed,
	[Token(Token = "0x4003122")]
	ErrorCode_ATRAC9CreateDecoderFailedChShortage,
	[Token(Token = "0x4003123")]
	ErrorCode_ATRAC9DecodeFailed,
	[Token(Token = "0x4003124")]
	ErrorCode_ATRAC9ClearContextFailed,
	[Token(Token = "0x4003125")]
	ErrorCode_ATRAC9LoopSectionTooSmall,
	[Token(Token = "0x4003126")]
	ErrorCode_InvalidAudioFileHeader,
	[Token(Token = "0x4003127")]
	ErrorCode_AudioFileHeaderTooLarge,
	[Token(Token = "0x4003128")]
	ErrorCode_FileTooSmall,
	[Token(Token = "0x4003129")]
	ErrorCode_TransitionNotAccurateChannel,
	[Token(Token = "0x400312A")]
	ErrorCode_TransitionNotAccurateStarvation,
	[Token(Token = "0x400312B")]
	ErrorCode_NothingToPlay,
	[Token(Token = "0x400312C")]
	ErrorCode_PlayFailed,
	[Token(Token = "0x400312D")]
	ErrorCode_StingerCouldNotBeScheduled,
	[Token(Token = "0x400312E")]
	ErrorCode_TooLongSegmentLookAhead,
	[Token(Token = "0x400312F")]
	ErrorCode_CannotScheduleMusicSwitch,
	[Token(Token = "0x4003130")]
	ErrorCode_TooManySimultaneousMusicSegments,
	[Token(Token = "0x4003131")]
	ErrorCode_PlaylistStoppedForEditing,
	[Token(Token = "0x4003132")]
	ErrorCode_MusicClipsRescheduledAfterTrackEdit,
	[Token(Token = "0x4003133")]
	ErrorCode_CannotPlaySource_Create,
	[Token(Token = "0x4003134")]
	ErrorCode_CannotPlaySource_VirtualOff,
	[Token(Token = "0x4003135")]
	ErrorCode_CannotPlaySource_TimeSkip,
	[Token(Token = "0x4003136")]
	ErrorCode_CannotPlaySource_InconsistentState,
	[Token(Token = "0x4003137")]
	ErrorCode_MediaNotLoaded,
	[Token(Token = "0x4003138")]
	ErrorCode_VoiceStarving,
	[Token(Token = "0x4003139")]
	ErrorCode_StreamingSourceStarving,
	[Token(Token = "0x400313A")]
	ErrorCode_XMADecoderSourceStarving,
	[Token(Token = "0x400313B")]
	ErrorCode_XMADecodingError,
	[Token(Token = "0x400313C")]
	ErrorCode_InvalidXMAData,
	[Token(Token = "0x400313D")]
	ErrorCode_PluginNotRegistered,
	[Token(Token = "0x400313E")]
	ErrorCode_CodecNotRegistered,
	[Token(Token = "0x400313F")]
	ErrorCode_PluginVersionMismatch,
	[Token(Token = "0x4003140")]
	ErrorCode_EventIDNotFound,
	[Token(Token = "0x4003141")]
	ErrorCode_InvalidGroupID,
	[Token(Token = "0x4003142")]
	ErrorCode_SelectedChildNotAvailable,
	[Token(Token = "0x4003143")]
	ErrorCode_SelectedNodeNotAvailable,
	[Token(Token = "0x4003144")]
	ErrorCode_SelectedMediaNotAvailable,
	[Token(Token = "0x4003145")]
	ErrorCode_NoValidSwitch,
	[Token(Token = "0x4003146")]
	ErrorCode_SelectedNodeNotAvailablePlay,
	[Token(Token = "0x4003147")]
	ErrorCode_FeedbackVoiceStarving,
	[Token(Token = "0x4003148")]
	ErrorCode_BankLoadFailed,
	[Token(Token = "0x4003149")]
	ErrorCode_BankUnloadFailed,
	[Token(Token = "0x400314A")]
	ErrorCode_ErrorWhileLoadingBank,
	[Token(Token = "0x400314B")]
	ErrorCode_InsufficientSpaceToLoadBank,
	[Token(Token = "0x400314C")]
	ErrorCode_LowerEngineCommandListFull,
	[Token(Token = "0x400314D")]
	ErrorCode_SeekNoMarker,
	[Token(Token = "0x400314E")]
	ErrorCode_CannotSeekContinuous,
	[Token(Token = "0x400314F")]
	ErrorCode_SeekAfterEof,
	[Token(Token = "0x4003150")]
	ErrorCode_UnknownGameObject,
	[Token(Token = "0x4003151")]
	ErrorCode_UnknownEmitter,
	[Token(Token = "0x4003152")]
	ErrorCode_UnknownListener,
	[Token(Token = "0x4003153")]
	ErrorCode_GameObjectIsNotListener,
	[Token(Token = "0x4003154")]
	ErrorCode_GameObjectIsNotEmitter,
	[Token(Token = "0x4003155")]
	ErrorCode_UnknownGameObjectEvent,
	[Token(Token = "0x4003156")]
	ErrorCode_GameObjectIsNotEmitterEvent,
	[Token(Token = "0x4003157")]
	ErrorCode_ExternalSourceNotResolved,
	[Token(Token = "0x4003158")]
	ErrorCode_FileFormatMismatch,
	[Token(Token = "0x4003159")]
	ErrorCode_CommandQueueFull,
	[Token(Token = "0x400315A")]
	ErrorCode_CommandTooLarge,
	[Token(Token = "0x400315B")]
	ErrorCode_XMACreateDecoderLimitReached,
	[Token(Token = "0x400315C")]
	ErrorCode_XMAStreamBufferTooSmall,
	[Token(Token = "0x400315D")]
	ErrorCode_ModulatorScopeError_Inst,
	[Token(Token = "0x400315E")]
	ErrorCode_ModulatorScopeError_Obj,
	[Token(Token = "0x400315F")]
	ErrorCode_SeekAfterEndOfPlaylist,
	[Token(Token = "0x4003160")]
	ErrorCode_OpusRequireSeekTable,
	[Token(Token = "0x4003161")]
	ErrorCode_OpusDecodeError,
	[Token(Token = "0x4003162")]
	ErrorCode_OpusCreateDecoderFailed,
	[Token(Token = "0x4003163")]
	ErrorCode_SourcePluginNotFound,
	[Token(Token = "0x4003164")]
	ErrorCode_VirtualVoiceLimit,
	[Token(Token = "0x4003165")]
	ErrorCode_AudioDeviceShareSetNotFound,
	[Token(Token = "0x4003166")]
	ErrorCode_NotEnoughMemoryToStart,
	[Token(Token = "0x4003167")]
	Num_ErrorCodes
}
