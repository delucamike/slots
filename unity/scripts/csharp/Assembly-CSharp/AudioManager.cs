using System;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000049")]
public class AudioManager : ManagerSingleton<AudioManager>
{
	[Serializable]
	[Token(Token = "0x200004A")]
	public class SceneAudioEventInfo
	{
		[Token(Token = "0x4000138")]
		[FieldOffset(Offset = "0x10")]
		public string SceneId;

		[Token(Token = "0x4000139")]
		[FieldOffset(Offset = "0x18")]
		public string EnterEvent;

		[Token(Token = "0x400013A")]
		[FieldOffset(Offset = "0x20")]
		public string ExitEvent;

		[Token(Token = "0x6000152")]
		[Address(RVA = "0x18DE554", Offset = "0x18DE554", VA = "0x18DE554")]
		public SceneAudioEventInfo()
		{
		}
	}

	[Token(Token = "0x4000131")]
	[FieldOffset(Offset = "0x18")]
	public bool Activated;

	[Token(Token = "0x4000132")]
	[FieldOffset(Offset = "0x19")]
	private bool _hasPlayedSound;

	[Token(Token = "0x4000133")]
	private const string _kMusicMuteEvent = "User_Options_Global_Music_Mute";

	[Token(Token = "0x4000134")]
	private const string _kMusicUnmuteEvent = "User_Options_Global_Music_Unmute";

	[Token(Token = "0x4000135")]
	private const string _kSfxMuteEvent = "User_Options_Global_Sfx_Mute";

	[Token(Token = "0x4000136")]
	private const string _kSfxUnmuteEvent = "User_Options_Global_Sfx_Unmute";

	[Token(Token = "0x4000137")]
	[FieldOffset(Offset = "0x20")]
	public SceneAudioEventInfo[] SceneAudioEventInfos;

	[Token(Token = "0x6000145")]
	[Address(RVA = "0x18DDCC0", Offset = "0x18DDCC0", VA = "0x18DDCC0")]
	public AudioManager()
	{
	}

	[Token(Token = "0x6000146")]
	[Address(RVA = "0x18DDD38", Offset = "0x18DDD38", VA = "0x18DDD38", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000147")]
	[Address(RVA = "0x18DDEDC", Offset = "0x18DDEDC", VA = "0x18DDEDC", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000148")]
	[Address(RVA = "0x18D1E58", Offset = "0x18D1E58", VA = "0x18D1E58")]
	public void PlaySound(string soundId)
	{
	}

	[Token(Token = "0x6000149")]
	[Address(RVA = "0x18DDBA8", Offset = "0x18DDBA8", VA = "0x18DDBA8")]
	public void SetSwitch(string switchGroup, string switchId)
	{
	}

	[Token(Token = "0x600014A")]
	[Address(RVA = "0x18DE0B0", Offset = "0x18DE0B0", VA = "0x18DE0B0")]
	private void OnStartTransition()
	{
	}

	[Token(Token = "0x600014B")]
	[Address(RVA = "0x18DE114", Offset = "0x18DE114", VA = "0x18DE114")]
	private void PostEnterSceneEvent(string sceneId)
	{
	}

	[Token(Token = "0x600014C")]
	[Address(RVA = "0x18DE21C", Offset = "0x18DE21C", VA = "0x18DE21C")]
	private void PostExitSceneEvent(string sceneId)
	{
	}

	[Token(Token = "0x600014D")]
	[Address(RVA = "0x18DE324", Offset = "0x18DE324", VA = "0x18DE324")]
	private void OnLeavingScene(string sceneId)
	{
	}

	[Token(Token = "0x600014E")]
	[Address(RVA = "0x18DE328", Offset = "0x18DE328", VA = "0x18DE328")]
	private void OnEnteringScene(string sceneId)
	{
	}

	[Token(Token = "0x600014F")]
	[Address(RVA = "0x18DE32C", Offset = "0x18DE32C", VA = "0x18DE32C")]
	public void Mute(bool isPlayingMusic, bool isPlayingSfx, int fadeDuration = -1)
	{
	}

	[Token(Token = "0x6000150")]
	[Address(RVA = "0x18DE358", Offset = "0x18DE358", VA = "0x18DE358")]
	public void MuteMusic(bool isPlaying, int fadeDuration = -1)
	{
	}

	[Token(Token = "0x6000151")]
	[Address(RVA = "0x18DE4A0", Offset = "0x18DE4A0", VA = "0x18DE4A0")]
	public void MuteSfx(bool isPlaying)
	{
	}
}
