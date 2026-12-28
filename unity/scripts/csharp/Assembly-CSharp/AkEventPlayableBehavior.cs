using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;

[Token(Token = "0x2000A04")]
public class AkEventPlayableBehavior : PlayableBehaviour
{
	[Token(Token = "0x2000A05")]
	public enum AkPlayableAction
	{
		[Token(Token = "0x40032BC")]
		None = 0,
		[Token(Token = "0x40032BD")]
		Playback = 1,
		[Token(Token = "0x40032BE")]
		Retrigger = 2,
		[Token(Token = "0x40032BF")]
		Stop = 4,
		[Token(Token = "0x40032C0")]
		DelayedStop = 8,
		[Token(Token = "0x40032C1")]
		Seek = 0x10,
		[Token(Token = "0x40032C2")]
		FadeIn = 0x20,
		[Token(Token = "0x40032C3")]
		FadeOut = 0x40
	}

	[Token(Token = "0x40032AD")]
	[FieldOffset(Offset = "0x0")]
	public static int scrubPlaybackLengthMs;

	[Token(Token = "0x40032AE")]
	[FieldOffset(Offset = "0x10")]
	public AK.Wwise.Event akEvent;

	[Token(Token = "0x40032AF")]
	[FieldOffset(Offset = "0x18")]
	public float akEventMaxDuration;

	[Token(Token = "0x40032B0")]
	[FieldOffset(Offset = "0x1C")]
	public float akEventMinDuration;

	[Token(Token = "0x40032B1")]
	[FieldOffset(Offset = "0x20")]
	public float blendInDuration;

	[Token(Token = "0x40032B2")]
	[FieldOffset(Offset = "0x24")]
	public float blendOutDuration;

	[Token(Token = "0x40032B3")]
	[FieldOffset(Offset = "0x28")]
	public float easeInDuration;

	[Token(Token = "0x40032B4")]
	[FieldOffset(Offset = "0x2C")]
	public float easeOutDuration;

	[Token(Token = "0x40032B5")]
	[FieldOffset(Offset = "0x30")]
	public GameObject eventObject;

	[Token(Token = "0x40032B6")]
	[FieldOffset(Offset = "0x38")]
	public bool eventShouldRetrigger;

	[Token(Token = "0x40032B7")]
	[FieldOffset(Offset = "0x40")]
	public WwiseEventTracker eventTracker;

	[Token(Token = "0x40032B8")]
	[FieldOffset(Offset = "0x48")]
	public float lastEffectiveWeight;

	[Token(Token = "0x40032B9")]
	[FieldOffset(Offset = "0x4C")]
	public bool overrideTrackEmittorObject;

	[Token(Token = "0x40032BA")]
	[FieldOffset(Offset = "0x50")]
	public uint requiredActions;

	[Token(Token = "0x6004750")]
	[Address(RVA = "0x198AA20", Offset = "0x198AA20", VA = "0x198AA20")]
	public AkEventPlayableBehavior()
	{
	}

	[Token(Token = "0x6004751")]
	[Address(RVA = "0x198AA3C", Offset = "0x198AA3C", VA = "0x198AA3C", Slot = "7")]
	public override void PrepareFrame(Playable playable, FrameData info)
	{
	}

	[Token(Token = "0x6004752")]
	[Address(RVA = "0x198ADA4", Offset = "0x198ADA4", VA = "0x198ADA4", Slot = "5")]
	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
	}

	[Token(Token = "0x6004753")]
	[Address(RVA = "0x198B018", Offset = "0x198B018", VA = "0x198B018", Slot = "6")]
	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}

	[Token(Token = "0x6004754")]
	[Address(RVA = "0x198B180", Offset = "0x198B180", VA = "0x198B180", Slot = "8")]
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
	}

	[Token(Token = "0x6004755")]
	[Address(RVA = "0x198B3D8", Offset = "0x198B3D8", VA = "0x198B3D8")]
	private bool actionIsRequired(AkPlayableAction actionType)
	{
		return default;
	}

	[Token(Token = "0x6004756")]
	[Address(RVA = "0x198ABF0", Offset = "0x198ABF0", VA = "0x198ABF0")]
	private bool ShouldPlay(Playable playable)
	{
		return default;
	}

	[Token(Token = "0x6004757")]
	[Address(RVA = "0x198B9F0", Offset = "0x198B9F0", VA = "0x198B9F0")]
	private bool fadeInRequired(float currentClipTime)
	{
		return default;
	}

	[Token(Token = "0x6004758")]
	[Address(RVA = "0x198AD30", Offset = "0x198AD30", VA = "0x198AD30")]
	private void checkForFadeIn(float currentClipTime)
	{
	}

	[Token(Token = "0x6004759")]
	[Address(RVA = "0x198BA18", Offset = "0x198BA18", VA = "0x198BA18")]
	private void checkForFadeInImmediate(float currentClipTime)
	{
	}

	[Token(Token = "0x600475A")]
	[Address(RVA = "0x198BA40", Offset = "0x198BA40", VA = "0x198BA40")]
	private bool fadeOutRequired(Playable playable)
	{
		return default;
	}

	[Token(Token = "0x600475B")]
	[Address(RVA = "0x198BB00", Offset = "0x198BB00", VA = "0x198BB00")]
	private void checkForFadeOutImmediate(Playable playable)
	{
	}

	[Token(Token = "0x600475C")]
	[Address(RVA = "0x198AD60", Offset = "0x198AD60", VA = "0x198AD60")]
	private void checkForFadeOut(Playable playable)
	{
	}

	[Token(Token = "0x600475D")]
	[Address(RVA = "0x198B7B0", Offset = "0x198B7B0", VA = "0x198B7B0")]
	protected void triggerFadeIn(float currentClipTime)
	{
	}

	[Token(Token = "0x600475E")]
	[Address(RVA = "0x198B908", Offset = "0x198B908", VA = "0x198B908")]
	protected void triggerFadeOut(float fadeDuration)
	{
	}

	[Token(Token = "0x600475F")]
	[Address(RVA = "0x198B0A8", Offset = "0x198B0A8", VA = "0x198B0A8")]
	protected void stopEvent(int transition = 0)
	{
	}

	[Token(Token = "0x6004760")]
	[Address(RVA = "0x198B3E8", Offset = "0x198B3E8", VA = "0x198B3E8")]
	protected void playEvent()
	{
	}

	[Token(Token = "0x6004761")]
	[Address(RVA = "0x198B51C", Offset = "0x198B51C", VA = "0x198B51C")]
	protected void retriggerEvent(Playable playable)
	{
	}

	[Token(Token = "0x6004762")]
	[Address(RVA = "0x198AEEC", Offset = "0x198AEEC", VA = "0x198AEEC")]
	protected float getProportionalTime(Playable playable)
	{
		return default;
	}

	[Token(Token = "0x6004763")]
	[Address(RVA = "0x198B69C", Offset = "0x198B69C", VA = "0x198B69C")]
	protected float seekToTime(Playable playable)
	{
		return default;
	}
}
