using System;
using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[Token(Token = "0x2000A03")]
public class AkEventPlayable : PlayableAsset, ITimelineClipAsset
{
	[Token(Token = "0x40032A1")]
	[FieldOffset(Offset = "0x18")]
	private readonly WwiseEventTracker eventTracker;

	[Token(Token = "0x40032A2")]
	[FieldOffset(Offset = "0x20")]
	public AK.Wwise.Event akEvent;

	[Token(Token = "0x40032A3")]
	[FieldOffset(Offset = "0x28")]
	private float blendInDuration;

	[Token(Token = "0x40032A4")]
	[FieldOffset(Offset = "0x2C")]
	private float blendOutDuration;

	[Token(Token = "0x40032A5")]
	[FieldOffset(Offset = "0x30")]
	private float easeInDuration;

	[Token(Token = "0x40032A6")]
	[FieldOffset(Offset = "0x34")]
	private float easeOutDuration;

	[Token(Token = "0x40032A7")]
	[FieldOffset(Offset = "0x38")]
	public ExposedReference<GameObject> emitterObjectRef;

	[Token(Token = "0x40032A8")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float eventDurationMax;

	[Token(Token = "0x40032A9")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float eventDurationMin;

	[Token(Token = "0x40032AA")]
	[FieldOffset(Offset = "0x50")]
	public bool overrideTrackEmitterObject;

	[Token(Token = "0x40032AB")]
	[FieldOffset(Offset = "0x58")]
	private TimelineClip owningClip;

	[Token(Token = "0x40032AC")]
	[FieldOffset(Offset = "0x60")]
	public bool retriggerEvent;

	[Token(Token = "0x170008BE")]
	public TimelineClip OwningClip
	{
		[Token(Token = "0x6004746")]
		[Address(RVA = "0x198A740", Offset = "0x198A740", VA = "0x198A740")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004747")]
		[Address(RVA = "0x198A748", Offset = "0x198A748", VA = "0x198A748")]
		set
		{
		}
	}

	[Token(Token = "0x170008BF")]
	public override double duration
	{
		[Token(Token = "0x6004748")]
		[Address(RVA = "0x198A750", Offset = "0x198A750", VA = "0x198A750", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170008C0")]
	public ClipCaps clipCaps
	{
		[Token(Token = "0x6004749")]
		[Address(RVA = "0x198A76C", Offset = "0x198A76C", VA = "0x198A76C", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6004745")]
	[Address(RVA = "0x198A6CC", Offset = "0x198A6CC", VA = "0x198A6CC")]
	public AkEventPlayable()
	{
	}

	[Token(Token = "0x600474A")]
	[Address(RVA = "0x198A778", Offset = "0x198A778", VA = "0x198A778")]
	public void setEaseInDuration(float d)
	{
	}

	[Token(Token = "0x600474B")]
	[Address(RVA = "0x198A780", Offset = "0x198A780", VA = "0x198A780")]
	public void setEaseOutDuration(float d)
	{
	}

	[Token(Token = "0x600474C")]
	[Address(RVA = "0x198A788", Offset = "0x198A788", VA = "0x198A788")]
	public void setBlendInDuration(float d)
	{
	}

	[Token(Token = "0x600474D")]
	[Address(RVA = "0x198A790", Offset = "0x198A790", VA = "0x198A790")]
	public void setBlendOutDuration(float d)
	{
	}

	[Token(Token = "0x600474E")]
	[Address(RVA = "0x198A798", Offset = "0x198A798", VA = "0x198A798", Slot = "6")]
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return default;
	}

	[Token(Token = "0x600474F")]
	[Address(RVA = "0x198A8C0", Offset = "0x198A8C0", VA = "0x198A8C0")]
	public void initializeBehaviour(PlayableGraph graph, AkEventPlayableBehavior b, GameObject owner)
	{
	}
}
